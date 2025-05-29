using System.Text.Json;
using Dominio.InterfacesExportadores;

namespace Dominio;

public class ExportadorProyectosJSON : IExportadorProyectos
{
    public string Exportar(List<Proyecto> proyectos)
    {
        if (proyectos.Count == 0) return "[]";
        var exportables = proyectos
            .OrderBy(p => p.FechaInicio) 
            .Select(p => new
            {
                Nombre = p.Nombre,
                FechaInicio = p.FechaInicio.ToString("dd/MM/yyyy"),
                Tareas = Array.Empty<object>()
            });
        var opciones = new JsonSerializerOptions { WriteIndented = true };
        return JsonSerializer.Serialize(exportables, opciones);
    }
}