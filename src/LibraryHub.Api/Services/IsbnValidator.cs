namespace LibraryHub.Api.Services;

/// <summary>Перевірка коректності ISBN-13 за контрольною цифрою.</summary>
public static class IsbnValidator
{
    public static bool IsValidIsbn13(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
        {
            return false;
        }

        var digits = isbn.Replace("-", string.Empty).Replace(" ", string.Empty);
        if (digits.Length != 13 || !digits.All(char.IsAsciiDigit))
        {
            return false;
        }

        var sum = 0;
        for (var i = 0; i < 12; i++)
        {
            var d = digits[i] - '0';
            sum += i % 2 == 0 ? d : d * 3;
        }

        var check = (10 - sum % 10) % 10;
        return check == digits[12] - '0';
    }
}
