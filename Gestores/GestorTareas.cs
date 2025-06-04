using Dominio;

namespace Gestores;

public class GestorTareas
{
    public List<Recurso> RecursosSinCantidades(Tarea tarea)
    {
        return tarea.RecursosSinCantidades();
    }
    
    public void BloquearTarea(Tarea tarea)
    {
        tarea.BloquearTarea();
    }
        
    public void EstablecerTareaPendiente(Tarea tarea)
    {
        tarea.EstablecerTareaPendiente();
    }
    
    public void CompletarTarea(Tarea tarea)
    {
        tarea.CompletarTarea();
    }
        
    public void AgregarDependencia(Tarea tarea, Dependencia dependencia)
    {
        tarea.AgregarDependencia(dependencia);
    }
        
    public void EliminarDependencia(Tarea tarea, int dependenciaId)
    {
        tarea.EliminarDependencia(dependenciaId);
    }
}