namespace MultiAppSuite.Core.ATM;

public static class PinProtector
{
    private const byte XorKey = 0x5A;

    public static string Protect(string pin)
    {
        if (string.IsNullOrWhiteSpace(pin))
        {
            throw new ArgumentException("PIN не может быть пустым.", nameof(pin));
        }

        var bytes = System.Text.Encoding.UTF8.GetBytes(pin.Trim());
        for (var i = 0; i < bytes.Length; i++)
        {
            bytes[i] ^= XorKey;
        }

        return Convert.ToBase64String(bytes);
    }

    public static bool Verify(string pin, string protectedPin)
        => Protect(pin) == protectedPin;
}
