namespace Dominio;

public class Recurso : EntidadBase
{
    private int _proyectos;
    private int _tareas;
    private Proyecto? _proyecto;
    private string _nombre = "Sin nombre";
    private string _tipo = "Sin tipo";
    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) 
                throw new ArgumentException("El nombre no puede ser vacío");
            _nombre = value;
        }
    }

    public string Tipo
    {
        get => _tipo;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El tipo no puede ser vacío");
            _tipo = value;
        }
    }

    private int _cantidadDisponible = 1;

    public int CantidadDisponible
    {
        get => _cantidadDisponible;
        set
        {
            if (value < 0)
                throw new ArgumentException("La cantidad disponible debe ser mayor a cero.");
            _cantidadDisponible = value;
        }
    }

    public string Descripcion { get; set; } = "";
    public Recurso()
    {
    }
    
    public override bool Equals(object? obj)
    {
        if (obj is not Recurso recurso)
        {
            return false;
        }
        return Nombre == recurso.Nombre;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Nombre);
    }

    public bool EsExclusivo()
    {
        return _proyectos <= 1;
    }

    public void IncrementarProyectos(Proyecto proyecto)
    {
        _proyecto = proyecto;
        _proyectos++;
    }

    public bool EnUso()
    {
        return _tareas > 0;
    }

    public void IncrementarTareas()
    {
        _tareas++;
    }

    public void DecrementarTareas()
    {
        _tareas--;
    }

    public Proyecto? ObtenerProyectoExclusivo()
    {
        return EsExclusivo() ? _proyecto : null;
    }
}