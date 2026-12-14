using LibraryHub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryHub.Api.Data;

/// <summary>Початкове наповнення БД демонстраційними даними.</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(LibraryDbContext db, TimeProvider clock, CancellationToken ct = default)
    {
        if (await db.Books.AnyAsync(ct))
        {
            return;
        }

        db.Books.AddRange(
            new Book { Title = "Кобзар", Author = "Тарас Шевченко", Isbn = "9789660359531", Year = 1840, TotalCopies = 5, AvailableCopies = 5 },
            new Book { Title = "Clean Code", Author = "Robert C. Martin", Isbn = "9780132350884", Year = 2008, TotalCopies = 3, AvailableCopies = 3 },
            new Book { Title = "The DevOps Handbook", Author = "Gene Kim", Isbn = "9781942788003", Year = 2016, TotalCopies = 2, AvailableCopies = 2 },
            new Book { Title = "Continuous Delivery", Author = "Jez Humble", Isbn = "9780321601919", Year = 2010, TotalCopies = 2, AvailableCopies = 2 });

        db.Readers.AddRange(
            new Reader { FullName = "Іван Петренко", Email = "ivan.petrenko@example.com", RegisteredAt = clock.GetUtcNow().UtcDateTime },
            new Reader { FullName = "Олена Коваль", Email = "olena.koval@example.com", RegisteredAt = clock.GetUtcNow().UtcDateTime });

        await db.SaveChangesAsync(ct);
    }
}
