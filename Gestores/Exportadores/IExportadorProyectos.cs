using Dominio;

namespace Gestores.Exportadores;

public interface IExportadorProyectos
{
    string Exportar(List<Proyecto> proyectos);
}