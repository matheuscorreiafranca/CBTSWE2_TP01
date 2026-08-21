using Command.Data;
using Command.Domain;
using Microsoft.EntityFrameworkCore;

namespace Command.Tests;

public sealed class BookRepositoryTests
{
    [Fact]
    public async Task Repository_PersistsAndLoadsBookWithAuthors()
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var db = new LibraryDbContext(options);
        var repository = new BookRepository(db);

        var saved = await repository.AddAsync(new Book("Refactoring", [new Author("Martin Fowler", "martin@example.com", 'M')], 87.50, 3));
        var loaded = await repository.GetAsync(saved.Id);

        Assert.NotNull(loaded);
        Assert.Equal("Martin Fowler", loaded.GetAuthorNames());
        Assert.Equal(3, loaded.GetQty());
    }
}
