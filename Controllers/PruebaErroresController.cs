using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackofficeApi.Controllers;

[ApiController]
[Route("api/prueba-error")]
[Authorize(Roles = "Administrador")]
public class PruebaErroresController : ControllerBase
{
    [HttpGet]
    public IActionResult Probar([FromServices] IWebHostEnvironment entorno)
    {
        if (!entorno.IsDevelopment()) return NotFound();
        throw new InvalidOperationException("Excepcion temporal de prueba C2");
    }
}
