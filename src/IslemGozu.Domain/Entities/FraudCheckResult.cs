namespace IslemGozu.Domain.Entities;

public class FraudCheckResult
{
    public bool IsSuspicious { get; set; }
    public string RuleId { get; set; } = string.Empty;
    public string RejectReasonCode { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;

    public static FraudCheckResult Empty => new();

    public static FraudCheckResult Suspicious(string ruleId, string reasonCode, string reason)
    {
        return new FraudCheckResult
        {
            IsSuspicious = true,
            RuleId = ruleId,
            RejectReasonCode = reasonCode,
            Reason = reason
        };
    }
}