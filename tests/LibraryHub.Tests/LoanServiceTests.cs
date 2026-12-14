using LibraryHub.Api.Data;
using LibraryHub.Api.Models;
using LibraryHub.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LibraryHub.Tests;

public class LoanServiceTests
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 11, 1, 9, 0, 0, TimeSpan.Zero));
    private readonly LibraryDbContext _db;
    private readonly LoanService _service;

    public LoanServiceTests()
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new LibraryDbContext(options);
        _db.Books.Add(new Book { Id = 1, Title = "Clean Code", Author = "R. Martin", Isbn = "9780132350884", TotalCopies = 1, AvailableCopies = 1 });
        _db.Books.Add(new Book { Id = 2, Title = "DevOps", Author = "G. Kim", Isbn = "9781942788003", TotalCopies = 10, AvailableCopies = 10 });
        _db.Readers.Add(new Reader { Id = 1, FullName = "Іван", Email = "i@example.com" });
        _db.Readers.Add(new Reader { Id = 2, FullName = "Блокований", Email = "b@example.com", IsBlocked = true });
        _db.SaveChanges();

        var policy = Options.Create(new LoanPolicy { MaxActiveLoansPerReader = 2, LoanPeriodDays = 14, FinePerDay = 5m, MaxFine = 500m });
        _service = new LoanService(_db, policy, _clock);
    }

    [Fact]
    public async Task Issue_DecreasesAvailableCopies_AndSetsDueDate()
    {
        var loan = await _service.IssueAsync(1, 1);

        Assert.Equal(0, (await _db.Books.FindAsync(1))!.AvailableCopies);
        Assert.Equal(_clock.GetUtcNow().UtcDateTime.AddDays(14), loan.DueAt);
    }

    [Fact]
    public async Task Issue_NoCopies_Throws409()
    {
        await _service.IssueAsync(1, 1);
        var ex = await Assert.ThrowsAsync<LibraryException>(() => _service.IssueAsync(1, 1));
        Assert.Equal(409, ex.StatusCode);
    }

    [Fact]
    public async Task Issue_BlockedReader_Throws()
    {
        var ex = await Assert.ThrowsAsync<LibraryException>(() => _service.IssueAsync(2, 2));
        Assert.Contains("заблоковано", ex.Message);
    }

    [Fact]
    public async Task Issue_LimitExceeded_Throws()
    {
        await _service.IssueAsync(2, 1);
        await _service.IssueAsync(2, 1);
        await Assert.ThrowsAsync<LibraryException>(() => _service.IssueAsync(2, 1));
    }

    [Theory]
    [InlineData(99, 1)]
    [InlineData(1, 99)]
    public async Task Issue_UnknownEntity_Throws404(int bookId, int readerId)
    {
        var ex = await Assert.ThrowsAsync<LibraryException>(() => _service.IssueAsync(bookId, readerId));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task Return_Late_CalculatesFine_AndRestoresCopy()
    {
        var loan = await _service.IssueAsync(1, 1);
        _clock.Advance(TimeSpan.FromDays(17));

        var returned = await _service.ReturnAsync(loan.Id);

        Assert.Equal(15m, returned.Fine);
        Assert.Equal(1, (await _db.Books.FindAsync(1))!.AvailableCopies);
    }

    [Fact]
    public async Task Return_Twice_Throws()
    {
        var loan = await _service.IssueAsync(1, 1);
        await _service.ReturnAsync(loan.Id);
        await Assert.ThrowsAsync<LibraryException>(() => _service.ReturnAsync(loan.Id));
    }

    [Fact]
    public async Task Return_Unknown_Throws404()
    {
        var ex = await Assert.ThrowsAsync<LibraryException>(() => _service.ReturnAsync(12345));
        Assert.Equal(404, ex.StatusCode);
    }

    [Fact]
    public async Task Overdue_ReturnsOnlyExpiredActiveLoans()
    {
        await _service.IssueAsync(1, 1);
        _clock.Advance(TimeSpan.FromDays(20));
        await _service.IssueAsync(2, 1);

        var overdue = await _service.GetOverdueAsync();

        Assert.Single(overdue);
        Assert.Equal(1, overdue[0].BookId);
    }
}
