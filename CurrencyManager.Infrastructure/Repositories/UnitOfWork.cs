using CurrencyManager.Domain.Interfaces;
using CurrencyManager.Infrastructure.Context;

namespace CurrencyManager.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context) => _context = context;

    public async Task<bool> CommitAsync() => await _context.SaveChangesAsync() > 0;

    public void Dispose() => _context.Dispose();
}