using IncidenciasApi.Aplicacion.DTOs;

namespace IncidenciasApi.Aplicacion.Interfaces
{
    public interface IIncidenciaService
    {
        Task<IEnumerable<IncidenciaDto>> ObtenerTodasAsync();
        Task<IncidenciaDto> ObtenerPorIdAsync(int id);
        Task<IncidenciaDto> CrearAsync(CrearIncidenciaDto request);
        Task<IncidenciaDto> ActualizarAsync(int id, ActualizarIncidenciaDto request);
        Task EliminarAsync(int id);
    }
}
