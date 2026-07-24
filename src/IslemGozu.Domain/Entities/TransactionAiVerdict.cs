using System.ComponentModel.DataAnnotations;

namespace IslemGozu.Domain.Entities;

public class TransactionAiVerdict
{
    public int Id { get; set; }

    public int TransactionId { get; set; }

    public double RiskScore { get; set; }

    [MaxLength(20)]
    public string Recommendation { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Reasoning { get; set; } = string.Empty;

    public DateTime EvaluatedAt { get; set; }
}