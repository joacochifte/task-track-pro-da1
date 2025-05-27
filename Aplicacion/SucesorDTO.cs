using Dominio.Enums;

namespace Aplicacion;

public class SucesorDTO
{
    public TareaDTO Tarea  { get; set; }
    public TipoDependencia Tipo { get; set; } = TipoDependencia.FinalAInicio;
}