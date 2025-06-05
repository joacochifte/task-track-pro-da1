using Dominio.Enums;

namespace Dominio;

public class Sucesor
{
    public int Id { get; set; }
    public Tarea Tarea  { get; set; }
    public int TareaId { get; set; }
    public Tarea TareaPredecesora { get; set; }
    public int TareaPredecesoraId { get; set; }
    public TipoDependencia Tipo { get; set; } = TipoDependencia.FinalAInicio;
}