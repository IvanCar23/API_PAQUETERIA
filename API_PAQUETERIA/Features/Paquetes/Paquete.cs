namespace API_PAQUETERIA.Features.Paquetes
{
    public class Paquete
    {
        public int IdPaquete { get; set; }
        public string CodigoRastreo { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public int IdRemitente { get; set; }
        public int IdDestinatario { get; set; }
        public int? IdRepartidor { get; set; }        // nullable, se asigna después
        public bool IsActivo { get; set; }
        public DateTime FecRegistro { get; set; }





    }

}
