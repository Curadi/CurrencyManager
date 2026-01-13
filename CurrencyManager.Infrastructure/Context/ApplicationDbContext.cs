using CurrencyManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CurrencyManager.Infrastructure.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Mapeamento da Conta
        modelBuilder.Entity<Account>(builder =>
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.OwnerName).IsRequired().HasMaxLength(100);

            // Mapeando o Value Object Money
            builder.OwnsOne(a => a.Balance, money =>
            {
                money.Property(m => m.Amount).HasColumnName("BalanceAmount").HasPrecision(18, 2);
                money.Property(m => m.Currency).HasColumnName("BalanceCurrency").HasMaxLength(3);
            });
        });

        // Mapeamento da Transação
        modelBuilder.Entity<Transaction>(builder =>
        {
            builder.HasKey(t => t.Id);
            builder.OwnsOne(t => t.Amount, money =>
            {
                money.Property(m => m.Amount).HasColumnName("Amount").HasPrecision(18, 4);
                money.Property(m => m.Currency).HasColumnName("Currency").HasMaxLength(3);
            });
            builder.Property(t => t.ExchangeRate).HasPrecision(18, 6);
        });
    }
}