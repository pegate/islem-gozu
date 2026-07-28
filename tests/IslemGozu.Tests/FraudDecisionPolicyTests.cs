using IslemGozu.Application.Services;
using IslemGozu.Domain.Entities;

namespace IslemGozu.Tests;

public class FraudDecisionPolicyTests
{
    [Fact]
    public void Skorlar_max_ile_birlesir_ortalama_degil()
    {
        var results = new List<FraudCheckResult>
        {
            FraudCheckResult.Suspicious("R1", "C1", "x", 0.9),
            FraudCheckResult.Suspicious("R2", "C2", "y", 0.4)
        };

        var combined = FraudDecisionPolicy.CombineScores(results);

        // Ortalama olsaydi 0.65 cikardi; max aldigimiz icin 0.9
        Assert.Equal(0.9, combined);
    }

    [Fact]
    public void Dusuk_skor_Approve()
    {
        Assert.Equal(FraudDecision.Approve, FraudDecisionPolicy.Decide(0.3));
    }

    [Fact]
    public void Orta_skor_Review()
    {
        Assert.Equal(FraudDecision.Review, FraudDecisionPolicy.Decide(0.5));
    }

    [Fact]
    public void Yuksek_skor_Reject()
    {
        Assert.Equal(FraudDecision.Reject, FraudDecisionPolicy.Decide(0.8));
    }

    [Fact]
    public void Esik_degeri_dahil_0_7_Reject()
    {
        Assert.Equal(FraudDecision.Reject, FraudDecisionPolicy.Decide(0.7));
    }
}