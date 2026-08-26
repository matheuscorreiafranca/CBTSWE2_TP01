using Command;
using Command.Data;

TesteBook.ApresentarNoPrompt();

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
    WebRootPath = Path.Combine(AppContext.BaseDirectory, "wwwroot")
});
builder.Services.AddSingleton<BookRepository>();

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/livro/nome", (BookRepository repository) =>
{
    var book = repository.GetBook();
    return Results.Text(book.GetName(), "text/plain; charset=utf-8");
});

app.MapGet("/livro/tostring", (BookRepository repository) =>
{
    var book = repository.GetBook();
    return Results.Text(book.ToString(), "text/plain; charset=utf-8");
});

app.MapGet("/livro/autores", (BookRepository repository) =>
{
    var book = repository.GetBook();
    return Results.Text(book.GetAuthorNames(), "text/plain; charset=utf-8");
});

app.MapGet("/livro/ApresentarLivro", (BookRepository repository) =>
{
    var book = repository.GetBook();
    var authors = string.Join(Environment.NewLine, book.GetAuthors().Select(author => $"<li>{Html(author.Name)}</li>"));

    var html = $$"""
        <!doctype html>
        <html lang="pt-BR">
        <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>{{Html(book.GetName())}}</title>
            <link rel="stylesheet" href="/css/site.css">
        </head>
        <body>
            <main class="page">
                <p class="subject">CBTSWE2 - Trabalho Pratico 01</p>
                <h1>{{Html(book.GetName())}}</h1>
                <p class="team">Matheus Correia de Franca e Davi Leite Coelho</p>
                <section>
                    <h2>Autores</h2>
                    <ul>
                        {{authors}}
                    </ul>
                </section>
            </main>
        </body>
        </html>
        """;

    return Results.Content(html, "text/html; charset=utf-8");
});

Console.WriteLine("Aplicacao web hospedada no projeto Command.");
Console.WriteLine("Rotas solicitadas:");
Console.WriteLine("  /livro/nome");
Console.WriteLine("  /livro/tostring");
Console.WriteLine("  /livro/autores");
Console.WriteLine("  /livro/ApresentarLivro");
Console.WriteLine();

app.Run();

static string Html(string value) => System.Net.WebUtility.HtmlEncode(value);

public partial class Program
{
}
