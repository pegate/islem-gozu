using IslemGozu.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IslemGozu.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FraudController : ControllerBase
{
    private readonly IFraudAnalysisService _analysisService;

    public FraudController(IFraudAnalysisService analysisService)
    {
        _analysisService = analysisService;
    }

    [HttpGet("analyze")]
    public async Task<IActionResult> Analyze()
    {
        var results = await _analysisService.AnalyzeAllAsync();

        return Ok(new
        {
            suspiciousCount = results.Count,
            transactions = results
        });
    }
}