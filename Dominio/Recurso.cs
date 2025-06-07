namespace Dominio;

public class Recurso : EntidadBase
{
    private int _proyectos = 0;
    private int _tareas = 0;
    private Proyecto? _proyecto;
    private string _nombre = "Sin nombre";
    private string _tipo = "Sin tipo";
    private static int _contadorIds = 1;
    public string Nombre
    {
        get => _nombre;
        set
        {
            if (!EsStringValido(value)) 
                throw new ArgumentException("El nombre no puede ser vacío");
            _nombre = value;
        }
    }

    public string Tipo
    {
        get => _tipo;
        set
        {
            if (!EsStringValido(value))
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
        Id = _contadorIds++;
    }
    private static bool EsStringValido(string input)
    {
        return !string.IsNullOrEmpty(input) && !string.IsNullOrWhiteSpace(input);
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

    /// <summary>
    /// Devuelve un proyecto solamente si el recurso es exclusivo del proyecto
    /// </summary>
    /// <returns>El proyecto del que el recurso es exclusivo</returns>
    public Proyecto? ObtenerProyectoExclusivo()
    {
        return EsExclusivo() ? _proyecto : null;
    }
}