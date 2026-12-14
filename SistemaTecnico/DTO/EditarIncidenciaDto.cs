using System.ComponentModel.DataAnnotations;

namespace SistemaTecnico.DTO
{
    public class EditarIncidenciaDto
    {
        [Required]
        public int? ClienteId { get; set; }

        [Required]
        public int? DestinoId { get; set; }

        [Required]
        public int? TareaId { get; set; }

        [Required]
        public int? AsistenciaId { get; set; }

        [MaxLength(500)]
        public string? Otro { get; set; }

        [MaxLength(4000)]
        public string? TrabajoRealizado { get; set; }

        [MaxLength(4000)]
        public string? Comentario { get; set; }

        public bool Guardia { get; set; }
    }
}
