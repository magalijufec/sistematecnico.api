using SistemaTecnico.DTO;
using SistemaTecnico.Models;

namespace SistemaTecnico.Services
{
    public interface IIncidenciaService
    {
        Task<List<IncidenciaPendienteDto>> ObtenerPendientesAsync();
        Task<List<IncidenciaFinalizadaDto>> ObtenerFinalizadasAsync();
        Task<IncidenciaFinalizadaDto?> ObtenerPorIdAsync(int id);
        Task CrearAsync(CrearIncidenciaDto incidencia);
        Task EditarAsync(int id, EditarIncidenciaDto dto, int usuarioId);
        Task FinalizarAsync(int incidenciaId, string trabajoRealizado);
        Task<CatalogosIncidenciaDto> ObtenerCatalogosAsync();
    }
}
