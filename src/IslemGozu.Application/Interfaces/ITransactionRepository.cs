using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Interfaces;

public interface ITransactionRepository
{
    Task<List<Transaction>> GetSinceAsync(DateTime fromDate);
}