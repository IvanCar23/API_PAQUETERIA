 namespace API_PAQUETERIA.Features.Repartidores
{
    public class Repartidor
    {
        public int IdRepartidor { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public bool IsActivo { get; set; }
        public DateTime FecRegistro { get; set; }
    }
}
