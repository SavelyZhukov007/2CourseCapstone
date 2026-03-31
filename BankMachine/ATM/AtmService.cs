namespace MultiAppSuite.Core.ATM;

public sealed class AtmService
{
    private readonly AccountRepository _accounts;
    private readonly TransactionRepository _transactions;
    private readonly OperationLogger _logger;

    public AtmService(AccountRepository accounts, TransactionRepository transactions, OperationLogger logger)
    {
        _accounts = accounts;
        _transactions = transactions;
        _logger = logger;

        _accounts.EnsureSeedData();
    }

    public AuthenticationResult Authenticate(string cardNumber, string pin)
    {
        cardNumber = NormalizeCardNumber(cardNumber);
        pin = pin.Trim();

        if (string.IsNullOrWhiteSpace(cardNumber) || string.IsNullOrWhiteSpace(pin))
        {
            return AuthenticationResult.Fail("Введите номер карты и PIN.");
        }

        var account = _accounts.GetByCardNumber(cardNumber);
        if (account is null)
        {
            _logger.Log($"Неуспешная авторизация: неизвестная карта {cardNumber}");
            return AuthenticationResult.Fail("Карта не найдена.");
        }

        if (account.IsBlocked)
        {
            _logger.Log($"Попытка входа в заблокированную карту {cardNumber}");
            return AuthenticationResult.Fail("Карта заблокирована.");
        }

        if (!PinProtector.Verify(pin, account.EncryptedPin))
        {
            account.FailedAttempts++;
            if (account.FailedAttempts >= 3)
            {
                account.IsBlocked = true;
            }

            _accounts.Update(account);
            _logger.Log($"Ошибка PIN для карты {cardNumber}. Попыток: {account.FailedAttempts}");

            return account.IsBlocked
                ? AuthenticationResult.Fail("PIN введён неверно 3 раза. Карта заблокирована.")
                : AuthenticationResult.Fail($"Неверный PIN. Осталось попыток: {3 - account.FailedAttempts}");
        }

        account.FailedAttempts = 0;
        _accounts.Update(account);
        _logger.Log($"Успешная авторизация: {cardNumber}");

        return AuthenticationResult.Ok(account, "Авторизация успешна.");
    }

    public Account? GetAccount(string cardNumber)
        => _accounts.GetByCardNumber(NormalizeCardNumber(cardNumber));

    public decimal GetBalance(string cardNumber)
    {
        var account = GetRequiredAccount(cardNumber);
        return account.Balance;
    }

    public ServiceResult Withdraw(string cardNumber, decimal amount)
    {
        if (amount <= 0)
        {
            return ServiceResult.Fail("Сумма должна быть больше нуля.");
        }

        if (amount % 50 != 0)
        {
            return ServiceResult.Fail("Сумма должна быть кратна 50.");
        }

        var account = GetRequiredAccount(cardNumber);

        if (account.Balance < amount)
        {
            return ServiceResult.Fail("Недостаточно средств.");
        }

        account.Balance -= amount;
        _accounts.Update(account);

        _transactions.Append(new TransactionRecord
        {
            CardNumber = account.CardNumber,
            Type = "Withdraw",
            Amount = amount,
            Description = "Снятие наличных"
        });

        _logger.Log($"Снятие {amount:0.00} с карты {account.CardNumber}. Остаток {account.Balance:0.00}");
        return ServiceResult.Ok("Операция выполнена.", account.Balance);
    }

    public ServiceResult Transfer(string sourceCardNumber, string targetCardNumber, decimal amount)
    {
        sourceCardNumber = NormalizeCardNumber(sourceCardNumber);
        targetCardNumber = NormalizeCardNumber(targetCardNumber);

        if (amount <= 0)
        {
            return ServiceResult.Fail("Сумма перевода должна быть больше нуля.");
        }

        if (sourceCardNumber == targetCardNumber)
        {
            return ServiceResult.Fail("Нельзя переводить на ту же карту.");
        }

        var source = GetRequiredAccount(sourceCardNumber);
        var target = _accounts.GetByCardNumber(targetCardNumber);

        if (target is null)
        {
            return ServiceResult.Fail("Карта получателя не найдена.");
        }

        if (source.Balance < amount)
        {
            return ServiceResult.Fail("Недостаточно средств для перевода.");
        }

        source.Balance -= amount;
        target.Balance += amount;

        _accounts.Update(source);
        _accounts.Update(target);

        _transactions.Append(new TransactionRecord
        {
            CardNumber = source.CardNumber,
            Type = "TransferOut",
            Amount = amount,
            TargetCardNumber = target.CardNumber,
            Description = "Перевод исходящий"
        });

        _transactions.Append(new TransactionRecord
        {
            CardNumber = target.CardNumber,
            Type = "TransferIn",
            Amount = amount,
            TargetCardNumber = source.CardNumber,
            Description = "Перевод входящий"
        });

        _logger.Log($"Перевод {amount:0.00} с {source.CardNumber} на {target.CardNumber}");
        return ServiceResult.Ok("Перевод выполнен.", source.Balance);
    }

    public IReadOnlyList<TransactionRecord> GetRecentTransactions(string cardNumber, int maxCount = 20)
        => _transactions.GetByCardNumber(NormalizeCardNumber(cardNumber), maxCount);

    private Account GetRequiredAccount(string cardNumber)
        => _accounts.GetByCardNumber(NormalizeCardNumber(cardNumber))
            ?? throw new InvalidOperationException("Счёт не найден.");

    private static string NormalizeCardNumber(string cardNumber)
        => new(cardNumber.Where(char.IsDigit).ToArray());
}
