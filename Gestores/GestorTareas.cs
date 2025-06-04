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
}