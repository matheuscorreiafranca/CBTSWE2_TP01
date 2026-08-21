using Command.Contracts;
using Command.Data;
using Command.Domain;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "data");
Directory.CreateDirectory(dataDirectory);
builder.Services.AddDbContext<LibraryDbContext>(options => options.UseSqlite($"Data Source={Path.Combine(dataDirectory, "library.db")}"));
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddProblemDetails();
var app = builder.Build();
app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();
await SeedDatabaseAsync(app.Services);

var livro = app.MapGroup("/livro");
livro.MapGet("/nome", async (IBookRepository repository, CancellationToken ct) => Results.Text((await repository.GetFeaturedAsync(ct)).GetName(), "text/plain; charset=utf-8"));
livro.MapGet("/tostring", async (IBookRepository repository, CancellationToken ct) => Results.Text((await repository.GetFeaturedAsync(ct)).ToString(), "text/plain; charset=utf-8"));
livro.MapGet("/autores", async (IBookRepository repository, CancellationToken ct) => Results.Text((await repository.GetFeaturedAsync(ct)).GetAuthorNames(), "text/plain; charset=utf-8"));
livro.MapGet("/ApresentarLivro", async (IBookRepository repository, CancellationToken ct) =>
{
    var book = await repository.GetFeaturedAsync(ct);
    var authors = string.Join("", book.Authors.Select(author => $"<li><span>{Html(author.Name)}</span><small>{Html(author.Email)}</small></li>"));
    var html = $$"""
        <!doctype html><html lang="pt-BR"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
        <title>{{Html(book.Name)}} — apresentação</title><link rel="stylesheet" href="/css/site.css"></head>
        <body class="presentation"><main class="book-sheet"><a class="back" href="/">← Voltar ao acervo</a><p class="eyebrow">Livro em destaque</p>
        <h1>{{Html(book.Name)}}</h1><div class="book-meta"><span>{{book.Authors.Count}} autores</span><span>{{book.Qty}} exemplares</span><span>{{book.Price.ToString("C", new System.Globalization.CultureInfo("pt-BR"))}}</span></div>
        <h2>Autores</h2><ul class="author-list">{{authors}}</ul></main></body></html>
        """;
    return Results.Content(html, "text/html; charset=utf-8");
});

var api = app.MapGroup("/api/books");
api.MapGet("/", async (IBookRepository repository, CancellationToken ct) => Results.Ok((await repository.GetAllAsync(ct)).Select(ToResponse)));
api.MapGet("/{id:int}", async (int id, IBookRepository repository, CancellationToken ct) => await repository.GetAsync(id, ct) is { } book ? Results.Ok(ToResponse(book)) : Results.NotFound());
api.MapPost("/", async (CreateBookRequest request, IBookRepository repository, CancellationToken ct) =>
{
    var validationErrors = Validate(request);
    if (validationErrors.Count > 0) return Results.ValidationProblem(validationErrors);
    var authors = request.Authors!.Select(author => new Author(author.Name, author.Email, author.Gender[0]));
    var saved = await repository.AddAsync(new Book(request.Name, authors, request.Price, request.Qty), ct);
    return Results.Created($"/api/books/{saved.Id}", ToResponse(saved));
});
api.MapDelete("/{id:int}", async (int id, IBookRepository repository, CancellationToken ct) => await repository.DeleteAsync(id, ct) ? Results.NoContent() : Results.NotFound());

Console.WriteLine("\n  Biblioteca Command pronta.");
Console.WriteLine("  Abra o endereço exibido abaixo no navegador.\n");
app.Run();

static object ToResponse(Book book) => new { book.Id, book.Name, book.Price, book.Qty, authorNames = book.GetAuthorNames(), authors = book.Authors.Select(author => new { author.Id, author.Name, author.Email, author.Gender }) };
static string Html(string value) => System.Net.WebUtility.HtmlEncode(value);
static Dictionary<string, string[]> Validate(CreateBookRequest request)
{
    var errors = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
    ValidateObject(request, string.Empty);
    for (var index = 0; index < (request.Authors?.Count ?? 0); index++) ValidateObject(request.Authors![index], $"authors[{index}].");
    return errors.ToDictionary(pair => pair.Key, pair => pair.Value.Distinct().ToArray());

    void ValidateObject(object value, string prefix)
    {
        var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        System.ComponentModel.DataAnnotations.Validator.TryValidateObject(value, new System.ComponentModel.DataAnnotations.ValidationContext(value), results, true);
        foreach (var result in results)
            foreach (var member in result.MemberNames.DefaultIfEmpty("request"))
            {
                var key = prefix + char.ToLowerInvariant(member[0]) + member[1..];
                if (!errors.TryGetValue(key, out var messages)) errors[key] = messages = [];
                messages.Add(result.ErrorMessage ?? "Valor inválido.");
            }
    }
}
static async Task SeedDatabaseAsync(IServiceProvider services)
{
    await using var scope = services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    await db.Database.EnsureCreatedAsync();
    if (await db.Books.AnyAsync()) return;
    db.Books.Add(new Book("Clean Code", [new Author("Robert C. Martin", "unclebob@example.com", 'M'), new Author("Michael Feathers", "michael@example.com", 'M')], 129.90, 12));
    db.Books.Add(new Book("Design Patterns", [new Author("Erich Gamma", "erich@example.com", 'M'), new Author("Richard Helm", "richard@example.com", 'M'), new Author("Ralph Johnson", "ralph@example.com", 'M'), new Author("John Vlissides", "john@example.com", 'M')], 159.90, 7));
    await db.SaveChangesAsync();
}

public partial class Program { }
