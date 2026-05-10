namespace API_PAQUETERIA.Features.Notificaciones;

public class Notificacion
{
    public int IdNotificacion { get; set; }
    public int IdPaquete { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public string Estatus { get; set; } = string.Empty;
    public DateTime FecEnvio { get; set; }
}