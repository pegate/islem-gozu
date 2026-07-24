namespace IslemGozu.Application.Models;

public enum FraudAiRecommendation
{
    Approve,      // AI: temiz
    Reject,       // AI: fraud
    Uncertain     // AI de emin degil
}

public sealed record FraudAiVerdict(
    double RiskScore,
    FraudAiRecommendation Recommendation,
    string Reasoning,
    bool Succeeded = true
);