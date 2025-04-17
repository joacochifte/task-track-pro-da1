namespace Dominio;

public class Tarea
{
    private string _titulo = "Sin título";
    private int _duracion = 0;
    private int _holgura = 0;

    public string Titulo
    {
        get => _titulo;
        set
        {
            if (!EsTituloValido(value))
            {
                throw new ArgumentException("Titulo no puede ser vacio");
            }
            _titulo = value;
        }
    }
    public string Descripcion { get; set; }
    public DateTime FechaInicio { get; set; }
    public int Duracion // Duración en horas
    {
        get => _duracion;
        set
        {
            if (!EsMayorACero(value)) 
                throw new ArgumentException("La duración no puede ser negativa");
            _duracion = value;
        }
    }

    public int Holgura
    {
        get => _holgura;
        set
        {
            if (!EsMayorACero(value)) 
                throw new ArgumentException("La holgura no puede ser negativa");
            _holgura = value;
        }
    }
    public List<Recurso> Recursos { get; set; }
    public List<Dependencia> Dependencias { get; set; }
    public EstadoTarea Estado { get; set; }
    public Tarea()
    {
        Recursos = new List<Recurso>();
        Dependencias = new List<Dependencia>();
        Estado = EstadoTarea.Pendiente;
    }

    public Tarea(string unTitulo, string unaDescripcion, DateTime unaFechaInicio, int unaDuracion)
    {
        Titulo = unTitulo;
        Descripcion = unaDescripcion;
        FechaInicio = unaFechaInicio;
        Duracion = unaDuracion;
        Estado = EstadoTarea.Pendiente;

        Holgura = 0;
        Recursos = new List<Recurso>();
        Dependencias = new List<Dependencia>();
    }
    
    public Tarea(string unTitulo, string unaDescripcion, int unaDuracion)
    {
        Titulo = unTitulo;
        Descripcion = unaDescripcion;
        Duracion = unaDuracion;
        Estado = EstadoTarea.Pendiente;
        
        Holgura = 0;
        Recursos = new List<Recurso>();
        Dependencias = new List<Dependencia>();
    }
    
    public void AgregarRecurso(Recurso r)
    {
        if (r == null)
        {
            throw new ArgumentNullException();
        }
        Recursos.Add(r);
    }

    public void AgregarDependencia(Dependencia d)
    {
        Dependencias.Add(d);
    }

    public void EfectuarTarea()
    {
        Estado = EstadoTarea.Completado;
    }

    public void BloquearTarea()
    {
        if (Estado == EstadoTarea.Completado)
        {
            throw new ArgumentException("La tarea ya ha sido completada");
        }
        Estado = EstadoTarea.Bloqueado;
    }

    private bool EsMayorACero(int tiempo)
    {
        return tiempo >= 0;
    }

    private bool EsTituloValido(string titulo)
    {
        return !titulo.Equals("");
    }
}