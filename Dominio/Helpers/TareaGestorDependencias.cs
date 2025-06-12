namespace Dominio;

public class TareaGestorDependencias
{
    public List<Sucesor> _sucesores;
    public List<Dependencia> _dependencias;

    public TareaGestorDependencias(List<Sucesor> sucesores, List<Dependencia> dependencias)
    {
       _sucesores = sucesores;
       _dependencias = dependencias;
    }
    
    public void AgregarSucesor(Sucesor d, Tarea tarea)
    {
        if (d == null)
        {
            throw new ArgumentNullException();
        }

        if (!ExisteSucesorConMismaTarea(d.Tarea))
        {
            d.TareaPredecesora = tarea;
            _sucesores.Add(d);
            var dependencia = new Dependencia();
            dependencia.Tarea = tarea;
            dependencia.Tipo = d.Tipo;
            d.Tarea?.AgregarDependencia(dependencia);
        }
    }
    
    private bool ExisteSucesorConMismaTarea(Tarea t)
    {
        foreach (var d in _sucesores)
        {
            if (d.Tarea == t)
            {
                return true;
            }
        }
        return false;
    }
    
    public void AgregarDependencia(Dependencia d, Tarea tarea)
    {
        if (ExisteDependenciaConMismaTarea(d.Tarea)) return;
        d.TareaSucesora = tarea;
        _dependencias.Add(d);
        var sucesor = new Sucesor();
        sucesor.Tarea = tarea;
        sucesor.Tipo = d.Tipo;
        d.Tarea.AgregarSucesor(sucesor);
        tarea.RecalcularCaminoCriticoDeProyecto();
    }
    
    private bool ExisteDependenciaConMismaTarea(Tarea t)
    {
        return _dependencias.Any(d => d.Tarea.Id == t.Id);
    }
}