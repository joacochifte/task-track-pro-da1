using Dominio.Enums;

namespace Dominio;

public class Dependencia
{
    public Tarea Tarea  { get; set; }
    public TipoDependencia Tipo { get; set; } = TipoDependencia.FinalAInicio;
}