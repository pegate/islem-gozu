using IslemGozu.Application.Models;

namespace IslemGozu.Application.Interfaces;

public interface IFraudAnalysisService
{
    Task<List<SuspiciousTransactionDto>> AnalyzeAllAsync();
}