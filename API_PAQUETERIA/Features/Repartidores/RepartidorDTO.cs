namespace API_PAQUETERIA.Features.Repartidores
{
    public class CrearRepartidorDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
    }

    public class ActualizarRepartidorDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public bool IsActivo { get; set; } = true;
    }
}
