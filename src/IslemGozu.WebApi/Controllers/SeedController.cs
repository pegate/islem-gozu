using IslemGozu.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IslemGozu.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeedController : ControllerBase
{
    private readonly ITransactionSeeder _seeder;

    public SeedController(ITransactionSeeder seeder)
    {
        _seeder = seeder;
    }

    [HttpPost]
    public async Task<IActionResult> Seed()
    {
        var count = await _seeder.SeedAsync();

        if (count == 0)
        {
            return Ok(new { message = "Veri zaten mevcut, ekleme yapılmadı." });
        }

        return Ok(new { message = "Mock veri eklendi.", insertedCount = count });
    }
}