namespace Dominio;

public class Proyecto
{
    private string _descripcion = "";
    private DateTime _fechaInicio = DateTime.Today;
    public string Nombre { get; set; }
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

    private bool descripcionMenorIgual400(string descripcion)
    {
        return descripcion.Length <= 400;
    }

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
    
    private bool fechaInicioActualOFutura(DateTime fechaInicio)
    {
        return fechaInicio >= DateTime.Today;
    }
    
    public Proyecto()
    {
        Nombre = "";
        Descripcion = "";
        FechaInicio = DateTime.Today;
    }
    public Proyecto(string nombre, string descripcion, DateTime fechaInicio)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        FechaInicio = fechaInicio;  
    }
}