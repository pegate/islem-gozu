using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Interfaces;

public interface IFraudRule
{
    string RuleId { get; }

    FraudCheckResult Evaluate(Transaction transaction, IEnumerable<Transaction> cardHistory);
}