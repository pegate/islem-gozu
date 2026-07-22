using IslemGozu.Application.Interfaces;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Rules;

public class DifferentCountryRule : IFraudRule
{
    public string RuleId => "RULE-001";

    private const int TimeWindowMinutes = 60;

    public FraudCheckResult Evaluate(Transaction transaction, IEnumerable<Transaction> cardHistory)
    {
        var windowStart = transaction.TransactionDate.AddMinutes(-TimeWindowMinutes);

        var conflicting = cardHistory.FirstOrDefault(t =>
            t.Id != transaction.Id &&
            t.TransactionDate >= windowStart &&
            t.TransactionDate <= transaction.TransactionDate &&
            t.Country != transaction.Country);

        if (conflicting is null)
        {
            return FraudCheckResult.Empty;
        }

        var minutes = (transaction.TransactionDate - conflicting.TransactionDate).TotalMinutes;

        return FraudCheckResult.Suspicious(
            RuleId,
            "DIFFERENT_COUNTRY_SHORT_TIME",
            $"Kart {minutes:F0} dakika once {conflicting.Country} ulkesinde islem yapmis, " +
            $"simdi {transaction.Country} ulkesinde.",
            0.9);
    }
}