using IslemGozu.Application.Interfaces;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Rules;

public class RapidTransactionRule : IFraudRule
{
    public string RuleId => "RULE-003";

    private const int TimeWindowMinutes = 5;
    private const int MaxTransactionCount = 4;

    public FraudCheckResult Evaluate(Transaction transaction, IEnumerable<Transaction> cardHistory)
    {
        var windowStart = transaction.TransactionDate.AddMinutes(-TimeWindowMinutes);

        var recent = cardHistory
            .Where(t => t.TransactionDate >= windowStart &&
                        t.TransactionDate <= transaction.TransactionDate)
            .ToList();

        if (recent.Count <= MaxTransactionCount)
        {
            return FraudCheckResult.Empty;
        }

        var distinctMerchants = recent.Select(t => t.MerchantName).Distinct().Count();

        var score = recent.Count switch
        {
            >= 8 => 0.9,
            >= 6 => 0.75,
            _ => 0.5   // 5 islem (MaxTransactionCount=4 ustu)
        };

        return FraudCheckResult.Suspicious(
            RuleId,
            "RAPID_TRANSACTION_BURST",
            $"Son {TimeWindowMinutes} dakikada {recent.Count} islem yapilmis " +
            $"({distinctMerchants} farkli uye is yeri).",
            score);
    }
}