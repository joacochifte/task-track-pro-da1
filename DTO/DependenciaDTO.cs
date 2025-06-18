using Dominio.Enums;

namespace DTO;

public class DependenciaDTO
{
    public TareaDTO Tarea  { get; set; }
    public TipoDependencia Tipo { get; set; }
}