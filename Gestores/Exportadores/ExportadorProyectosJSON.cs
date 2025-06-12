using System.Text.Json;
using Dominio;
using Dominio.InterfacesExportadores;


namespace Gestores.Exportadores;

public class ExportadorProyectosJSON : IExportadorProyectos
{
    public string Exportar(List<Proyecto> proyectos)
    {
        if (proyectos.Count == 0) return "[]";
        var exportables = proyectos
            .OrderBy(p => p.FechaInicio) 
            .Select(p => 
            {
                var caminoCritico = p.CaminoCritico();
                return new
                {
                    Nombre = p.Nombre,
                    FechaInicio = p.FechaInicio.ToString("dd/MM/yyyy"),
                    Tareas = p.Tareas
                        .OrderByDescending(t => t.Titulo)
                        .Select(t => new
                        {
                            Titulo = t.Titulo,
                            FechaInicio = t.FechaInicio.ToString("dd/MM/yyyy"),
                            Duracion = t.DuracionEnHoras,
                            EnCaminoCritico = caminoCritico.Contains(t) ? "S" : "N",
                            Recursos = t.Recursos
                                .Select(rt => new
                                {
                                    Nombre = rt.Recurso.Nombre,
                                    Cantidad = rt.Cantidad
                                })
                                .ToList()
                        })
                        .ToList()
                };
            })
            .ToList();
        
        var opciones = new JsonSerializerOptions { WriteIndented = true };
        return JsonSerializer.Serialize(exportables, opciones);
    }
}