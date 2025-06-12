using Dominio.Enums;

namespace Dominio.Helpers;

public class CalculadorRutaCritica
{
    public int DuracionEnHoras { get; set; }
    private readonly List<Tarea> _tareas;

    public CalculadorRutaCritica(List<Tarea> tareas)
    {
        _tareas = tareas;
    }
    
    
    public List<Tarea> CaminoCritico()
    {
        ResetearTareas();
        var tareasPendientes = _tareas.Where(t=> t.Estado != EstadoTarea.Completado).ToList();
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
                        valorLimite = tareaSucesora.ComienzoMasTardio + tareaActual.DuracionEnHoras;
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
        _tareas.ForEach(t => gradosEntrada[t] = 0);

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
    
    /// <summary>
    /// Devuelve los valores de FinMasTardio y ComienzoMasTemprano de todas las tareas del proyecto a su valor original
    /// </summary>
    private void ResetearTareas()
    {
        foreach (var tarea in _tareas.Where(tarea => tarea.Estado != EstadoTarea.Completado))
        {
            tarea.FinMasTardio = int.MaxValue/2;
            tarea.ComienzoMasTemprano = -1;
        }
    }
}