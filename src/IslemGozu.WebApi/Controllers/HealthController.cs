using Microsoft.AspNetCore.Mvc;
namespace IslemGozu.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]  // Bu metot bir GET isteğine cevap verir (tarayıcıya adres yazınca giden istek türü)
    public IActionResult Get()  // Endpoint'in kendisi; IActionResult = "bir HTTP cevabı döneceğim" demek
    {
        return Ok(new { status = "OK", time = DateTime.Now });  // "200 OK" cevabı
    }
}   