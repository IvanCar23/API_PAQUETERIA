using Microsoft.AspNetCore.Mvc;
using API_PAQUETERIA.Features.Notificaciones;

namespace API_PAQUETERIA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificacionController(NotificacionService service) : ControllerBase
{
    private readonly NotificacionService _service = service;

    [HttpGet("ObtenerTodos")]
    public async Task<IActionResult> ObtenerTodos()
    {
        return Ok(await _service.ObtenerTodos());
    }

    [HttpGet("ObtenerPorPaquete/{idPaquete}")]
    public async Task<IActionResult> ObtenerPorPaquete(int idPaquete)
    {
        return Ok(await _service.ObtenerPorPaquete(idPaquete));
    }

    [HttpPost("Crear")]
    public async Task<IActionResult> Crear([FromBody] CrearNotificacionDTO dto)
    {
        return Ok(await _service.Crear(dto));
    }
}
