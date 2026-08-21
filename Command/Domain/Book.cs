using System.Globalization;

namespace Command.Domain;

public sealed class Book
{
    private Book() { }
    public Book(string name, IEnumerable<Author> authors, double price) : this(name, authors, price, 0) { }
    public Book(string name, IEnumerable<Author> authors, double price, int qty)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("O nome é obrigatório.", nameof(name)) : name.Trim();
        Authors = authors?.ToList() ?? throw new ArgumentNullException(nameof(authors));
        if (Authors.Count == 0) throw new ArgumentException("Informe ao menos um autor.", nameof(authors));
        SetPrice(price); SetQty(qty);
    }
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public List<Author> Authors { get; private set; } = [];
    public double Price { get; private set; }
    public int Qty { get; private set; }
    public string GetName() => Name;
    public IReadOnlyList<Author> GetAuthors() => Authors.AsReadOnly();
    public double GetPrice() => Price;
    public void SetPrice(double price) => Price = price >= 0 && !double.IsNaN(price) && !double.IsInfinity(price) ? price : throw new ArgumentOutOfRangeException(nameof(price), "O preço não pode ser negativo.");
    public int GetQty() => Qty;
    public void SetQty(int qty) => Qty = qty >= 0 ? qty : throw new ArgumentOutOfRangeException(nameof(qty), "A quantidade não pode ser negativa.");
    public string GetAuthorNames() => string.Join(',', Authors.Select(author => author.Name));
    public override string ToString() => $"Book[name={Name},authors={{{string.Join(',', Authors)}}},price={Price.ToString("0.00", CultureInfo.InvariantCulture)},qty={Qty}]";
}
