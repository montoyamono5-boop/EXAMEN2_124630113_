using IncidenciasApi.Aplicacion.DTOs;
using IncidenciasApi.Aplicacion.Interfaces;
using IncidenciasApi.Dominio.Entities;
using IncidenciasApi.Dominio.Enums;
using IncidenciasApi.Dominio.Exceptions;

namespace IncidenciasApi.Aplicacion.Services
{
    public class IncidenciaService : IIncidenciaService
    {
        private readonly IIncidenciaRepository _repository;

        public IncidenciaService(IIncidenciaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<IncidenciaDto>> ObtenerTodasAsync()
        {
            var incidencias = await _repository.GetAllAsync();
            return incidencias.Select(MapToDto);
        }

        public async Task<IncidenciaDto> ObtenerPorIdAsync(int id)
        {
            var incidencia = await _repository.GetByIdAsync(id);
            if (incidencia == null)
            {
                throw new NotFoundException($"Incidencia con ID {id} no encontrada.");
            }
            return MapToDto(incidencia);
        }

        public async Task<IncidenciaDto> CrearAsync(CrearIncidenciaDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Titulo) || string.IsNullOrWhiteSpace(request.Descripcion))
            {
                throw new ValidationException("El Título y la Descripción no pueden estar vacíos.");
            }

            var estado = parseEstado(request.Estado);

            var nuevaIncidencia = new Incidencia
            {
                Titulo = request.Titulo.Trim(),
                Descripcion = request.Descripcion.Trim(),
                Estado = estado,
                FechaCreacion = DateTime.UtcNow
            };

            var creada = await _repository.AddAsync(nuevaIncidencia);
            return MapToDto(creada);
        }

        public async Task<IncidenciaDto> ActualizarAsync(int id, ActualizarIncidenciaDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Titulo) || string.IsNullOrWhiteSpace(request.Descripcion))
            {
                throw new ValidationException("El Título y la Descripción no pueden estar vacíos.");
            }

            var existente = await _repository.GetByIdAsync(id);
            if (existente == null)
            {
                throw new NotFoundException($"Incidencia con ID {id} no encontrada.");
            }

            existente.Titulo = request.Titulo.Trim();
            existente.Descripcion = request.Descripcion.Trim();
            existente.Estado = parseEstado(request.Estado);

            var actualizada = await _repository.UpdateAsync(existente);
            return MapToDto(actualizada!);
        }

        public async Task EliminarAsync(int id)
        {
            var eliminado = await _repository.DeleteAsync(id);
            if (!eliminado)
            {
                throw new NotFoundException($"Incidencia con ID {id} no encontrada para eliminar.");
            }
        }

        private static IncidenciaDto MapToDto(Incidencia i) => new IncidenciaDto
        {
            Id = i.Id,
            Titulo = i.Titulo,
            Descripcion = i.Descripcion,
            Estado = i.Estado.ToString(),
            FechaCreacion = i.FechaCreacion
        };

        private static EstadoIncidencia parseEstado(string estadoStr)
        {
            return Enum.TryParse<EstadoIncidencia>(estadoStr, true, out var result)
                ? result
                : EstadoIncidencia.Abierta;
        }
    }
}
