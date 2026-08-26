using Command.Domain;

namespace Command.Data;

public sealed class BookRepository
{
    private readonly string _csvPath;

    public BookRepository(IWebHostEnvironment environment)
    {
        _csvPath = Path.Combine(environment.ContentRootPath, "Data", "livros.csv");
    }

    public Book GetBook()
    {
        if (!File.Exists(_csvPath))
        {
            throw new FileNotFoundException("Arquivo CSV nao encontrado.", _csvPath);
        }

        var line = File.ReadLines(_csvPath)
            .Skip(1)
            .FirstOrDefault(row => !string.IsNullOrWhiteSpace(row));

        if (line is null)
        {
            throw new InvalidOperationException("O arquivo CSV nao possui livros cadastrados.");
        }

        return ParseBook(line);
    }

    private static Book ParseBook(string line)
    {
        var columns = line.Split(';');
        if (columns.Length != 4)
        {
            throw new FormatException("Formato esperado: nome;preco;quantidade;autor|email|genero,autor|email|genero");
        }

        var authors = columns[3]
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(ParseAuthor)
            .ToArray();

        return new Book(
            columns[0],
            authors,
            double.Parse(columns[1], System.Globalization.CultureInfo.InvariantCulture),
            int.Parse(columns[2], System.Globalization.CultureInfo.InvariantCulture));
    }

    private static Author ParseAuthor(string value)
    {
        var parts = value.Split('|', StringSplitOptions.TrimEntries);
        if (parts.Length != 3)
        {
            throw new FormatException("Formato esperado para autor: nome|email|genero");
        }

        return new Author(parts[0], parts[1], parts[2][0]);
    }
}
