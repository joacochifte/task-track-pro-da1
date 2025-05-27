using Dominio;

namespace Gestores.Interfaces;

public interface IExportadorProyectos
{
    string Exportar(List<Proyecto> proyectos);
}