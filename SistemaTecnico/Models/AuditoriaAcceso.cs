namespace SistemaTecnico.Models
{
    public class AuditoriaAcceso
    {
        public int Id { get; set; }

        public int? UsuarioId { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;

        public string DireccionIP { get; set; } = string.Empty;

        public DateTime FechaHora { get; set; } = DateTime.UtcNow;

        public string? Navegador { get; set; }

        public string TipoEvento { get; set; } = string.Empty;
    }
}