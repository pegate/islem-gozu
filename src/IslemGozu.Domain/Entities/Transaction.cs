using System.ComponentModel.DataAnnotations.Schema;

namespace IslemGozu.Domain.Entities;

public class Transaction
{
    public int Id { get; set; }
    public string CardNumber { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string MerchantName { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
}