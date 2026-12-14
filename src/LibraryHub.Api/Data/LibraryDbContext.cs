using LibraryHub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryHub.Api.Data;

public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Reader> Readers => Set<Reader>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(b =>
        {
            b.Property(x => x.Title).HasMaxLength(300).IsRequired();
            b.Property(x => x.Author).HasMaxLength(200).IsRequired();
            b.Property(x => x.Isbn).HasMaxLength(20).IsRequired();
            b.HasIndex(x => x.Isbn).IsUnique();
        });

        modelBuilder.Entity<Reader>(r =>
        {
            r.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            r.Property(x => x.Email).HasMaxLength(200).IsRequired();
            r.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Loan>(l =>
        {
            l.Property(x => x.Fine).HasPrecision(10, 2);
            l.Ignore(x => x.IsActive);
        });
    }
}
