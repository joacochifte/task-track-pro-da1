namespace Dominio.Helpers;

public class CalculadorDisponibilidadDeRecursos
{
    private readonly List<Tarea> _tareas;

    public CalculadorDisponibilidadDeRecursos(List<Tarea> tareas)
    {
        _tareas = tareas;
    }
    
    public int UsoTotalDeRecurso(Recurso recurso, DateTime fechaInicio, DateTime fechaFin)
    {
        return _tareas
            .Where(t => HayOverlapDeFechas(t, fechaInicio, fechaFin))
            .Select(t => t.UsoTotalDeRecurso(recurso))
            .Sum();
    }

    private static bool HayOverlapDeFechas(Tarea t, DateTime fechaInicio, DateTime fechaFin)
    {
        if (t.FechaInicio >= fechaInicio && t.FechaInicio < fechaFin)
        {
            return true;
        }

        if (t.FechaFin > fechaInicio && t.FechaFin <= fechaFin)
        {
            return true;
        }

        if (t.FechaInicio <= fechaInicio && t.FechaFin >= fechaFin)
        {
            return true;
        }

        return false;
    }
    
    public HashSet<Recurso> RecursosUsados()
    {
        var recursos = new HashSet<Recurso>();
        foreach (var tarea in _tareas)
        {
            tarea.RecursosUsadosPorTarea().ForEach(recurso => recursos.Add(recurso));
        }
        
        return recursos;
    }
}