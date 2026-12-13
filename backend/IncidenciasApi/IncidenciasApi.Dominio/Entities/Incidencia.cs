using IncidenciasApi.Dominio.Enums;

namespace IncidenciasApi.Dominio.Entities
{
    public class Incidencia
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public EstadoIncidencia Estado { get; set; } = EstadoIncidencia.Abierta;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
