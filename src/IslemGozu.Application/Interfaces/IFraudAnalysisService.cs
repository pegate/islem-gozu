using IslemGozu.Application.Models;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Interfaces;

public interface IFraudAnalysisService
{
    Task<List<SuspiciousTransactionDto>> AnalyzeAllAsync(bool skipAi = false);

    // Tek bir islemi kaydet ve aninda degerlendir
    Task<SuspiciousTransactionDto> AnalyzeTransactionAsync(Transaction transaction);
}   