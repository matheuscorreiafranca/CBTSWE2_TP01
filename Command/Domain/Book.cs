using System.Globalization;

namespace Command.Domain;

public sealed class Book
{
    private readonly string _name;
    private readonly Author[] _authors;
    private double _price;
    private int _qty;

    public Book(string name, Author[] authors, double price) : this(name, authors, price, 0)
    {
    }

    public Book(string name, Author[] authors, double price, int qty)
    {
        _name = string.IsNullOrWhiteSpace(name)
            ? throw new ArgumentException("O nome e obrigatorio.", nameof(name))
            : name.Trim();

        _authors = authors ?? throw new ArgumentNullException(nameof(authors));
        if (_authors.Length == 0)
        {
            throw new ArgumentException("Informe ao menos um autor.", nameof(authors));
        }

        SetPrice(price);
        SetQty(qty);
    }

    public string GetName() => _name;
    public Author[] GetAuthors() => _authors;
    public double GetPrice() => _price;
    public void SetPrice(double price) => _price = price >= 0 ? price : throw new ArgumentOutOfRangeException(nameof(price));
    public int GetQty() => _qty;
    public void SetQty(int qty) => _qty = qty >= 0 ? qty : throw new ArgumentOutOfRangeException(nameof(qty));
    public string GetAuthorNames() => string.Join(",", _authors.Select(author => author.Name));

    public override string ToString() =>
        $"Book[name={_name},authors={{{string.Join(",", _authors.Select(author => author.ToString()))}}},price={_price.ToString("0.00", CultureInfo.InvariantCulture)},qty={_qty}]";
}
