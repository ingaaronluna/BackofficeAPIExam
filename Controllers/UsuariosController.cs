using BackofficeApi.Dtos;
using BackofficeApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackofficeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;

    public UsuariosController(IUsuarioService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<IEnumerable<UsuarioDto>>> Listar()
    {
        return Ok(await _service.ListarAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioDto>> ObtenerPorId(int id)
    {
        bool esAdmin = User.IsInRole("Administrador");

        if (!esAdmin)
        {
            if (!int.TryParse(User.FindFirst("sub")?.Value, out int usuarioId)
                || usuarioId != id)
            {
                return Forbid();
            }
        }

        var usuario = await _service.ObtenerPorIdAsync(id);

        if (usuario is null)
        {
            return NotFound();
        }

        if (!esAdmin)
        {
            usuario.Telefono = null;
        }

        return Ok(usuario);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<UsuarioDto>> Crear(UsuarioCrearDto dto)
    {
        var creado = await _service.CrearAsync(dto);

        if (creado is null)
        {
            return Conflict(new { mensaje = "Ya existe un usuario con ese correo" });
        }

        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }
}
