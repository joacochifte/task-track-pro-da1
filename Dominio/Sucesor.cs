using Dominio.Enums;

namespace Dominio;

public class Sucesor
{
    public Tarea Tarea  { get; set; }
    public TipoDependencia Tipo { get; set; } = TipoDependencia.FinalAInicio;
}