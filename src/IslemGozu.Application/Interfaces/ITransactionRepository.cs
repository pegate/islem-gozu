using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Interfaces;

public interface ITransactionRepository
{
    Task<List<Transaction>> GetSinceAsync(DateTime fromDate);

    // AI'in function calling ile cekecegi: belirli bir kartin son islemleri
    Task<List<Transaction>> GetByCardAsync(string cardNumber, int limit = 20);

    // Yeni islem kaydet
    Task AddAsync(Transaction transaction);
}