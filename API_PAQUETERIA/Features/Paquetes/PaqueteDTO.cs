namespace API_PAQUETERIA.Features.Paquetes
{
    public class CrearPaqueteDTO
    {
        public string CodigoRastreo { get; set; } = string.Empty;
        public int IdRemitente { get; set; }
        public int IdDestinatario { get; set; }
    }

    public class ActualizarPaqueteDTO
    {
        public string CodigoRastreo { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public int IdRemitente { get; set; }
        public int IdDestinatario { get; set; }
        public int? IdRepartidor { get; set; }
        public bool IsActivo { get; set; } = true;
    }
}
