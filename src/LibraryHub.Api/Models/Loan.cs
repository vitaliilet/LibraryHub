namespace LibraryHub.Api.Models;

/// <summary>Видача книги читачу.</summary>
public class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public int ReaderId { get; set; }
    public Reader? Reader { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime DueAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public decimal Fine { get; set; }

    public bool IsActive => ReturnedAt is null;
}
