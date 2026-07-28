using IslemGozu.Application.Rules;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Tests;

public class HighAmountRuleTests
{
    private readonly HighAmountRule _rule = new();

    // Yardimci: belirli tutarda bir islem uretir
    private static Transaction Tx(int id, decimal amount, DateTime date) => new()
    {
        Id = id,
        CardNumber = "4111111111111111",
        Amount = amount,
        Country = "TR",
        MerchantName = "Test",
        TransactionDate = date
    };

    [Fact]
    public void Gecmis_3_islemden_azsa_tetiklenmez()
    {
        var now = new DateTime(2026, 1, 10, 12, 0, 0);
        var current = Tx(3, 10000m, now);
        var history = new List<Transaction>
        {
            Tx(1, 100m, now.AddDays(-2)),
            Tx(2, 100m, now.AddDays(-1)),
            current
        };
        // Onceki islem sayisi 2 (current haric), MinimumHistoryCount=3 saglanmiyor

        var result = _rule.Evaluate(current, history);

        Assert.False(result.IsTriggered);
    }

    [Fact]
    public void Ortalamanin_3_katindan_azsa_tetiklenmez()
    {
        var now = new DateTime(2026, 1, 10, 12, 0, 0);
        var current = Tx(4, 250m, now); // ortalama 100, 2.5 kat
        var history = new List<Transaction>
        {
            Tx(1, 100m, now.AddDays(-3)),
            Tx(2, 100m, now.AddDays(-2)),
            Tx(3, 100m, now.AddDays(-1)),
            current
        };

        var result = _rule.Evaluate(current, history);

        Assert.False(result.IsTriggered);
    }

    [Fact]
    public void Ortalamanin_4_kati_orta_risk_dondurur()
    {
        var now = new DateTime(2026, 1, 10, 12, 0, 0);
        var current = Tx(4, 400m, now); // ortalama 100, 4 kat
        var history = new List<Transaction>
        {
            Tx(1, 100m, now.AddDays(-3)),
            Tx(2, 100m, now.AddDays(-2)),
            Tx(3, 100m, now.AddDays(-1)),
            current
        };

        var result = _rule.Evaluate(current, history);

        Assert.True(result.IsTriggered);
        Assert.Equal(0.5, result.RiskScore);
    }

    [Fact]
    public void Ortalamanin_85_kati_yuksek_risk_dondurur()
    {
        var now = new DateTime(2026, 1, 10, 12, 0, 0);
        var current = Tx(4, 8500m, now); // ortalama 100, 85 kat
        var history = new List<Transaction>
        {
            Tx(1, 100m, now.AddDays(-3)),
            Tx(2, 100m, now.AddDays(-2)),
            Tx(3, 100m, now.AddDays(-1)),
            current
        };

        var result = _rule.Evaluate(current, history);

        Assert.True(result.IsTriggered);
        Assert.Equal(0.9, result.RiskScore);
    }
}