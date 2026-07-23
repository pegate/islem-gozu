using IslemGozu.Domain.Entities;

namespace IslemGozu.Application.Models;

public class SuspiciousTransactionDto
{
    public int TransactionId { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Country { get; set; } = string.Empty;
    public string MerchantName { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }

    public double RiskScore { get; set; }
    public FraudDecision Decision { get; set; }

    public List<FraudCheckResult> TriggeredRules { get; set; } = new();

    // AI'ın ikinci görüşü — null ise AI'a sorulmadı (sadece Review olanlara sorulur)
    public FraudAiVerdict? AiVerdict { get; set; }
}