namespace MultiAppSuite.Core.ATM;

public sealed class AccountRepository
{
    private const int CardNumberLength = 19;
    private const int OwnerNameLength = 40;
    private const int PinLength = 64;

    private readonly string _dataFilePath;
    private readonly string _indexFilePath;
    private readonly Dictionary<string, long> _cardIndex = [];

    public AccountRepository(string dataFilePath, string indexFilePath)
    {
        _dataFilePath = dataFilePath;
        _indexFilePath = indexFilePath;

        Directory.CreateDirectory(Path.GetDirectoryName(_dataFilePath)!);
        if (!File.Exists(_dataFilePath))
        {
            using var _ = File.Create(_dataFilePath);
        }

        LoadIndex();
    }

    public void EnsureSeedData()
    {
        if (new FileInfo(_dataFilePath).Length > 0)
        {
            return;
        }

        Append(new Account
        {
            CardNumber = "5555444433332222",
            OwnerName = "Иван Петров",
            EncryptedPin = PinProtector.Protect("1234"),
            Balance = 25000m
        });

        Append(new Account
        {
            CardNumber = "4000123412341234",
            OwnerName = "Мария Смирнова",
            EncryptedPin = PinProtector.Protect("4321"),
            Balance = 18500m
        });

        Append(new Account
        {
            CardNumber = "2200777788889999",
            OwnerName = "Алексей Иванов",
            EncryptedPin = PinProtector.Protect("1111"),
            Balance = 50000m
        });
    }

    public IReadOnlyList<Account> GetAll()
    {
        var result = new List<Account>();

        using var stream = File.Open(_dataFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = FixedStringBinary.CreateReader(stream);

        while (stream.Position < stream.Length)
        {
            result.Add(ReadRecord(reader));
        }

        return result;
    }

    public Account? GetByCardNumber(string cardNumber)
    {
        if (!_cardIndex.TryGetValue(cardNumber, out var offset))
        {
            return null;
        }

        using var stream = File.Open(_dataFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        stream.Seek(offset, SeekOrigin.Begin);
        using var reader = FixedStringBinary.CreateReader(stream);
        return ReadRecord(reader);
    }

    public void Update(Account account)
    {
        if (!_cardIndex.TryGetValue(account.CardNumber, out var offset))
        {
            throw new InvalidOperationException("Счёт не найден.");
        }

        using var stream = File.Open(_dataFilePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        stream.Seek(offset, SeekOrigin.Begin);
        using var writer = FixedStringBinary.CreateWriter(stream);
        WriteRecord(writer, account);
    }

    public void Append(Account account)
    {
        if (_cardIndex.ContainsKey(account.CardNumber))
        {
            throw new InvalidOperationException("Карта уже существует.");
        }

        using var stream = File.Open(_dataFilePath, FileMode.Append, FileAccess.Write, FileShare.None);
        var offset = stream.Position;
        using var writer = FixedStringBinary.CreateWriter(stream);
        WriteRecord(writer, account);

        _cardIndex[account.CardNumber] = offset;
        SaveIndex();
    }

    private void LoadIndex()
    {
        _cardIndex.Clear();

        if (File.Exists(_indexFilePath))
        {
            using var stream = File.Open(_indexFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new BinaryReader(stream);

            if (stream.Length > 0)
            {
                var count = reader.ReadInt32();
                for (var i = 0; i < count; i++)
                {
                    var cardNumber = reader.ReadString();
                    var offset = reader.ReadInt64();
                    _cardIndex[cardNumber] = offset;
                }

                return;
            }
        }

        RebuildIndex();
    }

    private void RebuildIndex()
    {
        _cardIndex.Clear();

        using var stream = File.Open(_dataFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = FixedStringBinary.CreateReader(stream);

        while (stream.Position < stream.Length)
        {
            var offset = stream.Position;
            var account = ReadRecord(reader);
            _cardIndex[account.CardNumber] = offset;
        }

        SaveIndex();
    }

    private void SaveIndex()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_indexFilePath)!);

        using var stream = File.Open(_indexFilePath, FileMode.Create, FileAccess.Write, FileShare.None);
        using var writer = new BinaryWriter(stream);
        writer.Write(_cardIndex.Count);

        foreach (var pair in _cardIndex)
        {
            writer.Write(pair.Key);
            writer.Write(pair.Value);
        }
    }

    private static void WriteRecord(BinaryWriter writer, Account account)
    {
        FixedStringBinary.WriteFixedString(writer, account.CardNumber, CardNumberLength);
        FixedStringBinary.WriteFixedString(writer, account.OwnerName, OwnerNameLength);
        FixedStringBinary.WriteFixedString(writer, account.EncryptedPin, PinLength);
        FixedStringBinary.WriteDecimal(writer, account.Balance);
        writer.Write(account.IsBlocked);
        writer.Write(account.FailedAttempts);
    }

    private static Account ReadRecord(BinaryReader reader)
    {
        return new Account
        {
            CardNumber = FixedStringBinary.ReadFixedString(reader, CardNumberLength),
            OwnerName = FixedStringBinary.ReadFixedString(reader, OwnerNameLength),
            EncryptedPin = FixedStringBinary.ReadFixedString(reader, PinLength),
            Balance = FixedStringBinary.ReadDecimal(reader),
            IsBlocked = reader.ReadBoolean(),
            FailedAttempts = reader.ReadInt32()
        };
    }
}
