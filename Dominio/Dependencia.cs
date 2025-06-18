using Dominio.Enums;

namespace Dominio;

public class Dependencia
{
    public int Id { get; set; }
    public Tarea Tarea  { get; set; }
    public int TareaId { get; set; }
    public Tarea TareaSucesora { get; set; }
    public int TareaSucesoraId { get; set; }
    public TipoDependencia Tipo { get; set; } = TipoDependencia.FinalAInicio;
}