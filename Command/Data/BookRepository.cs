using Command.Domain;
using Microsoft.EntityFrameworkCore;

namespace Command.Data;

public interface IBookRepository
{
    Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Book?> GetAsync(int id, CancellationToken cancellationToken = default);
    Task<Book> GetFeaturedAsync(CancellationToken cancellationToken = default);
    Task<Book> AddAsync(Book book, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public sealed class BookRepository(LibraryDbContext db) : IBookRepository
{
    public async Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default) => await db.Books.Include(book => book.Authors).AsNoTracking().OrderBy(book => book.Name).ToListAsync(cancellationToken);
    public Task<Book?> GetAsync(int id, CancellationToken cancellationToken = default) => db.Books.Include(book => book.Authors).FirstOrDefaultAsync(book => book.Id == id, cancellationToken);
    public async Task<Book> GetFeaturedAsync(CancellationToken cancellationToken = default) => await db.Books.Include(book => book.Authors).AsNoTracking().OrderBy(book => book.Id).FirstAsync(cancellationToken);
    public async Task<Book> AddAsync(Book book, CancellationToken cancellationToken = default) { db.Books.Add(book); await db.SaveChangesAsync(cancellationToken); return book; }
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) { var book = await GetAsync(id, cancellationToken); if (book is null) return false; db.Books.Remove(book); await db.SaveChangesAsync(cancellationToken); return true; }
}
