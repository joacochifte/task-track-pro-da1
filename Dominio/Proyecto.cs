namespace Dominio;

public class Proyecto
{
    public string Nombre { get; set; } = "";
    
    private string _descripcion = "";
    public string Descripcion {
        get => _descripcion;
        set
        {
            if (!descripcionMenorIgual400(value))
            {
                throw new ArgumentException("La descripción del proyecto no puede exceder 400 caracteres");
            }
            _descripcion = value;
        }
    }
    
    private DateTime _fechaInicio = DateTime.Today;
    public DateTime FechaInicio
    {
        get => _fechaInicio;
        set
        {
            if (!fechaInicioActualOFutura(value))
            {
                throw new ArgumentException("La fecha de inicio del proyecto no puede ser anterior a la fecha de hoy");
            }
            _fechaInicio = value;
        }
    }
    
    public List<AsignacionUsuarioProyecto> ListaAsignaciones { get; set; } = [];
    
    public List<Tarea> ListaTareas { get; } = [];
    
    public Proyecto()
    {
        
    }
    public Proyecto(string nombre, string descripcion, DateTime fechaInicio)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        FechaInicio = fechaInicio;  
    }
    private bool descripcionMenorIgual400(string descripcion)
    {
        return descripcion.Length <= 400;
    }
    
    private bool fechaInicioActualOFutura(DateTime fechaInicio)
    {
        return fechaInicio >= DateTime.Today;
    }

    public void AgregarAsignacion(AsignacionUsuarioProyecto aup)
    {
        if (!ListaAsignaciones.Contains(aup))
        {
            ListaAsignaciones.Add(aup); 
        }
    }
    
    public override bool Equals(object? obj)
    {
        if (obj is Proyecto proyecto)
        {
            return proyecto.Nombre == this.Nombre;
        }
        return false;
    }

    public List<Tarea> CaminoCritico()
    {
        // Inicialización diccionari de grados de entrada
        var gradosEntrada = new Dictionary<Tarea, int>();
        ListaTareas.ForEach(t => gradosEntrada[t] = 0);

        foreach (var t in ListaTareas)
        {
            foreach (var adj in t.Dependencias)
            {
                gradosEntrada[adj.Tarea]++;
            }
        }

        return ListaTareas.OrderBy(t => gradosEntrada[t]).ToList();
    }
}