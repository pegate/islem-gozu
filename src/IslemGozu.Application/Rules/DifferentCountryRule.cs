using IslemGozu.Application.Geo;
using IslemGozu.Application.Interfaces;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Rules;

public class DifferentCountryRule : IFraudRule
{
    public string RuleId => "RULE-001";

    private const int MaxLookbackHours = 24;
    private const double UnknownCountryScore = 0.5;

    // Oran esikleri: gecen sure / gereken sure. Kucukse fiziksel olarak imkansiz.
    private const double ImpossibleRatio = 0.5;   // gerekenin yarisindan az
    private const double VeryHardRatio = 1.0;     // gereken sureden kisa
    private const double TightRatio = 1.2;        // ancak yetisir
    private const double SnugRatio = 1.6;         // yetisir ama sikisik

    // Her banda karsilik gelen risk skoru
    private const double ImpossibleScore = 1.0;
    private const double VeryHardScore = 0.75;
    private const double TightScore = 0.5;
    private const double SnugScore = 0.3;
    public FraudCheckResult Evaluate(Transaction transaction, IEnumerable<Transaction> cardHistory)
    {
        var windowStart = transaction.TransactionDate.AddHours(-MaxLookbackHours);

        // Penceredeki TUM farkli-ulke islemleri (sadece en sonuncu degil)
        var abroadTransactions = cardHistory
            .Where(t => t.Id != transaction.Id &&
                        t.TransactionDate >= windowStart &&
                        t.TransactionDate <= transaction.TransactionDate &&
                        t.Country != transaction.Country)
            .ToList();

        if (abroadTransactions.Count == 0)
        {
            return FraudCheckResult.Empty;
        }

        // Her yabanci islem icin ayri ayri risk hesapla, EN YUKSEGINI al.
        // Boylece "TR -> DE -> FR" zincirinde en imkansiz sicrama yakalanir.
        FraudCheckResult worst = FraudCheckResult.Empty;

        foreach (var previous in abroadTransactions)
        {
            var result = EvaluatePair(transaction, previous);

            if (result.RiskScore > worst.RiskScore)
            {
                worst = result;
            }
        }

        return worst;
    }

    // Bir islem cifti (simdiki + gecmisteki yabanci islem) icin risk hesaplar.
    private FraudCheckResult EvaluatePair(Transaction transaction, Transaction previous) // ***
    {
        var elapsedHours = (transaction.TransactionDate - previous.TransactionDate).TotalHours;
        var requiredHours = CountryTravelTime.GetMinimumTravelHours(
            previous.Country, transaction.Country);

        // Ulkelerden biri tabloda yoksa hesap yapamayiz - temkinli davranip insana birak
        if (requiredHours is null)
        {
            return FraudCheckResult.Suspicious(
                RuleId,
                "UNKNOWN_COUNTRY_DISTANCE",
                $"Kart {elapsedHours:F1} saat once {previous.Country} ulkesindeydi, " +
                $"simdi {transaction.Country}. Bu ulkeler icin seyahat suresi hesaplanamadi.",
                UnknownCountryScore);
        }

        var ratio = elapsedHours / requiredHours.Value; // Geçen süre / Gereken Süre

        var score = ratio switch
        {
            < ImpossibleRatio => ImpossibleScore,
            < VeryHardRatio => VeryHardScore,
            <= TightRatio => TightScore,
            <= SnugRatio => SnugScore,
            _ => 0.0
        };

        if (score == 0.0)
        {
            return FraudCheckResult.Empty;
        }

        return FraudCheckResult.Suspicious(
            RuleId,
            "DIFFERENT_COUNTRY_SHORT_TIME",
            $"Kart {elapsedHours:F1} saat once {previous.Country} ulkesindeydi, " +
            $"simdi {transaction.Country}. Bu mesafe icin en az {requiredHours.Value:F1} saat gerekiyor.",
            score);
    }
}