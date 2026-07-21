using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IslemGozu.Domain.Entities;

public class Transaction
{
    public int Id { get; set; }

    [MaxLength(19)]
    public string CardNumber { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [MaxLength(3)]
    public string Currency { get; set; } = string.Empty;

    [MaxLength(2)]
    public string Country { get; set; } = string.Empty;

    [MaxLength(100)]
    public string MerchantName { get; set; } = string.Empty;

    public DateTime TransactionDate { get; set; }
}