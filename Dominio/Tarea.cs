namespace Dominio;

public class Tarea
{
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public DateTime FechaInicio { get; set; }
    public int Duracion { get; set; } // Duración en horas
    public int Holgura { get; set; }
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
}