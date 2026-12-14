using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryHub.Api.Dtos;

public record CreateBookRequest(
    [Required, MaxLength(300)] string Title,
    [Required, MaxLength(200)] string Author,
    [Required] string Isbn,
    [property: JsonRequired][Range(1450, 2100)] int Year,
    [property: JsonRequired][Range(1, 1000)] int Copies);

public record CreateReaderRequest(
    [Required, MaxLength(200)] string FullName,
    [Required, EmailAddress] string Email);

public record IssueLoanRequest(
    [property: JsonRequired][Range(1, int.MaxValue)] int BookId,
    [property: JsonRequired][Range(1, int.MaxValue)] int ReaderId);
