namespace IslemGozu.Domain.Entities;

public class FraudCheckResult
{
    public double RiskScore { get; set; }
    public string RuleId { get; set; } = string.Empty;
    public string RejectReasonCode { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;

    // Bu kural bir risk buldu mu? (skor 0'dan büyükse bir şey yakalamış demektir)
    public bool IsTriggered => RiskScore > 0;

    public static FraudCheckResult Empty => new();

    public static FraudCheckResult Suspicious(
        string ruleId, string reasonCode, string reason, double riskScore)
    {
        return new FraudCheckResult
        {
            RiskScore = riskScore,
            RuleId = ruleId,
            RejectReasonCode = reasonCode,
            Reason = reason
        };
    }
}