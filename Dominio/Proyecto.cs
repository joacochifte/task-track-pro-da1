using Dominio.Enums;
using Dominio.Excepciones;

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
    
    public List<Usuario> MiembrosDelProyecto { get; set; } = [];
    
    public List<Tarea> Tareas { get; } = [];
    public Usuario? Administrador { get; set; }
    public Usuario? Lider { get; set; }
    public int DuracionEnHoras { get; private set; } = 0;
    public Proyecto()
    {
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

    public void EliminarTarea(Tarea tarea, Usuario usuarioQueIntentaEliminar)
    {
        ValidarPermisosDeLideres(usuarioQueIntentaEliminar);
        foreach (var miembro in MiembrosDelProyecto)
        {
            miembro.TareasAsignadas.Remove(tarea);
        }
        
        Tareas.Remove(tarea);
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
        if (!usuario.Equals(Lider) && !usuario.Equals(Administrador) && !usuario.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los líderes o administradores pueden realizar esta acción.");
        }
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

    public List<Tarea> CaminoCritico()
    {
        ResetearTareas();
        var tareasPendientes = Tareas.Where(t=> t.Estado != EstadoTarea.Completado).ToList();
        var sucesoresPendientes = SucesoresPendientes(tareasPendientes);
        
        if (tareasPendientes.Count == 0)
        {
            DuracionEnHoras = 0;
            return [];
        }

        var gradosEntrada = GradosDeEntrada(tareasPendientes);
        
        // Recorrida topológica - Se calcula comienzo y fin más tempranos
        var cola = new Queue<Tarea>();
        foreach (var t in tareasPendientes)
        {
            if (gradosEntrada[t] == 0)
            {
                cola.Enqueue(t);
                if (t.FechaInicio > DateTime.Today)
                {
                    var diferencia = t.FechaInicio - DateTime.Today;
                    var horas = (int) diferencia.TotalHours;
                    t.ComienzoMasTemprano = horas;
                }
                else
                {
                    t.ComienzoMasTemprano = 0;
                }
            };
        }
        
        var pila = new Stack<Tarea>(); // En principio esto es para la recorrida reversa
        var tareasProcesadas = 0;
        while (cola.Count > 0)
        {
            // Si llegué a esta tarea es porque ya pasé por todos sus predecesores
            var tareaActual = cola.Dequeue();
            tareasProcesadas++;
            pila.Push(tareaActual); // Para la recorrida reversa
            
            // El comienzo más temprano de un sucesor es el máximo del fin más temprano de sus predecesores.
            foreach (var dep in sucesoresPendientes[tareaActual])
            {
                var suc = dep.Tarea;
                if (dep.Tipo == TipoDependencia.FinalAInicio)
                {
                    suc.ComienzoMasTemprano = int.Max(suc.ComienzoMasTemprano, tareaActual.FinMasTemprano);
                }
                else
                {
                    suc.ComienzoMasTemprano = int.Max(suc.ComienzoMasTemprano, tareaActual.ComienzoMasTemprano);
                }
                if (DateTime.Today.AddHours(suc.ComienzoMasTemprano) < suc.FechaInicio)
                {
                    var diferenciaTiempo = suc.FechaInicio - DateTime.Today;
                    var horas = (int) diferenciaTiempo.TotalHours;
                    suc.ComienzoMasTemprano = horas;
                }
                gradosEntrada[suc]--;
                if (gradosEntrada[suc] == 0) cola.Enqueue(suc);
            }
        }

        if (tareasProcesadas != tareasPendientes.Count)
        {
            throw new InvalidOperationException("No se puede calcular camino crítico con presencia de ciclos");
        }
        
        // Calculamos final más temprano máximo de la recorrida anterior (esta es la duración del proyecto)
        var finalTempranoMaximo = tareasPendientes.Select(t => t.FinMasTemprano).Max();
        DuracionEnHoras = finalTempranoMaximo;

        // Todas las tareas sin sucesores tienen el fin más tardío como el final temprano máximo
        // de la recorrida anterior (o la duracion total del proyecto, que es lo mismo).
        foreach (var t in tareasPendientes)
        {
            if (sucesoresPendientes[t].Count == 0)
            {
                t.FinMasTardio = finalTempranoMaximo;
            }
        }
        
        // Recorrida reversa - Se calcula comienzo y fin más tardíos
        while (pila.Count > 0)
        {
            var tareaActual = pila.Pop();
            if (sucesoresPendientes[tareaActual].Count > 0)
            {
                int finMasTardioCalculadorParaTareaActual = finalTempranoMaximo;

                foreach (var suc in sucesoresPendientes[tareaActual])
                {
                    var tareaSucesora = suc.Tarea;

                    int valorLimite;

                    // El límite es el final más tardío del sucesor
                    if (suc.Tipo == TipoDependencia.FinalAInicio)
                    {
                        valorLimite = tareaSucesora.ComienzoMasTardio;
                    }
                    else
                    {
                        valorLimite = tareaSucesora.ComienzoMasTardio + tareaActual.Duracion;
                    }

                    if (valorLimite < finMasTardioCalculadorParaTareaActual)
                    {
                        finMasTardioCalculadorParaTareaActual = valorLimite;
                    }
                }
                tareaActual.FinMasTardio = finMasTardioCalculadorParaTareaActual;
            }
        }
        
        // Todas las tareas con holgura 0.
        var tareasCriticas = tareasPendientes
            .Where(t => t.Holgura == 0)
            .OrderBy(t => t.ComienzoMasTemprano)
            .ToList();

        
        // Ahora elijo un solo camino (por si hay varios)
        var caminoCritico = ElegirCamino(tareasCriticas, sucesoresPendientes);
        
        return caminoCritico;
    }

    private static List<Tarea> ElegirCamino(List<Tarea> tareasCriticas, Dictionary<Tarea, List<Sucesor>> sucesoresPendientes)
    {
        var tareaCriticaActual = tareasCriticas.First();
        
        var caminoCritico = new List<Tarea>();
        while (tareaCriticaActual != null)
        {
            caminoCritico.Add(tareaCriticaActual);
            
            Tarea siguienteTarea = null;
            
            var sucesoresPotenciales = sucesoresPendientes[tareaCriticaActual]
                .Select(dep => dep.Tarea);
            
            foreach (var sucesor in sucesoresPotenciales)
            {
                if (tareasCriticas.Contains(sucesor))
                {
                    siguienteTarea = sucesor;
                    break; // Dejo de buscar
                }
            }

            tareaCriticaActual = siguienteTarea;
        }
        
        return caminoCritico;
    }

    private Dictionary<Tarea, int> GradosDeEntrada(List<Tarea> tareasPendientes)
    {
        var sp = SucesoresPendientes(tareasPendientes);
        // Inicialización diccionari de grados de entrada
        var gradosEntrada = new Dictionary<Tarea, int>();
        Tareas.ForEach(t => gradosEntrada[t] = 0);

        foreach (var t in tareasPendientes)
        {
            foreach (var adj in sp[t])
            {
                gradosEntrada[adj.Tarea]++;
            }
        }
        
        return gradosEntrada;
    }

    private static Dictionary<Tarea, List<Sucesor>> SucesoresPendientes(List<Tarea> tareasPendientes)
    {
        var sucesoresPendientes = new Dictionary<Tarea, List<Sucesor>>();

        foreach (var t in tareasPendientes)
        {
            sucesoresPendientes[t] = t.Sucesores.Where(d => d.Tarea.Estado != EstadoTarea.Completado).ToList();
            
        }
        
        return sucesoresPendientes;
    }

    public void AsignarRecursoATarea(Usuario usuario, Tarea tarea, Recurso recurso, int cantidad)
    {
        ValidarPermisosDeAdministradores(usuario);
        ValidarTareaPerteneceAlProyecto(tarea);
        if (tarea.Estado.Equals(EstadoTarea.Completado))
        {
            throw new InvalidOperationException("No se puede asignar recursos a una tarea completada.");
        }

        if (!ObtenerRecursosDeTareas().Contains(recurso))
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
    
    /// <summary>
    /// Devuelve la lista de todos los recursos usados por las tareas del proyecto
    /// </summary>
    /// <returns>Los recursos usados por el proyecto</returns>
    private List<Recurso> ObtenerRecursosDeTareas()
    {
        var recursos = new List<Recurso>();
        foreach (var tarea in Tareas)
        {
            foreach (var recurso in tarea.RecursosUsadosPorTarea())
            {
                recursos.Add(recurso);
            }
        }
        
        return recursos;
    }

    /// <summary>
    /// Devuelve los valores de FinMasTardio y ComienzoMasTemprano de todas las tareas del proyecto a su valor original
    /// </summary>
    private void ResetearTareas()
    {
        foreach (var tarea in Tareas.Where(tarea => tarea.Estado != EstadoTarea.Completado))
        {
            tarea.FinMasTardio = int.MaxValue/2;
            tarea.ComienzoMasTemprano = -1;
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
        return Tareas
            .Where(t => HayOverlapDeFechas(t, fechaInicio, fechaFin))
            .Select(t => t.UsoTotalDeRecurso(recurso))
            .Sum();
    }

    private static bool HayOverlapDeFechas(Tarea t, DateTime fechaInicio, DateTime fechaFin)
    {
        if (t.FechaInicio >= fechaInicio && t.FechaInicio < fechaFin)
        {
            return true;
        }

        if (t.FechaFin > fechaInicio && t.FechaFin <= fechaFin)
        {
            return true;
        }

        if (t.FechaInicio <= fechaInicio && t.FechaFin >= fechaFin)
        {
            return true;
        }

        return false;
    }
    
    public HashSet<Recurso> RecursosUsadosPorProyecto()
    {
        var recursos = new HashSet<Recurso>();
        foreach (var tarea in Tareas)
        {
            tarea.RecursosUsadosPorTarea().ForEach(recurso => recursos.Add(recurso));
        }
        
        return recursos;
    }
}