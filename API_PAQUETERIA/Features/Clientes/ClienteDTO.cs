namespace API_PAQUETERIA.Features.Clientes;

public class CrearClienteDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Telefono { get; set; }
    public string Email { get; set; }
    public string Direccion { get; set; }
}

public class ActualizarClienteDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Telefono { get; set; }
    public string Email { get; set; }
    public string Direccion { get; set; }
    public bool IsActivo { get; set; } = true;
}
