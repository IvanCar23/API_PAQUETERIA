namespace API_PAQUETERIA.Features.Notificaciones;

public class CrearNotificacionDTO
{
    public int IdPaquete { get; set; }
    public string Mensaje { get; set; } = string.Empty;
}