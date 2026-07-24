using IslemGozu.Application.Interfaces;
using IslemGozu.Application.Models;
using IslemGozu.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace IslemGozu.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly IFraudAnalysisService _analysisService;

    public TransactionsController(IFraudAnalysisService analysisService)
    {
        _analysisService = analysisService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TransactionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CardNumber))
        {
            return BadRequest(new { error = "Kart numarasi zorunludur." });
        }

        if (request.Amount <= 0)
        {
            return BadRequest(new { error = "Tutar sifirdan buyuk olmalidir." });
        }

        var transaction = new Transaction
        {
            CardNumber = request.CardNumber.Trim(),
            Amount = request.Amount,
            Currency = request.Currency,
            Country = request.Country,
            MerchantName = request.MerchantName,
            TransactionDate = request.TransactionDate ?? DateTime.Now
        };

        var result = await _analysisService.AnalyzeTransactionAsync(transaction);

        return Ok(result);
    }
}