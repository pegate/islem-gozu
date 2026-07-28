using IslemGozu.Application.Rules;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Tests;

public class RapidTransactionRuleTests
{
    private readonly RapidTransactionRule _rule = new();

    private static Transaction Tx(int id, DateTime date, string merchant) => new()
    {
        Id = id,
        CardNumber = "4111111111111111",
        Amount = 100m,
        Country = "TR",
        MerchantName = merchant,
        TransactionDate = date
    };

    [Fact]
    public void Dort_veya_az_islem_tetiklenmez()
    {
        var now = new DateTime(2026, 1, 10, 18, 4, 0);
        var current = Tx(4, now, "D");
        var history = new List<Transaction>
        {
            Tx(1, now.AddMinutes(-3), "A"),
            Tx(2, now.AddMinutes(-2), "B"),
            Tx(3, now.AddMinutes(-1), "C"),
            current
        };

        var result = _rule.Evaluate(current, history);

        Assert.False(result.IsTriggered);
    }

    [Fact]
    public void Bes_islem_orta_risk()
    {
        var now = new DateTime(2026, 1, 10, 18, 4, 0);
        var current = Tx(5, now, "E");
        var history = new List<Transaction>
        {
            Tx(1, now.AddMinutes(-4), "A"),
            Tx(2, now.AddMinutes(-3), "B"),
            Tx(3, now.AddMinutes(-2), "C"),
            Tx(4, now.AddMinutes(-1), "D"),
            current
        };

        var result = _rule.Evaluate(current, history);

        Assert.True(result.IsTriggered);
        Assert.Equal(0.5, result.RiskScore);
    }
}