using LibraryHub.Api.Data;
using LibraryHub.Api.Dtos;
using LibraryHub.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryHub.Api.Controllers;

[ApiController]
[Route("api/readers")]
public class ReadersController(LibraryDbContext db, TimeProvider clock) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<Reader>> GetAll(CancellationToken ct) =>
        await db.Readers.AsNoTracking().OrderBy(r => r.FullName).ToListAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Reader>> GetById(int id, CancellationToken ct)
    {
        var reader = await db.Readers.FindAsync([id], ct);
        return reader is null ? NotFound() : reader;
    }

    [HttpPost]
    public async Task<ActionResult<Reader>> Create(CreateReaderRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Readers.AnyAsync(r => r.Email == email, ct))
        {
            return Conflict("Читач з таким email вже зареєстрований.");
        }

        var reader = new Reader
        {
            FullName = request.FullName.Trim(),
            Email = email,
            RegisteredAt = clock.GetUtcNow().UtcDateTime,
        };
        db.Readers.Add(reader);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = reader.Id }, reader);
    }

    [HttpPost("{id:int}/block")]
    public async Task<IActionResult> Block(int id, CancellationToken ct)
    {
        var reader = await db.Readers.FindAsync([id], ct);
        if (reader is null)
        {
            return NotFound();
        }

        reader.IsBlocked = true;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
