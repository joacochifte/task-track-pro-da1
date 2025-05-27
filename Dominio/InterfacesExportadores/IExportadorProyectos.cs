namespace Dominio.InterfacesExportadores;

public interface IExportadorProyectos
{
    string Exportar(List<Proyecto> proyectos);
}