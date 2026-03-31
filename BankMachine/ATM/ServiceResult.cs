namespace MultiAppSuite.Core.ATM;

public sealed class ServiceResult
{
    public bool Success { get; init; }

    public string Message { get; init; } = string.Empty;

    public decimal? Balance { get; init; }

    public static ServiceResult Ok(string message, decimal? balance = null)
        => new()
        {
            Success = true,
            Message = message,
            Balance = balance
        };

    public static ServiceResult Fail(string message)
        => new()
        {
            Success = false,
            Message = message
        };
}
