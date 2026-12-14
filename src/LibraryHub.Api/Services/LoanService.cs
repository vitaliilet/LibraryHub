using LibraryHub.Api.Data;
using LibraryHub.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LibraryHub.Api.Services;

/// <summary>Бізнес-логіка видачі та повернення книг.</summary>
public class LoanService(LibraryDbContext db, IOptions<LoanPolicy> policy, TimeProvider clock)
{
    private readonly LoanPolicy _policy = policy.Value;

    public async Task<Loan> IssueAsync(int bookId, int readerId, CancellationToken ct = default)
    {
        var book = await db.Books.FindAsync([bookId], ct)
            ?? throw new LibraryException($"Книгу {bookId} не знайдено.", StatusCodes.Status404NotFound);
        var reader = await db.Readers.FindAsync([readerId], ct)
            ?? throw new LibraryException($"Читача {readerId} не знайдено.", StatusCodes.Status404NotFound);

        if (reader.IsBlocked)
        {
            throw new LibraryException("Читача заблоковано.", StatusCodes.Status409Conflict);
        }

        if (book.AvailableCopies <= 0)
        {
            throw new LibraryException("Немає вільних примірників книги.", StatusCodes.Status409Conflict);
        }

        var activeLoans = await db.Loans.CountAsync(l => l.ReaderId == readerId && l.ReturnedAt == null, ct);
        if (activeLoans >= _policy.MaxActiveLoansPerReader)
        {
            throw new LibraryException(
                $"Перевищено ліміт одночасних видач ({_policy.MaxActiveLoansPerReader}).",
                StatusCodes.Status409Conflict);
        }

        var now = clock.GetUtcNow().UtcDateTime;
        var loan = new Loan
        {
            BookId = bookId,
            ReaderId = readerId,
            IssuedAt = now,
            DueAt = now.AddDays(_policy.LoanPeriodDays),
        };

        book.AvailableCopies--;
        db.Loans.Add(loan);
        await db.SaveChangesAsync(ct);
        return loan;
    }

    public async Task<Loan> ReturnAsync(int loanId, CancellationToken ct = default)
    {
        var loan = await db.Loans.Include(l => l.Book).FirstOrDefaultAsync(l => l.Id == loanId, ct)
            ?? throw new LibraryException($"Видачу {loanId} не знайдено.", StatusCodes.Status404NotFound);

        if (!loan.IsActive)
        {
            throw new LibraryException("Книгу вже повернуто.", StatusCodes.Status409Conflict);
        }

        var now = clock.GetUtcNow().UtcDateTime;
        loan.ReturnedAt = now;
        loan.Fine = FineCalculator.Calculate(loan.DueAt, now, _policy.FinePerDay, _policy.MaxFine);
        loan.Book!.AvailableCopies++;

        await db.SaveChangesAsync(ct);
        return loan;
    }

    public Task<List<Loan>> GetOverdueAsync(CancellationToken ct = default)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        return db.Loans
            .Where(l => l.ReturnedAt == null && l.DueAt < now)
            .OrderBy(l => l.DueAt)
            .ToListAsync(ct);
    }
}
