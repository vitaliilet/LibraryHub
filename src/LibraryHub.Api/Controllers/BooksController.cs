using LibraryHub.Api.Data;
using LibraryHub.Api.Dtos;
using LibraryHub.Api.Models;
using LibraryHub.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryHub.Api.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController(LibraryDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<Book>> GetAll([FromQuery] string? search, CancellationToken ct)
    {
        var query = db.Books.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim().ToLowerInvariant()}%";
            query = query.Where(b => EF.Functions.Like(b.Title.ToLower(), pattern) || EF.Functions.Like(b.Author.ToLower(), pattern));
        }

        return await query.OrderBy(b => b.Title).ToListAsync(ct);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Book>> GetById(int id, CancellationToken ct)
    {
        var book = await db.Books.FindAsync([id], ct);
        return book is null ? NotFound() : book;
    }

    [HttpPost]
    public async Task<ActionResult<Book>> Create(CreateBookRequest request, CancellationToken ct)
    {
        if (!IsbnValidator.IsValidIsbn13(request.Isbn))
        {
            return ValidationProblem(detail: "Некоректний ISBN-13.");
        }

        var isbn = request.Isbn.Replace("-", string.Empty);
        if (await db.Books.AnyAsync(b => b.Isbn == isbn, ct))
        {
            return Conflict("Книга з таким ISBN вже існує.");
        }

        var book = new Book
        {
            Title = request.Title,
            Author = request.Author,
            Isbn = isbn,
            Year = request.Year,
            TotalCopies = request.Copies,
            AvailableCopies = request.Copies,
        };
        db.Books.Add(book);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var book = await db.Books.FindAsync([id], ct);
        if (book is null)
        {
            return NotFound();
        }

        if (await db.Loans.AnyAsync(l => l.BookId == id && l.ReturnedAt == null, ct))
        {
            return Conflict("Книга має активні видачі.");
        }

        db.Books.Remove(book);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
