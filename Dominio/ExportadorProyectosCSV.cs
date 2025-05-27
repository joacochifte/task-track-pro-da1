using System.Text;
using Dominio.InterfacesExportadores;

namespace Dominio;

public class ExportadorProyectosCSV : IExportadorProyectos
{
    public string Exportar(List<Proyecto> proyectos)
    {
        if (proyectos.Count < 1)
        {
            return "";
        }
        else
        {
            return "";
        }
    }
}