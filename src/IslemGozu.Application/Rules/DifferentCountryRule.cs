using IslemGozu.Application.Interfaces;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Rules;

public class DifferentCountryRule : IFraudRule
{
    public string RuleId => "RULE-001";

    private const int MaxLookbackHours = 24;
    private const double UnknownCountryScore = 0.5;

    public FraudCheckResult Evaluate(Transaction transaction, IEnumerable<Transaction> cardHistory)
    {
        var windowStart = transaction.TransactionDate.AddHours(-MaxLookbackHours);

        // Farkli ulkedeki EN YAKIN onceki islemi bul
        var previousAbroad = cardHistory
            .Where(t => t.Id != transaction.Id &&
                        t.TransactionDate >= windowStart &&
                        t.TransactionDate <= transaction.TransactionDate &&
                        t.Country != transaction.Country)
            .OrderByDescending(t => t.TransactionDate)
            .FirstOrDefault();

        if (previousAbroad is null)
        {
            return FraudCheckResult.Empty;
        }

        var elapsedHours = (transaction.TransactionDate - previousAbroad.TransactionDate).TotalHours;
        var requiredHours = CountryTravelTime.GetMinimumTravelHours(
            previousAbroad.Country, transaction.Country);

        // Ulkelerden biri tabloda yoksa hesap yapamayiz - temkinli davranip insana birak
        if (requiredHours is null)
        {
            return FraudCheckResult.Suspicious(
                RuleId,
                "UNKNOWN_COUNTRY_DISTANCE",
                $"Kart {elapsedHours:F1} saat once {previousAbroad.Country} ulkesindeydi, " +
                $"simdi {transaction.Country}. Bu ulkeler icin seyahat suresi hesaplanamadi.",
                UnknownCountryScore);
        }

        // Gecen sure / gereken sure. 1'in altinda ise fiziksel olarak yetismesi zor.
        var ratio = elapsedHours / requiredHours.Value;

        var score = ratio switch
        {
            < 0.5 => 1.0,    // imkansiz: gerekenin yarisindan az surede
            < 1.0 => 0.75,   // cok zor: gereken sureden kisa
            <= 1.2 => 0.5,   // sinirda: ancak yetisir
            <= 1.6 => 0.3,   // yetisir ama sikisik
            _ => 0.0         // rahat yetisir, normal seyahat
        };

        if (score == 0.0)
        {
            return FraudCheckResult.Empty;
        }

        return FraudCheckResult.Suspicious(
            RuleId,
            "DIFFERENT_COUNTRY_SHORT_TIME",
            $"Kart {elapsedHours:F1} saat once {previousAbroad.Country} ulkesindeydi, " +
            $"simdi {transaction.Country}. Bu mesafe icin en az {requiredHours.Value:F1} saat gerekiyor.",
            score);
    }
}