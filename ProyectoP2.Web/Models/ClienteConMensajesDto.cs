namespace ProyectoP2.Web.Models
{
    public class ClienteConMensajesDto
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string? Cedula { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string? Direccion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int MensajesNuevos { get; set; }
    }
}
