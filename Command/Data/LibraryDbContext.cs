using Command.Domain;
using Microsoft.EntityFrameworkCore;

namespace Command.Data;

public sealed class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(book => { book.Property(value => value.Name).HasMaxLength(160).IsRequired(); book.HasMany(value => value.Authors).WithMany(); });
        modelBuilder.Entity<Author>(author => { author.Property(value => value.Name).HasMaxLength(120).IsRequired(); author.Property(value => value.Email).HasMaxLength(180).IsRequired(); });
    }
}
