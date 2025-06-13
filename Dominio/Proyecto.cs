using Dominio.Enums;
using Dominio.Excepciones;
using Dominio.Helpers;

namespace Dominio;

public class Proyecto : EntidadBase
{
    private string _nombre = "";
    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El nombre del proyecto no puede estar vacío ni ser solo espacios.");
            }
            _nombre = value;
        }
    }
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

    public DateTime FechaFinalizacion => FechaInicio.AddHours(DuracionEnHoras);
    
    public List<Usuario> MiembrosDelProyecto { get; set; } = [];
    
    public List<Tarea> Tareas { get; } = [];
    public Usuario? Administrador { get; set; }
    public Usuario? Lider { get; set; }
    public int DuracionEnHoras { get; private set; } = 0;
    private CalculadorDisponibilidadDeRecursos _calculadorRecursos;
    public Proyecto()
    {
        _calculadorRecursos = new CalculadorDisponibilidadDeRecursos(Tareas);
    }

    public Proyecto(string nombre, string descripcion, DateTime fechaInicio) : this()
    {
        Nombre = nombre;
        Descripcion = descripcion;
        FechaInicio = fechaInicio;  
    }
    
    public Proyecto(string nombre, string descripcion, DateTime fechaInicio, Usuario administrador):this(nombre, descripcion, fechaInicio)
    {
        Administrador = administrador;
    }
    
    public Proyecto(string nombre, string descripcion, DateTime fechaInicio, Usuario administrador, Usuario lider):this(nombre, descripcion, fechaInicio, administrador)
    {
        Lider = lider;
    }
    
    private bool descripcionMenorIgual400(string descripcion)
    {
        return descripcion.Length <= 400;
    }
    
    private bool fechaInicioActualOFutura(DateTime fechaInicio)
    {
        return fechaInicio >= DateTime.Today;
    }

    public void AgregarMiembro(Usuario usuario)
    {
        if (!MiembrosDelProyecto.Contains(usuario))
        {
            MiembrosDelProyecto.Add(usuario);
            usuario.AsignarAProyecto(this);
        }
    }

    public void EliminarMiembro(Usuario usuario)
    {
        foreach (var tarea in Tareas)
        {
            tarea.DesasignarUsuario(usuario);
        }
        MiembrosDelProyecto.Remove(usuario);
    }
     
    public void AgregarTarea(Tarea tarea, Usuario usuarioQueIntentaAgregar)
    {
        ValidarPermisosDeLideres(usuarioQueIntentaAgregar);
        if (Tareas.Any(t => t.Titulo == tarea.Titulo))
        {
            throw new InvalidOperationException("Ya existe una tarea con ese título.");
        }
        if (!Tareas.Contains(tarea))
        {
            Tareas.Add(tarea);
            tarea.Proyecto = this;
            CaminoCritico();
        }
    }

    public void AsignarMiembroATarea(Usuario miembroDeProyecto, Tarea tarea, Usuario usuarioQueIntentaAsignar)
    {
        ValidarPermisosDeLideres(usuarioQueIntentaAsignar);
        ValidarTareaSeAsignaAMiembroDeProyecto(miembroDeProyecto);
        ValidarTareaPerteneceAlProyecto(tarea);
        
        tarea.UsuariosAsignados.Add(miembroDeProyecto);
        miembroDeProyecto.TareasAsignadas.Add(tarea);
    }
    
    public void EliminarAsignacionDeTarea(Usuario miembroDeProyecto, Tarea tarea, Usuario usuarioQueIntentaDesasignar)
    {
        ValidarPermisosDeLideres(usuarioQueIntentaDesasignar);
        ValidarQueExisteLaAsignacionTareaUsuario(tarea, miembroDeProyecto);
        
        tarea.UsuariosAsignados.Remove(miembroDeProyecto);
        miembroDeProyecto.TareasAsignadas.Remove(tarea);
    }

    public void MarcarTareaComoEfectuada(Usuario miembroDeProyecto, Tarea tarea)
    {
        ValidarQueExisteLaAsignacionTareaUsuario(tarea,  miembroDeProyecto);
        tarea.CompletarTarea();
    }
    
    private void ValidarPermisosDeAdministradorProyecto(Usuario usuario)
    {
        if (!usuario.Equals(Administrador))
        {
            throw new NoAutorizadoException("Solo los administradores de proyecto pueden realizar esta acción.");
        }
    }
    
    private void ValidarPermisosDeAdministradores(Usuario usuario)
    {
        if (!usuario.Equals(Administrador) && !usuario.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden realizar esta acción.");
        }
    }
        
    private void ValidarPermisosDeLideres(Usuario usuario)
    {
        if (!UsuarioTienePermisosDeLider(usuario))
        {
            throw new NoAutorizadoException("Solo los líderes o administradores pueden realizar esta acción.");
        }
    }

    public bool UsuarioTienePermisosDeLider(Usuario usuario)
    {
        return usuario.Equals(Lider) || usuario.Equals(Administrador) || usuario.EsAdminSistema;
    }
    
    private void ValidarTareaSeAsignaAMiembroDeProyecto(Usuario usuario)
    {
        if (!MiembrosDelProyecto.Contains(usuario))
        {
            throw new InvalidOperationException("No se puede asignar la tarea a un usuario que no es miembro del proyecto.");
        }
    }
    
    private void ValidarTareaPerteneceAlProyecto(Tarea tarea)
    {
        if (!Tareas.Contains(tarea))
        {
            throw new InvalidOperationException("La tarea no pertenece al proyecto.");
        }
    }

    private void ValidarQueExisteLaAsignacionTareaUsuario(Tarea tarea, Usuario usuario)
    {
        if (!tarea.UsuariosAsignados.Contains(usuario) && !usuario.TareasAsignadas.Contains(tarea))
        {
            throw new InvalidOperationException("El usuario no está asignado a esta tarea.");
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

    public void AsignarRecursoATarea(Usuario usuario, Tarea tarea, Recurso recurso, int cantidad)
    {
        ValidarPermisosDeAdministradores(usuario);
        ValidarTareaPerteneceAlProyecto(tarea);
        if (tarea.Estado.Equals(EstadoTarea.Completado))
        {
            throw new InvalidOperationException("No se puede asignar recursos a una tarea completada.");
        }

        if (!_calculadorRecursos.RecursosUsados().Contains(recurso))
        {
            recurso.IncrementarProyectos(this);
        }
        tarea.AgregarRecurso(recurso, cantidad);
    }

    public void DesasignarRecursoDeTarea(Usuario usuario, Tarea tarea, Recurso recurso)
    {
        ValidarPermisosDeAdministradores(usuario);
        ValidarTareaPerteneceAlProyecto(tarea);
        tarea.DesasignarRecurso(recurso);
    }

    public void ModificarCantidadRecursoDeTarea(Usuario usuario, Tarea tarea, Recurso recurso, int nuevaCantidad)
    {
        ValidarPermisosDeAdministradores(usuario);
        ValidarTareaPerteneceAlProyecto(tarea);
        ValidarRecursoPerteneceATarea(recurso, tarea);
        tarea.ModificarCantidadRecurso(recurso, nuevaCantidad);
    }

    private void ValidarRecursoPerteneceATarea(Recurso recurso, Tarea tarea)
    {
        if (!tarea.RecursoPerteneceATarea(recurso))
        {
            throw new InvalidOperationException("El recurso no se encuentra en la lista de recursos asignados");
        }
    }
    
    public Tarea ObtenerTareaPorId(int id)
    {
        var tarea = Tareas.SingleOrDefault(t => t.Id == id);
        if (tarea == null)
        {
            throw new ArgumentException($"No existe una tarea con el id {id}.");
        }
        return tarea;
    }

    public List<Tarea> TareasDisponiblesParaAsignar(Tarea tarea)
    {
        return Tareas
            .Where(t => !t.Equals(tarea))
            .Where(t => !tarea.Dependencias.Select(d => d.Tarea).Contains(t))
            .ToList();
    }

    public List<Tarea> TareasNoCompletadas()
    {
        return Tareas.Where(tarea => !(tarea.Estado == EstadoTarea.Completado)).ToList();
    }

    public int UsoTotalDeRecurso(Recurso recurso, DateTime fechaInicio, DateTime fechaFin)
    {
        return _calculadorRecursos.UsoTotalDeRecurso(recurso, fechaInicio, fechaFin);
    }
    
    public HashSet<Recurso> RecursosUsadosPorProyecto()
    {
        return _calculadorRecursos.RecursosUsados();
    }

    public List<Tarea> CaminoCritico()
    {
        var calculadorRutaCritica = new CalculadorRutaCritica(Tareas);
        var camino = calculadorRutaCritica.CaminoCritico();
        DuracionEnHoras = calculadorRutaCritica.DuracionEnHoras;
        return camino;
    }
    public List<Usuario> ObtenerMiembrosNoAsignadosATarea(Tarea tarea)
    {
        return MiembrosDelProyecto.Where(u => !tarea.UsuariosAsignados.Contains(u)).ToList();
    }
}