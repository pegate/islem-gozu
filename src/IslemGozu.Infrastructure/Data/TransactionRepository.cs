using IslemGozu.Application.Interfaces;
using IslemGozu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IslemGozu.Infrastructure.Data;

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _context;

    public TransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Transaction>> GetSinceAsync(DateTime fromDate)
    {
        return await _context.Transactions
            .Where(t => t.TransactionDate >= fromDate)
            .OrderBy(t => t.TransactionDate)
            .ToListAsync();
    }
}