namespace MultiAppSuite.Core.ATM;

public sealed class Account
{
    public string CardNumber { get; set; } = string.Empty;

    public string OwnerName { get; set; } = string.Empty;

    public string EncryptedPin { get; set; } = string.Empty;

    public decimal Balance { get; set; }

    public bool IsBlocked { get; set; }

    public int FailedAttempts { get; set; }

    public Account Clone()
    {
        return new Account
        {
            CardNumber = CardNumber,
            OwnerName = OwnerName,
            EncryptedPin = EncryptedPin,
            Balance = Balance,
            IsBlocked = IsBlocked,
            FailedAttempts = FailedAttempts
        };
    }
}
