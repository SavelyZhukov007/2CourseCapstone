namespace MultiAppSuite.Core.ATM;

public sealed class TransactionRecord
{
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public string CardNumber { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string TargetCardNumber { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
