using IslemGozu.Application.Interfaces;
using IslemGozu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IslemGozu.Infrastructure.Data;

public class AiVerdictRepository : IAiVerdictRepository
{
    private readonly AppDbContext _context;

    public AiVerdictRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TransactionAiVerdict?> GetByTransactionIdAsync(int transactionId)
    {
        return await _context.AiVerdicts
            .FirstOrDefaultAsync(v => v.TransactionId == transactionId);
    }

    public async Task SaveAsync(TransactionAiVerdict verdict)
    {
        _context.AiVerdicts.Add(verdict);
        await _context.SaveChangesAsync();
    }
}