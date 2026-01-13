namespace CurrencyManager.Domain.ValueObjects;

public record Money
{
    public decimal Amount { get; init; }
    public string Currency { get; init; } // "MYR", "JPY", "EUR"

    public Money(decimal amount, string currency)
    {
        if (amount < 0) throw new ArgumentException("O valor não pode ser negativo.");

        Amount = amount;
        Currency = currency.ToUpper();
    }

    // Exemplo de lógica de precisão para o Japão (Iene não tem centavos)
    public decimal RoundedAmount => Currency == "JPY"
        ? Math.Round(Amount, 0)
        : Math.Round(Amount, 2);
}