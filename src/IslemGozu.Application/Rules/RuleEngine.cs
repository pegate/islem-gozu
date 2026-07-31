using IslemGozu.Application.Interfaces;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Rules;

public class RuleEngine : IRuleEngine
{
    private readonly IEnumerable<IFraudRule> _rules; 

    public RuleEngine(IEnumerable<IFraudRule> rules) // ***
    {
        _rules = rules;
    }

    public IEnumerable<FraudCheckResult> Evaluate(
        Transaction transaction,
        IEnumerable<Transaction> cardHistory)
    {
        var results = new List<FraudCheckResult>();

        foreach (var rule in _rules)
        {
            var result = rule.Evaluate(transaction, cardHistory);

            if (result.IsTriggered)
            {
                results.Add(result);
            }
        }

        return results;
    }
}