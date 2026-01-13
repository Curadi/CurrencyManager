using CurrencyManager.Domain.ValueObjects;

namespace CurrencyManager.Domain.Entities;

public class Transaction
{
    public Guid Id { get; private set; }
    public Guid AccountId { get; private set; }
    public Money Amount { get; private set; }
    public string Type { get; private set; } // "Credit" ou "Debit"
    public decimal ExchangeRate { get; private set; } // Taxa no momento da transação
    public DateTime Timestamp { get; private set; }

    public Transaction(Guid accountId, Money amount, string type, decimal exchangeRate)
    {
        Id = Guid.NewGuid();
        AccountId = accountId;
        Amount = amount;
        Type = type;
        ExchangeRate = exchangeRate;
        Timestamp = DateTime.UtcNow;
    }
}