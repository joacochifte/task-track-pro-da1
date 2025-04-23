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
    
    public List<Usuario> MiembrosDelProyecto { get; set; } = [];
    
    public List<Tarea> Tareas { get; } = [];
    public Usuario Administrador { get; set; }
    
    public Proyecto()
    {
        
    }
    public Proyecto(string nombre, string descripcion, DateTime fechaInicio)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        FechaInicio = fechaInicio;  
    }
    
    public Proyecto(string nombre, string descripcion, DateTime fechaInicio, Usuario administrador):this(nombre, descripcion, fechaInicio)
    {
        Administrador = administrador;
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
        if (Tareas.Count == 0)
        {
            return [];
        }

        var gradosEntrada = GradosDeEntrada();
        var sucesores = MapaSucesores();
        
        // Recorrida topológica - Se calcula comienzo y fin más tempranos
        var cola = new Queue<Tarea>();
        foreach (var t in Tareas)
        {
            if (gradosEntrada[t] == 0)
            {
                cola.Enqueue(t);
                t.ComienzoMasTemprano = 0;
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
            foreach (var suc in sucesores[tareaActual])
            {
                suc.ComienzoMasTemprano = int.Max(suc.ComienzoMasTemprano, tareaActual.FinMasTemprano);
                gradosEntrada[suc]--;
                if (gradosEntrada[suc] == 0) cola.Enqueue(suc);
            }
        }

        if (tareasProcesadas != Tareas.Count)
        {
            throw new InvalidOperationException("No se puede calcular camino crítico con presencia de ciclos");
        }
        
        // Calculamos final más temprano máximo de la recorrida anterior (esta es la duración del proyecto)
        var finalTempranoMaximo = Tareas.Select(t => t.FinMasTemprano).Max();

        // Todas las tareas sin sucesores tienen el fin más tardío como el final temprano máximo
        // de la recorrida anterior (o la duracion total del proyecto, que es lo mismo).
        foreach (var t in Tareas)
        {
            if (sucesores[t].Count == 0)
            {
                t.FinMasTardio = finalTempranoMaximo;
            }
        }
        
        // Recorrida reversa - Se calcula comienzo y fin más tardíos
        while (pila.Count > 0)
        {
            var tareaActual = pila.Pop();
            if (sucesores[tareaActual].Count > 0)
            {
                // El fin mas tardío de esta tarea debe ser el mínimo comienzo
                // más tardío de los sucesores
                var minComienzoTardioSucesores = sucesores[tareaActual].Select(s => s.ComienzoMasTardio).Min();
                tareaActual.FinMasTardio = int.Min(tareaActual.FinMasTardio, minComienzoTardioSucesores);
            }
        }
        
        // Todas las tareas con holgura 0.
        var tareasCriticas = Tareas
            .Where(t => t.Holgura == 0)
            .OrderBy(t => t.ComienzoMasTemprano)
            .ToList();

        
        // Ahora elijo un solo camino (por si hay varios)
        var tareaCriticaActual = tareasCriticas.First();
        
        var caminoCritico = new List<Tarea>();
        while (tareaCriticaActual != null)
        {
            caminoCritico.Add(tareaCriticaActual);
            
            Tarea siguienteTarea = null;
            
            var sucesoresPotenciales = tareaCriticaActual.Dependencias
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

    private Dictionary<Tarea, int> GradosDeEntrada()
    {
        // Inicialización diccionari de grados de entrada
        var gradosEntrada = new Dictionary<Tarea, int>();
        Tareas.ForEach(t => gradosEntrada[t] = 0);

        foreach (var t in Tareas)
        {
            foreach (var adj in t.Dependencias)
            {
                gradosEntrada[adj.Tarea]++;
            }
        }
        
        return gradosEntrada;
    }

    private Dictionary<Tarea, List<Tarea>> MapaSucesores()
    {
        var mapaSucesores = new Dictionary<Tarea, List<Tarea>>();
        
        foreach (var tareaOrigen in Tareas)
        {
            if (!mapaSucesores.ContainsKey(tareaOrigen))
            {
                mapaSucesores[tareaOrigen] = new List<Tarea>();
            }
            
            foreach (var suc in tareaOrigen.Dependencias)
            {
                var tareaDestino = suc.Tarea;
                mapaSucesores[tareaOrigen].Add(tareaDestino);
            }
        }

        return mapaSucesores;
    }

    public void AsignarRecursoATarea(Usuario usuario, Tarea tarea, Recurso recurso, int cantidad)
    {
        if (!usuario.EsAdminSistema && !Equals(Administrador, usuario))
        {
            throw new InvalidOperationException("El usuario no es el administrador del proyecto ni del sistema.");
        } 
        if (!Tareas.Contains(tarea))
        {
            throw new InvalidOperationException("La tarea no pertenece al proyecto.");
        }
        if (tarea.Estado.Equals(EstadoTarea.Completado))
        {
            throw new InvalidOperationException("No se puede asignar recursos a una tarea completada.");
        }
        tarea.AgregarRecurso(recurso, cantidad);
    }
}