using IslemGozu.Application.Rules;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Tests;

public class DifferentCountryRuleTests
{
    private readonly DifferentCountryRule _rule = new();

    private static Transaction Tx(int id, string country, DateTime date) => new()
    {
        Id = id,
        CardNumber = "4111111111111111",
        Amount = 500m,
        Country = country,
        MerchantName = "Test",
        TransactionDate = date
    };

    [Fact]
    public void Ayni_ulkede_islem_tetiklenmez()
    {
        var now = new DateTime(2026, 1, 10, 14, 0, 0);
        var current = Tx(2, "TR", now);
        var history = new List<Transaction>
        {
            Tx(1, "TR", now.AddHours(-1)),
            current
        };

        var result = _rule.Evaluate(current, history);

        Assert.False(result.IsTriggered);
    }

    [Fact]
    public void Uc_dakikada_TR_den_DE_ye_imkansiz_en_yuksek_risk()
    {
        var now = new DateTime(2026, 1, 10, 14, 3, 0);
        var current = Tx(2, "DE", now);
        var history = new List<Transaction>
        {
            Tx(1, "TR", now.AddMinutes(-3)),
            current
        };

        var result = _rule.Evaluate(current, history);

        Assert.True(result.IsTriggered);
        Assert.Equal(1.0, result.RiskScore);
    }

    [Fact]
    public void Sekiz_saatte_TR_den_DE_ye_mesru_seyahat_tetiklenmez()
    {
        var now = new DateTime(2026, 1, 10, 16, 0, 0);
        var current = Tx(2, "DE", now);
        var history = new List<Transaction>
        {
            Tx(1, "TR", now.AddHours(-8)),
            current
        };

        var result = _rule.Evaluate(current, history);

        Assert.False(result.IsTriggered);
    }

    [Fact]
    public void Zincirde_en_riskli_sicrama_secilir_TR_DE_FR()
    {
        // TR 10:00 -> DE 11:00 -> FR 13:00
        // FR icin: DE'ye gore rahat yetisir AMA TR'ye gore imkansiz.
        // Kural en riskli sicramayi (TR->FR) secmeli.
        var current = Tx(3, "FR", new DateTime(2026, 1, 10, 13, 0, 0));
        var history = new List<Transaction>
        {
            Tx(1, "TR", new DateTime(2026, 1, 10, 10, 0, 0)),
            Tx(2, "DE", new DateTime(2026, 1, 10, 11, 0, 0)),
            current
        };

        var result = _rule.Evaluate(current, history);

        Assert.True(result.IsTriggered);
        // TR->FR ~4 saat gerekiyor, 3 saat gecmis -> oran ~0.75 -> 0.75 skor
        Assert.Equal(0.75, result.RiskScore);
        // Gerekcede TR gecmeli (DE degil), cunku en riskli sicrama o
        Assert.Contains("TR", result.Reason);
    }
}