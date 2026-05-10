using Microsoft.AspNetCore.Mvc;
using API_PAQUETERIA.Features.Clientes;

namespace API_PAQUETERIA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClienteController(ClienteService service) : ControllerBase
{
    private readonly ClienteService _service = service;

    [HttpGet("ObtenerTodos")]
    public async Task<IActionResult> ObtenerTodos()
    {
        return Ok(await _service.ObtenerTodos());
    }

    [HttpGet("ObtenerPorId/{idCliente}")]
    public async Task<IActionResult> ObtenerPorId(int idCliente)
    {
        return Ok(await _service.ObtenerPorId(idCliente));
    }

    [HttpPost("Crear")]
    public async Task<IActionResult> Crear([FromBody] CrearClienteDTO dto)
    {
        return Ok(await _service.Crear(dto));
    }

    [HttpPut("Actualizar/{idCliente}")]
    public async Task<IActionResult> Actualizar(int idCliente, [FromBody] ActualizarClienteDTO dto)
    {
        return Ok(await _service.Actualizar(idCliente, dto));
    }

    [HttpDelete("Eliminar/{idCliente}")]
    public async Task<IActionResult> Eliminar(int idCliente)
    {
        return Ok(await _service.Eliminar(idCliente));
    }
}
