using Microsoft.AspNetCore.Mvc;
using API_PAQUETERIA.Features.Repartidores;

namespace API_PAQUETERIA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RepartidorController(RepartidorService service) : ControllerBase
{
    private readonly RepartidorService _service = service;

    [HttpGet("ObtenerTodos")]
    public async Task<IActionResult> ObtenerTodos()
    {
        return Ok(await _service.ObtenerTodos());
    }

    [HttpGet("ObtenerPorId/{idRepartidor}")]
    public async Task<IActionResult> ObtenerPorId(int idRepartidor)
    {
        return Ok(await _service.ObtenerPorId(idRepartidor));
    }

    [HttpPost("Crear")]
    public async Task<IActionResult> Crear([FromBody] CrearRepartidorDTO dto)
    {
        return Ok(await _service.Crear(dto));
    }

    [HttpPut("Actualizar/{idRepartidor}")]
    public async Task<IActionResult> Actualizar(int idRepartidor, [FromBody] ActualizarRepartidorDTO dto)
    {
        return Ok(await _service.Actualizar(idRepartidor, dto));
    }

    [HttpDelete("Eliminar/{idRepartidor}")]
    public async Task<IActionResult> Eliminar(int idRepartidor)
    {
        return Ok(await _service.Eliminar(idRepartidor));
    }
}
