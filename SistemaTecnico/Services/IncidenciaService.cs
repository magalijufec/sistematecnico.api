using System.Security.Claims;
using SistemaTecnico.DTO;
using SistemaTecnico.Models;
using SistemaTecnico.Repositories;

namespace SistemaTecnico.Services
{ 
    public class IncidenciaService : IIncidenciaService
    {
        private readonly IIncidenciaRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IncidenciaService(IIncidenciaRepository repository, IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<IncidenciaPendienteDto>> ObtenerPendientesAsync()
        {
            var incidencias = await _repository.ObtenerPendientesAsync();

            return incidencias
                .Select(x => new IncidenciaPendienteDto
                {
                    Id = x.Id,
                    Fecha = x.Fecha,
                    Usuario = x.Usuario.NombreApellido,
                    Cliente = x.Cliente.NroCliente + " - " + x.Cliente.Nombre,
                    Asistencia = x.Asistencia.Nombre,
                    Incidencia = x.Tarea.Descripcion,
                    Otro = x.Otro,
                    Comentario = x.Comentario,
                    Guardia = x.Guardia
                })
                .ToList();
        }

        public async Task<List<IncidenciaFinalizadaDto>> ObtenerFinalizadasAsync()
        {
            var incidencias = await _repository.ObtenerFinalizadasAsync();

            return incidencias.Select(x => new IncidenciaFinalizadaDto
            {
                Id = x.Id,
                // Fecha de creación
                Fecha = x.Fecha,
                Usuario = x.Usuario.NombreApellido,
                UsuarioId = x.UsuarioId,
                UsuarioFinalizado = x.UsuarioFinalizado?.NombreApellido ?? "-",
                FechaFinalizado = x.FechaFinalizado,
                Cliente = x.Cliente.NroCliente + " - " + x.Cliente.Nombre,
                ClienteId = x.ClienteId,
                Destino = x.Destino.Nombre,
                DestinoId = x.DestinoId,
                Asistencia = x.Asistencia.Nombre,
                AsistenciaId = x.AsistenciaId,
                Incidencia = x.Tarea.Descripcion,
                IncidenciaId = x.TareaId,
                Otro = x.Otro,
                TrabajoRealizado = x.TrabajoRealizado,
                Guardia = x.Guardia
            }).ToList();
        }

        public async Task CrearAsync(CrearIncidenciaDto dto)
        {
            var incidencia = new Incidencia
            {
                ClienteId = dto.ClienteId,
                DestinoId = dto.DestinoId,
                TareaId = dto.TareaId,
                AsistenciaId = dto.AsistenciaId,
                EstadoIncidenciaId = dto.EstadoIncidenciaId,
                Otro = dto.Otro,
                TrabajoRealizado = dto.TrabajoRealizado,
                UsuarioId = ObtenerUsuarioIdActual(),
                Fecha = DateTime.UtcNow,
                Guardia = dto.Guardia
            };

            // Finalizado
            if (dto.EstadoIncidenciaId == 2)
            {
                incidencia.UsuarioFinalizadoId = ObtenerUsuarioIdActual();
                incidencia.FechaFinalizado = DateTime.UtcNow;
            } else if (dto.EstadoIncidenciaId == 1)
            {
                incidencia.Comentario = dto.Comentario;
            }

            await _repository.CrearAsync(incidencia);
        }

        public async Task EditarAsync(int id, EditarIncidenciaDto dto, int usuarioId)
        {
            // Buscar incidencia existente
            Incidencia? incidencia = await _repository.ObtenerPorIdAsync(id);

            if (incidencia == null)
            {
                throw new KeyNotFoundException("La incidencia no existe.");
            }

            // Validar usuario creador
            if (incidencia.UsuarioId != usuarioId)
            {
                throw new UnauthorizedAccessException("Solo el usuario que creó la incidencia puede editarla.");
            }

            // Validar tiempo máximo de edición
            // Este ejemplo supone que Fecha está guardada en UTC.
            DateTime ahora = DateTime.UtcNow;

            TimeSpan tiempoTranscurrido =
                ahora - incidencia.Fecha;

            if (tiempoTranscurrido < TimeSpan.Zero ||
                tiempoTranscurrido >= TimeSpan.FromHours(1))
            {
                throw new InvalidOperationException(
                    "La incidencia solo puede editarse durante la primera hora desde su creación."
                );
            }

            // Actualizar campos permitidos
            incidencia.ClienteId = dto.ClienteId!.Value;
            incidencia.DestinoId = dto.DestinoId!.Value;
            incidencia.AsistenciaId = dto.AsistenciaId!.Value;
            incidencia.TareaId = dto.TareaId!.Value;

            incidencia.Otro = dto.Otro;
            incidencia.TrabajoRealizado = dto.TrabajoRealizado;
            incidencia.Comentario = dto.Comentario;
            incidencia.Guardia = dto.Guardia;

            // Guardar cambios mediante Repository
            await _repository.ActualizarAsync(incidencia);
        }

        public async Task FinalizarAsync(int incidenciaId, string trabajoRealizado)
        {
            var incidencia = await _repository.ObtenerPorIdAsync(incidenciaId);

            if (incidencia == null) throw new Exception("Incidencia no encontrada");

            incidencia.EstadoIncidenciaId = 2; // Finalizado

            incidencia.UsuarioFinalizadoId = ObtenerUsuarioIdActual();

            incidencia.FechaFinalizado = DateTime.UtcNow;

            incidencia.TrabajoRealizado = trabajoRealizado;

            await _repository.ActualizarAsync(incidencia);
        }

        public async Task<CatalogosIncidenciaDto> ObtenerCatalogosAsync()
        {
            var asistencias =
                await _repository.ObtenerAsistenciasAsync();

            var destinos =
                await _repository.ObtenerDestinosAsync();

            var tareas =
                await _repository.ObtenerTareasSoporteAsync();

            return new CatalogosIncidenciaDto
            {
                Asistencias = asistencias
                    .Select(x => new ComboDTO
                    {
                        Id = x.Id,
                        Nombre = x.Nombre
                    })
                    .ToList(),

                Destinos = destinos
                    .Select(x => new ComboDTO
                    {
                        Id = x.Id,
                        Nombre = x.Nombre
                    })
                    .ToList(),

                Tareas = tareas
                    .Select(x => new ComboDTO
                    {
                        Id = x.Id,
                        Nombre = x.Descripcion
                    })
                    .ToList()
            };
        }

        public async Task<IncidenciaFinalizadaDto?> ObtenerPorIdAsync(int id)
        {
            Incidencia? incidencia = await _repository.ObtenerPorIdAsync(id);

            if (incidencia == null)
                return null;

            return new IncidenciaFinalizadaDto
            {
                Id = incidencia.Id,
                UsuarioId = incidencia.UsuarioId,
                Fecha = incidencia.Fecha,
                FechaFinalizado = incidencia.FechaFinalizado,
                Usuario = incidencia.Usuario?.NombreApellido ?? "",
                UsuarioFinalizado = incidencia.UsuarioFinalizado?.NombreApellido ?? "",
                Cliente = incidencia.Cliente?.Nombre ?? "",
                ClienteId = incidencia.ClienteId,
                Destino = incidencia.Destino?.Nombre ?? "",
                DestinoId = incidencia.DestinoId,
                Asistencia = incidencia.Asistencia?.Nombre ?? "",
                AsistenciaId = incidencia.AsistenciaId,
                Incidencia = incidencia.Tarea?.Descripcion ?? "",
                IncidenciaId = incidencia.TareaId,
                Otro = incidencia.Otro,
                TrabajoRealizado = incidencia.TrabajoRealizado,
                Guardia = incidencia.Guardia
            };
        }

        private int ObtenerUsuarioIdActual()
        {
            var claim = _httpContextAccessor.HttpContext?
                .User
                .FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null) throw new UnauthorizedAccessException("No se pudo identificar al usuario.");

            return int.Parse(claim.Value);
        }
    }
}