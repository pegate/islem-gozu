namespace IslemGozu.Application.Models;

public class TransactionRequest
{
    public string CardNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TRY";
    public string Country { get; set; } = "TR";
    public string MerchantName { get; set; } = string.Empty;
    public DateTime? TransactionDate { get; set; }
}