namespace ProyectoP2.Web.Models
{
    public class MensajeChat
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string Emisor { get; set; } = string.Empty;
        public string TipoEmisor { get; set; } = string.Empty; // CLIENTE, EMPLEADO
        public string Mensaje { get; set; } = string.Empty;
        public DateTime FechaEnvio { get; set; }
        public bool Leido { get; set; }
        public string EstadoEnCola { get; set; } = "PENDIENTE";
        public DateTime? FechaProcesado { get; set; }
        
        // Navegación
        public Cliente? Cliente { get; set; }
    }
}
