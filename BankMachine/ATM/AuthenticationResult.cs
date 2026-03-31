namespace MultiAppSuite.Core.ATM;

public sealed class AuthenticationResult
{
    public bool Success { get; init; }

    public string Message { get; init; } = string.Empty;

    public Account? Account { get; init; }

    public static AuthenticationResult Ok(Account account, string message)
        => new()
        {
            Success = true,
            Message = message,
            Account = account.Clone()
        };

    public static AuthenticationResult Fail(string message)
        => new()
        {
            Success = false,
            Message = message
        };
}
