namespace SistemaTecnico.DTO
{
    public class IncidenciaFinalizadaDto
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public string Usuario { get; set; } = string.Empty;
        public int UsuarioId { get; set; }

        public string UsuarioFinalizado { get; set; } = "-";

        public DateTime? FechaFinalizado { get; set; }

        public string Cliente { get; set; } = string.Empty;
        public int ClienteId { get; set; }
        public int AsistenciaId { get; set; }

        public string Asistencia { get; set; } = string.Empty;
        public string Destino { get; set; } = string.Empty;
        public int DestinoId { get; set; }
        public int IncidenciaId { get; set; }

        public string Incidencia { get; set; } = string.Empty;

        public string? Otro { get; set; }

        public string? TrabajoRealizado { get; set; }

        public bool Guardia { get; set; }
    }
}
