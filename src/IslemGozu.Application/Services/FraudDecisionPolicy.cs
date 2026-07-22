using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Services;

public static class FraudDecisionPolicy
{
    private const double ReviewThreshold = 0.4;
    private const double RejectThreshold = 0.7;

    // Birden fazla kuralın skorunu tek skora indir: en yükseğini al
    public static double CombineScores(IEnumerable<FraudCheckResult> results)
    {
        return results.Any() ? results.Max(r => r.RiskScore) : 0.0;
    }

    // Birleşik skoru üç seviyeli karara çevir
    public static FraudDecision Decide(double combinedScore)
    {
        if (combinedScore >= RejectThreshold) return FraudDecision.Reject;
        if (combinedScore >= ReviewThreshold) return FraudDecision.Review;
        return FraudDecision.Approve;
    }
}