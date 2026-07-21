using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Interfaces;

public interface IRuleEngine
{
    IEnumerable<FraudCheckResult> Evaluate(
        Transaction transaction,
        IEnumerable<Transaction> cardHistory);
}