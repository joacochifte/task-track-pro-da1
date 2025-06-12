namespace Dominio;

public class TareaGestorRecursos
{
    public const int CantidadRecursosInvalida = 0;
    
    public ICollection<RecursoTarea> _recursos;

    public TareaGestorRecursos(ICollection<RecursoTarea> recursos)
    {
        _recursos = recursos;
    }
    
    public void AgregarRecurso(Recurso recurso, int cantidad, Tarea tarea)
    {
        ValidarRecursoNoNulo(recurso);
        ValidarCantidadRecursosValida(cantidad);

        if (!ExisteRecurso(recurso))
        {
            var RecursoTarea = new RecursoTarea
            {
                Cantidad = cantidad,
                Recurso = recurso,
                Tarea = tarea
            };
            _recursos.Add(RecursoTarea);
            recurso.IncrementarTareas();
        }
        else
        {
            _recursos
                .First(rt => rt.Recurso.Equals(recurso)).Cantidad++;
        }
    }
    
    private void ValidarRecursoNoNulo(Recurso recurso)
    {
        if (recurso == null)
        {
            throw new ArgumentNullException();
        }
    }
    
    private void ValidarCantidadRecursosValida(int cantidad)
    {
        if (!EsCantidadDeRecursosValida(cantidad))
        {
            throw new ArgumentException("La cantidad debe ser mayor a cero.");
        }
    }
    
    private static bool EsCantidadDeRecursosValida(int cantidad)
    {
        return cantidad > CantidadRecursosInvalida;
    }
    
    private bool ExisteRecurso(Recurso recurso)
    {
        return _recursos.Any(rt => rt.Recurso.Equals(recurso));
    }
    
    public void ModificarCantidadRecurso(Recurso recurso, int nuevaCantidad)
    {
        _recursos.First(rt => rt.Recurso.Equals(recurso)).Cantidad = nuevaCantidad;
    }
    
    public void DesasignarRecurso(Recurso recurso)
    {
        ValidarRecursoPerteneceAListaDeRecursos(recurso);
        var rtAEliminar = new RecursoTarea
        {
            Recurso = recurso
        };
        _recursos.Remove(rtAEliminar);
    }
    
    private void ValidarRecursoPerteneceAListaDeRecursos(Recurso recurso)
    {
        if (!_recursos.Any(rt => rt.Recurso.Equals(recurso)))
        {
            throw new InvalidOperationException("El recurso no se encuentra en la lista de recursos asignados");
        }
    }
    
    public List<Recurso> RecursosSinCantidades()
    {
        return _recursos.Select(rt => rt.Recurso).ToList();
    }
    
    public int UsoTotalDeRecurso(Recurso recurso)
    {
        var recursoTarea = _recursos.FirstOrDefault(rt => rt.Recurso.Equals(recurso));
        return recursoTarea?.Cantidad ?? CantidadRecursosInvalida;
    }
    
    public List<Recurso> RecursosUsadosPorTarea()
    {
        return _recursos
            .Where(rt => rt.Cantidad != CantidadRecursosInvalida)
            .Select(rt => rt.Recurso)
            .ToList();
    }
    
    public bool RecursoPerteneceATarea(Recurso recurso)
    {
        return _recursos.Any(rt => rt.Recurso.Equals(recurso));
    }
}