using Command.Domain;

namespace Command.Tests;

public sealed class BookTests
{
    private static Book CreateBook() => new("The Pragmatic Programmer",
    [
        new Author("David Thomas", "dave@example.com", 'M'),
        new Author("Andrew Hunt", "andy@example.com", 'M')
    ], 99.90, 5);

    [Fact]
    public void Book_WithMultipleAuthors_DemonstratesEveryDiagramMethod()
    {
        var book = CreateBook();

        Assert.Equal("The Pragmatic Programmer", book.GetName());
        Assert.Equal(2, book.GetAuthors().Length);
        Assert.Equal(99.90, book.GetPrice());
        Assert.Equal(5, book.GetQty());

        book.SetPrice(109.90);
        book.SetQty(8);

        Assert.Equal(109.90, book.GetPrice());
        Assert.Equal(8, book.GetQty());
        Assert.Equal("David Thomas,Andrew Hunt", book.GetAuthorNames());
        Assert.Equal("Book[name=The Pragmatic Programmer,authors={Author[name=David Thomas,email=dave@example.com,gender=M],Author[name=Andrew Hunt,email=andy@example.com,gender=M]},price=109.90,qty=8]", book.ToString());
    }

    [Fact]
    public void ThreeArgumentConstructor_DefaultsQuantityToZero()
    {
        var book = new Book("Domain-Driven Design", [new Author("Eric Evans", "eric@example.com", 'M')], 120);
        Assert.Equal(0, book.GetQty());
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(double.NaN)]
    public void SetPrice_RejectsInvalidValues(double price) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateBook().SetPrice(price));

    [Fact]
    public void SetQty_RejectsNegativeValue() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateBook().SetQty(-1));
}
