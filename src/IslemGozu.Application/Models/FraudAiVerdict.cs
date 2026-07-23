namespace IslemGozu.Application.Models;

public enum FraudAiRecommendation
{
    Approve,      // AI: temiz
    Reject,       // AI: fraud
    Uncertain     // AI de emin değil
}

public sealed record FraudAiVerdict(
    int RiskScore,
    FraudAiRecommendation Recommendation,
    string Reasoning
);