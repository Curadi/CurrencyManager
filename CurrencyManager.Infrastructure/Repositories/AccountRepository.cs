using CurrencyManager.Domain.Entities;
using CurrencyManager.Domain.Interfaces;
using CurrencyManager.Infrastructure.Context;

namespace CurrencyManager.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly ApplicationDbContext _context;

    public AccountRepository(ApplicationDbContext context) => _context = context;

    public async Task<Account?> GetByIdAsync(Guid id) =>
        await _context.Accounts.FirstOrDefaultAsync(a => a.Id == id);

    public async Task AddAsync(Account account) =>
        await _context.Accounts.AddAsync(account);

    public async Task UpdateAsync(Account account) =>
        _context.Accounts.Update(account);
}