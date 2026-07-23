using IslemGozu.Application.Models;

namespace IslemGozu.Application.Interfaces;

public interface IFraudAiAnalyzer
{
    Task<FraudAiVerdict> AnalyzeAsync(
        SuspiciousTransactionDto transaction,
        CancellationToken cancellationToken = default);
}