namespace LibraryHub.Api.Models;

/// <summary>Читач бібліотеки.</summary>
public class Reader
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }
    public bool IsBlocked { get; set; }
}
