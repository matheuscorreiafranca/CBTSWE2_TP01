using Command.Domain;

namespace Command;

public static class TesteBook
{
    public static Book CriarLivroComMaisDeUmAutor()
    {
        Author[] autores =
        [
            new Author("Marco Tulio Valente", "marco.valente@example.com", 'M'),
            new Author("Martin Fowler", "martin.fowler@example.com", 'M')
        ];

        return new Book("Engenharia de Software Moderna", autores, 129.90, 7);
    }

    public static void ApresentarNoPrompt()
    {
        var book = CriarLivroComMaisDeUmAutor();

        Console.WriteLine("==================================================");
        Console.WriteLine("CBTSWE2 - Trabalho Pratico 01");
        Console.WriteLine("Dupla: Matheus Correia de Franca e Davi Leite Coelho");
        Console.WriteLine("==================================================");
        Console.WriteLine();
        Console.WriteLine("Classe de testes - demonstracao dos metodos de Book");
        Console.WriteLine($"getName(): {book.GetName()}");
        Console.WriteLine($"getAuthors(): {string.Join(" | ", book.GetAuthors().Select(author => author.ToString()))}");
        Console.WriteLine($"getPrice(): {book.GetPrice():0.00}");
        Console.WriteLine($"getQty(): {book.GetQty()}");

        book.SetPrice(139.90);
        book.SetQty(10);

        Console.WriteLine($"setPrice(139.90) -> getPrice(): {book.GetPrice():0.00}");
        Console.WriteLine($"setQty(10) -> getQty(): {book.GetQty()}");
        Console.WriteLine($"toString(): {book}");
        Console.WriteLine($"GetAuthorNames(): {book.GetAuthorNames()}");
        Console.WriteLine();
    }
}
