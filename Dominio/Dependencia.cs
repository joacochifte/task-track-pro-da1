using Dominio.Enums;

namespace Dominio;

public class Dependencia
{
    public int Id { get; set; }
    public Tarea Tarea  { get; set; }
    public TipoDependencia Tipo { get; set; } = TipoDependencia.FinalAInicio;
}