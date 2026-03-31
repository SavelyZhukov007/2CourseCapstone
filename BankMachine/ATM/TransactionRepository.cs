namespace MultiAppSuite.Core.ATM;

public sealed class TransactionRepository
{
    private const int CardNumberLength = 19;
    private const int TypeLength = 20;
    private const int TargetCardLength = 19;
    private const int DescriptionLength = 80;

    private readonly string _filePath;

    public TransactionRepository(string filePath)
    {
        _filePath = filePath;
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        if (!File.Exists(_filePath))
        {
            using var _ = File.Create(_filePath);
        }
    }

    public void Append(TransactionRecord record)
    {
        using var stream = File.Open(_filePath, FileMode.Append, FileAccess.Write, FileShare.None);
        using var writer = FixedStringBinary.CreateWriter(stream);

        writer.Write(record.Timestamp.ToBinary());
        FixedStringBinary.WriteFixedString(writer, record.CardNumber, CardNumberLength);
        FixedStringBinary.WriteFixedString(writer, record.Type, TypeLength);
        FixedStringBinary.WriteDecimal(writer, record.Amount);
        FixedStringBinary.WriteFixedString(writer, record.TargetCardNumber, TargetCardLength);
        FixedStringBinary.WriteFixedString(writer, record.Description, DescriptionLength);
    }

    public IReadOnlyList<TransactionRecord> GetByCardNumber(string cardNumber, int maxCount = 20)
    {
        var records = new List<TransactionRecord>();

        using var stream = File.Open(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = FixedStringBinary.CreateReader(stream);

        while (stream.Position < stream.Length)
        {
            var record = new TransactionRecord
            {
                Timestamp = DateTime.FromBinary(reader.ReadInt64()),
                CardNumber = FixedStringBinary.ReadFixedString(reader, CardNumberLength),
                Type = FixedStringBinary.ReadFixedString(reader, TypeLength),
                Amount = FixedStringBinary.ReadDecimal(reader),
                TargetCardNumber = FixedStringBinary.ReadFixedString(reader, TargetCardLength),
                Description = FixedStringBinary.ReadFixedString(reader, DescriptionLength)
            };

            if (record.CardNumber == cardNumber)
            {
                records.Add(record);
            }
        }

        return records
            .OrderByDescending(record => record.Timestamp)
            .Take(maxCount)
            .ToList();
    }
}
