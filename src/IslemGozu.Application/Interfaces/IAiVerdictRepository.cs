using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Interfaces;

public interface IAiVerdictRepository
{
    Task<TransactionAiVerdict?> GetByTransactionIdAsync(int transactionId);

    Task SaveAsync(TransactionAiVerdict verdict);
}