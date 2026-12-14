using LibraryHub.Api.Services;

namespace LibraryHub.Tests;

public class IsbnValidatorTests
{
    [Theory]
    [InlineData("9780132350884")]
    [InlineData("978-0-321-60191-9")]
    [InlineData("978 1942788003")]
    public void ValidIsbn_ReturnsTrue(string isbn) => Assert.True(IsbnValidator.IsValidIsbn13(isbn));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("12345")]
    [InlineData("9780132350885")]
    [InlineData("97801323508AB")]
    public void InvalidIsbn_ReturnsFalse(string? isbn) => Assert.False(IsbnValidator.IsValidIsbn13(isbn));
}
