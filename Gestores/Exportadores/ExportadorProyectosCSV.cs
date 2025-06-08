using System.Text;
using Dominio;
using Dominio.InterfacesExportadores;


namespace Gestores.Exportadores;

public class ExportadorProyectosCSV : IExportadorProyectos
{
    public string Exportar(List<Proyecto> proyectos)
    {
        if (proyectos.Count < 1)
        {
            return "";
        }
        var constructor = new StringBuilder();

        foreach (var proyecto in proyectos.OrderBy(p => p.FechaInicio))
        {
            constructor.AppendLine($"{proyecto.Nombre},{proyecto.FechaInicio:dd/MM/yyyy}");

            foreach (var tarea in proyecto.Tareas.OrderByDescending(t => t.Titulo))
            {
                var enCaminoCritico = proyecto.CaminoCritico().Contains(tarea) ? "S" : "N";
                constructor.AppendLine($"{tarea.Titulo},{tarea.FechaInicio:dd/MM/yyyy},{enCaminoCritico}");

                foreach (var recurso in tarea.RecursosSinCantidades())
                {
                    var cantidad = tarea.UsoTotalDeRecurso(recurso);
                    constructor.AppendLine($"{cantidad} {recurso.Nombre}");
                }
            }
        }
        return constructor.ToString().Replace("\r", "").TrimEnd();
    }
}