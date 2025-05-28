using Aplicacion;
using Dominio;

namespace Gestores.Interfaces;

public interface IGestorProyectos
{
    public void AgregarProyecto(Proyecto p, Usuario usuarioQueIntentaAgregar);
    
    public void EliminarProyecto(Proyecto p, Usuario usuarioQueIntentaAgregar);

    public void ModificarFechaInicio(Proyecto p, DateTime nuevaFecha, Usuario usuarioQueIntentaModificar);

    public void ModificarDescripcion(Proyecto p, string nuevaDescripcion, Usuario usuarioQueIntentaModificar);

    public void AsignarUsuarioAProyecto(UsuarioDTO usuario, ProyectoDTO proyecto, UsuarioVerificarPermisosDTO usuarioQueIntentaModificar);

    public void EliminarUsuarioDeProyecto(Usuario usuarioAEliminar, Proyecto proyecto,
        Usuario usuarioQueIntentaEliminar);

    public void ModificarAdministradorDeProyecto(int proyectoId, UsuarioDTO nuevoAdministradorDeProyectoDTO,
        UsuarioVerificarPermisosDTO administradorDeSistemaDTO);

    public bool EsAdminDeAlgunProyecto(UsuarioVerificarPermisosDTO usuarioDTO);

    public ProyectoDTO ObtenerProyectoDTOPorId(int id);

    public List<ProyectoResumenDTO> ObtenerProyectosVisibles(UsuarioVerificarPermisosDTO usuario);

    public bool ObtenerDisponibilidadRecurso(Recurso recurso, DateTime fechaInicio, DateTime fechaFin);

    public DateTime EncontrarFechaDisponible(Recurso recurso, int cantidadNecesaria, int duracionEnHoras);
}