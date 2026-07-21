using IslemGozu.Application.Interfaces;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Rules;

public class HighAmountRule : IFraudRule
{
    public string RuleId => "RULE-002";

    private const decimal ThresholdMultiplier = 5m;
    private const int MinimumHistoryCount = 3;

    public FraudCheckResult Evaluate(Transaction transaction, IEnumerable<Transaction> cardHistory)
    {
        var previous = cardHistory
            .Where(t => t.Id != transaction.Id && t.TransactionDate < transaction.TransactionDate)
            .ToList();

        if (previous.Count < MinimumHistoryCount)
        {
            return FraudCheckResult.Empty;
        }

        var average = previous.Average(t => t.Amount);

        if (average <= 0 || transaction.Amount < average * ThresholdMultiplier)
        {
            return FraudCheckResult.Empty;
        }

        return FraudCheckResult.Suspicious(
            RuleId,
            "AMOUNT_EXCEEDS_AVERAGE",
            $"Islem tutari {transaction.Amount:F2}, kartin ortalamasi {average:F2} " +
            $"(ortalamanin {transaction.Amount / average:F1} kati).");
    }
}