using Microsoft.AspNetCore.Mvc;
using API_PAQUETERIA.Features.Paquetes;

namespace API_PAQUETERIA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaqueteController(PaqueteService service) : ControllerBase
{
    private readonly PaqueteService _service = service;

    [HttpGet("ObtenerTodos")]
    public async Task<IActionResult> ObtenerTodos()
    {
        return Ok(await _service.ObtenerTodos());
    }

    [HttpGet("ObtenerPorId/{idPaquete}")]
    public async Task<IActionResult> ObtenerPorId(int idPaquete)
    {
        return Ok(await _service.ObtenerPorId(idPaquete));
    }

    [HttpPost("Crear")]
    public async Task<IActionResult> Crear([FromBody] CrearPaqueteDTO dto)
    {
        return Ok(await _service.Crear(dto));
    }

    [HttpPut("Actualizar/{idPaquete}")]
    public async Task<IActionResult> Actualizar(int idPaquete, [FromBody] ActualizarPaqueteDTO dto)
    {
        return Ok(await _service.Actualizar(idPaquete, dto));
    }

    [HttpDelete("Eliminar/{idPaquete}")]
    public async Task<IActionResult> Eliminar(int idPaquete)
    {
        return Ok(await _service.Eliminar(idPaquete));
    }
}