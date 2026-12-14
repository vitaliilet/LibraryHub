namespace LibraryHub.Api.Services;

/// <summary>Розрахунок штрафу за прострочене повернення.</summary>
public static class FineCalculator
{
    public static decimal Calculate(DateTime dueAt, DateTime returnedAt, decimal finePerDay, decimal maxFine)
    {
        if (finePerDay < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(finePerDay), "Штраф не може бути від'ємним.");
        }

        var overdueDays = (int)Math.Ceiling((returnedAt - dueAt).TotalDays);
        if (overdueDays <= 0)
        {
            return 0m;
        }

        return Math.Min(overdueDays * finePerDay, maxFine);
    }
}
