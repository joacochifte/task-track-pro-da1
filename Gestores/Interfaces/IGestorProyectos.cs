using Dominio;
using Dominio.InterfacesExportadores;

namespace Gestores.Interfaces;

public interface IGestorProyectos
{
    public void AgregarProyecto(Proyecto p, Usuario usuarioQueIntentaAgregar);
    
    public void EliminarProyecto(Proyecto p, Usuario usuarioQueIntentaAgregar);

    public void ModificarFechaInicio(Proyecto p, DateTime nuevaFecha, Usuario usuarioQueIntentaModificar);

    public void ModificarDescripcion(Proyecto p, string nuevaDescripcion, Usuario usuarioQueIntentaModificar);

    public void AsignarUsuarioAProyecto(Usuario usuario, Proyecto proyecto, Usuario usuarioQueIntentaModificar);

    public void EliminarUsuarioDeProyecto(Usuario usuarioAEliminar, Proyecto proyecto,
        Usuario usuarioQueIntentaEliminar);

    public void ModificarAdministradorDeProyecto(Proyecto proyecto, Usuario nuevoAdministradorDeProyecto,
        Usuario administradorDeSistema);

    public bool EsAdminDeAlgunProyecto(Usuario usuario);

    public Proyecto ObtenerProyectoPorId(int id);

    public List<Proyecto> ObtenerProyectosVisibles(Usuario usuario);

    public bool ObtenerDisponibilidadRecurso(Recurso recurso, DateTime fechaInicio, DateTime fechaFin, int cantidad);

    public DateTime EncontrarFechaDisponible(Recurso recurso, int cantidadNecesaria, int duracionEnHoras);
    void ModificarLiderDeProyecto(Proyecto proyecto, Usuario nuevoLider, Usuario usuarioLogueado);
    public List<Proyecto> ProyectosLideradosPor(Usuario usuario);
    public string ExportarProyectosLideradosPor(Usuario usuario, IExportadorProyectos exportador);
    public Dictionary<DateTime, int> DisponibilidadRecursoPorFechas(Recurso recurso, DateTime fechaInicio,
        DateTime fechaFin);
}