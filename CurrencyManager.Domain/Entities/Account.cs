using CurrencyManager.Domain.ValueObjects;

namespace CurrencyManager.Domain.Entities;

public class Account
{
    public Guid Id { get; private set; }
    public string OwnerName { get; private set; }
    public Money Balance { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Account(string ownerName, Money initialBalance)
    {
        Id = Guid.NewGuid();
        OwnerName = ownerName;
        Balance = initialBalance;
        CreatedAt = DateTime.UtcNow;
    }

    public void Credit(Money amount)
    {
        if (amount.Currency != Balance.Currency)
            throw new InvalidOperationException("Conversão necessária antes do crédito.");

        Balance = Balance with { Amount = Balance.Amount + amount.Amount };
    }

    public void Debit(Money amount)
    {
        if (Balance.Amount < amount.Amount)
            throw new InvalidOperationException("Saldo insuficiente.");

        Balance = Balance with { Amount = Balance.Amount - amount.Amount };
    }
}