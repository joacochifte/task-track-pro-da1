namespace Dominio;

public class Tarea
{
    public const int CantidadRecursosInvalida = 0;
    public const int ValorComienzoPorDefecto = -1;
    public const int ValorFinPorDefecto = -1;
    public const int HolguraMinima = 0;
    
    private string _titulo = "Sin título";
    private string _descripcion = "Sin descripcion";
    private int _duracion;
    private float _holgura;
    private int _comienzoMasTemprano = ValorComienzoPorDefecto;
    private int _finMasTardio = int.MaxValue;
    private DateTime _fechaInicio =  DateTime.Today;
    private bool _atrasada;
    public int Id { get; set; }
    public string Titulo
    {
        get => _titulo;
        set
        {
            ValidarTitulo(value);
            _titulo = value;
        }
    }
    
    private void ValidarTitulo(string titulo)
    {
        if (!EsTituloValido(titulo))
        {
            throw new ArgumentException("El título no puede ser vacio.");
        }
    }
    
    private static bool EsTituloValido(string input)
    {
        return !string.IsNullOrEmpty(input) && !string.IsNullOrWhiteSpace(input);
    }

    public string Descripcion {
        get => _descripcion;
        set
        {
            ValidarDescripcion(value);
            _descripcion = value;
        } 
    }
    
    public void ValidarDescripcion(string descripcion)
    {
        if (descripcion == null)
        {
            throw new ArgumentException("La descripción debe de ser una cadena de caracteres.");
        }
    }
    
    public DateTime FechaInicio
    {
        get => _fechaInicio;
        set
        {
            ValidarFechaInicio(value);
            _fechaInicio = value;
        }
    }
    
    public void ValidarFechaInicio(DateTime fecha)
    {
        if (fecha.CompareTo(DateTime.Today) < 0)
        {
            throw new ArgumentException("La fecha de inicio no puede ser anterior a hoy.");
        }
    }

    public DateTime FechaFin => FechaInicio.AddHours(Duracion);

    public int Duracion // Duración en horas
    {
        get => _duracion;
        set
        {
            ValidarDuracion(value);
            _duracion = value;
            if (Holgura == HolguraMinima)
            {
                foreach (var u in UsuariosAsignados)
                {
                    u.AgregarAlerta($"Cambio duración tarea {Titulo}", $"La nueva duración de la tarea {Titulo} es {value}");
                }
            }

            RecalcularCaminoCriticoDeProyecto();
        }
    }

    public void ValidarDuracion(int duracion)
    {
        if (!EsMayorOIgualACero(duracion))
        {
            throw new ArgumentException("La duración no puede ser negativa.");
        }
    }
    
    private bool EsMayorOIgualACero(int n)
    {
        return n >= 0;
    }
    
    public float Holgura
    {
        get => _holgura;
        set
        {
            int valor = (int)value;
            ValidarHolgura(valor);
            _holgura = value;
        }
    }
    
    public void ValidarHolgura(int holgura)
    {
        if (!EsMayorOIgualACero(holgura))
        {
            throw new ArgumentException("La holgura no puede ser negativa.");
        }
    }

    
    // public Dictionary<Recurso, int> Recursos { get; set; } = new();
    public ICollection<RecursoTarea> Recursos { get; } = [];
    public List<Sucesor> Sucesores { get; set; } = new List<Sucesor>();
    public List<Dependencia> Dependencias { get; } = [];
    public EstadoTarea Estado { get; private set; } = EstadoTarea.Pendiente;
    public DateTime FechaCompletada { get; set; }
    public List<Usuario> UsuariosAsignados { get; set; } = [];

    public int ComienzoMasTemprano
    {
        get => _comienzoMasTemprano;
        set
        {
            _comienzoMasTemprano = value;
            FinMasTemprano = ComienzoMasTemprano + Duracion;
            if (ComienzoMasTardio != ValorComienzoPorDefecto)
            {
                Holgura = ComienzoMasTardio - ComienzoMasTemprano;
            }
        }
    }

    public int FinMasTemprano { get; private set; } = ValorFinPorDefecto;

    public int FinMasTardio
    {
        get => _finMasTardio;
        set
        {
            _finMasTardio = value;
            ComienzoMasTardio = FinMasTardio - Duracion;
            if (ComienzoMasTemprano != ValorComienzoPorDefecto)
            {
                Holgura = ComienzoMasTardio - ComienzoMasTemprano;
            }
        }
    }

    public int ComienzoMasTardio { get; private set; } = ValorComienzoPorDefecto;

    public bool Atrasada
    {
        get => _atrasada;
        set
        {
            _atrasada = value;
            if (value && Holgura == HolguraMinima)
            {
                foreach (var u in UsuariosAsignados)
                {
                    u.AgregarAlerta($"Atraso tarea {Titulo}", $"La tarea crítica {Titulo} a sufrido un atraso.");
                }
            }
        }
    }
    
    public Proyecto? Proyecto { get; set; }
    
    private TareaGestorRecursos _tareaGestorRecursos;

    public Tarea()
    {
        _tareaGestorRecursos = new TareaGestorRecursos(Recursos);
    }

    public Tarea(string unTitulo, string unaDescripcion, DateTime unaFechaInicio, int unaDuracion) : this()
    {
        Titulo = unTitulo;
        Descripcion = unaDescripcion;
        FechaInicio = unaFechaInicio;
        Duracion = unaDuracion;
    }
    
    public Tarea(string unTitulo, string unaDescripcion, int unaDuracion) : this(unTitulo, unaDescripcion, DateTime.Today, unaDuracion)
    {
        
    }
    
    public void AgregarRecurso(Recurso recurso, int cantidad)
    {
        _tareaGestorRecursos.AgregarRecurso(recurso, cantidad, this);
    }

    public void ModificarCantidadRecurso(Recurso recurso, int nuevaCantidad)
    {
        _tareaGestorRecursos.ModificarCantidadRecurso(recurso, nuevaCantidad);
    }
    
    public void DesasignarRecurso(Recurso recurso)
    {
        _tareaGestorRecursos.DesasignarRecurso(recurso);
    }

    public void AgregarSucesor(Sucesor d)
    {
        if (d == null)
        {
            throw new ArgumentNullException();
        }

        if (!ExisteSucesorConMismaTarea(d.Tarea))
        {
            d.TareaPredecesora = this;
            Sucesores.Add(d);
            var dependencia = new Dependencia();
            dependencia.Tarea = this;
            dependencia.Tipo = d.Tipo;
            d.Tarea?.AgregarDependencia(dependencia);
        }
    }

    public void AgregarDependencia(Dependencia d)
    {
        if (ExisteDependenciaConMismaTarea(d.Tarea)) return;
        d.TareaSucesora = this;
        Dependencias.Add(d);
        var sucesor = new Sucesor();
        sucesor.Tarea = this;
        sucesor.Tipo = d.Tipo;
        d.Tarea.AgregarSucesor(sucesor);
        RecalcularCaminoCriticoDeProyecto();
    }

    public void BloquearTarea()
    {
        if (Estado == EstadoTarea.Completado)
        {
            throw new InvalidOperationException("No se puede bloquear una tarea previamente completada.");
        }
        Estado = EstadoTarea.Bloqueado;
    }
    
    public void CompletarTarea()
    {
        ValidarSePuedeCompletarTarea();
        Estado = EstadoTarea.Completado;
        FechaCompletada = DateTime.Today;
        RecalcularCaminoCriticoDeProyecto();
        foreach (var recurso in RecursosUsadosPorTarea())
        {
            recurso.DecrementarTareas();
        }
    }

    public void EstablecerTareaPendiente()
    {
        Estado = EstadoTarea.Pendiente;
    }

    private bool ExisteSucesorConMismaTarea(Tarea t)
    {
        foreach (var d in Sucesores)
        {
            if (d.Tarea == t)
            {
                return true;
            }
        }
        return false;
    }

    private bool ExisteDependenciaConMismaTarea(Tarea t)
    {
        return Dependencias.Any(d => d.Tarea.Id == t.Id);
    }
    
    private void ValidarSePuedeCompletarTarea()
    {
        if (Estado == EstadoTarea.Bloqueado)
        {
            throw new InvalidOperationException("No se puede completar una tarea bloqueada");
        }
    }

    public List<Recurso> RecursosSinCantidades()
    {
        return _tareaGestorRecursos.RecursosSinCantidades();
    }
    
    public void DesasignarUsuario(Usuario usuario)
    {
        UsuariosAsignados.RemoveAll(u => u.Id == usuario.Id);
    }
    
    public int UsoTotalDeRecurso(Recurso recurso)
    {
        return _tareaGestorRecursos.UsoTotalDeRecurso(recurso);
    }

    public List<Recurso> RecursosUsadosPorTarea()
    {
        return _tareaGestorRecursos.RecursosUsadosPorTarea();
    }

    public bool RecursoPerteneceATarea(Recurso recurso)
    {
        return _tareaGestorRecursos.RecursoPerteneceATarea(recurso);
    }

    public void RecalcularCaminoCriticoDeProyecto()
    {
        Proyecto?.CaminoCritico();
    }
}