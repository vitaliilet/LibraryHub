namespace LibraryHub.Api.Services;

/// <summary>Параметри правил видачі (налаштовуються через appsettings.json).</summary>
public class LoanPolicy
{
    public const string SectionName = "LoanPolicy";

    public int MaxActiveLoansPerReader { get; set; } = 5;
    public int LoanPeriodDays { get; set; } = 14;
    public decimal FinePerDay { get; set; } = 5m;
    public decimal MaxFine { get; set; } = 500m;
}
