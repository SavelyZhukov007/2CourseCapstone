using System.Text;

namespace MultiAppSuite.Core.ATM;

internal static class FixedStringBinary
{
    public static BinaryWriter CreateWriter(Stream stream)
        => new(stream, Encoding.Unicode, leaveOpen: true);

    public static BinaryReader CreateReader(Stream stream)
        => new(stream, Encoding.Unicode, leaveOpen: true);

    public static void WriteFixedString(BinaryWriter writer, string value, int length)
    {
        value ??= string.Empty;
        var text = value.Length > length ? value[..length] : value;

        for (var i = 0; i < length; i++)
        {
            writer.Write(i < text.Length ? text[i] : '\0');
        }
    }

    public static string ReadFixedString(BinaryReader reader, int length)
    {
        var chars = new char[length];
        for (var i = 0; i < length; i++)
        {
            chars[i] = reader.ReadChar();
        }

        return new string(chars).TrimEnd('\0');
    }

    public static void WriteDecimal(BinaryWriter writer, decimal value)
    {
        foreach (var bit in decimal.GetBits(value))
        {
            writer.Write(bit);
        }
    }

    public static decimal ReadDecimal(BinaryReader reader)
    {
        Span<int> bits = stackalloc int[4];
        for (var i = 0; i < bits.Length; i++)
        {
            bits[i] = reader.ReadInt32();
        }

        return new decimal(bits);
    }
}
