using Dominio.Enums;

namespace DTO;

public class SucesorDTO
{
    public TareaDTO Tarea  { get; set; }
    public TipoDependencia Tipo { get; set; } = TipoDependencia.FinalAInicio;
}