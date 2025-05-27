using System.Text.Json;
using Dominio.InterfacesExportadores;

namespace Dominio;

public class ExportadorProyectosJSON : IExportadorProyectos
{
    public string Exportar(List<Proyecto> proyectos)
    {
        if (proyectos.Count == 0) return "[]";
        return "";
    }
}