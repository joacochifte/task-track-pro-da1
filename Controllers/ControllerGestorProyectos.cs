using DTO;
using Gestores.Interfaces;
namespace Controllers;

public class ControllerGestorProyectos
{
    private readonly IGestorProyectos _gestorProyectos;

    public ControllerGestorProyectos(IGestorProyectos gestorProyectos)
    {
        _gestorProyectos = gestorProyectos;
    }
    
    public void AgregarProyecto(int proyectoId, UsuarioVerificarPermisosDTO usuarioQueIntentaAgregarDTO)
    {
        _gestorProyectos.AgregarProyecto(proyectoId, usuarioQueIntentaAgregarDTO);
    }
    
    public void EliminarProyecto(int proyectoId, UsuarioVerificarPermisosDTO usuarioQueIntentaAgregarDTO)
    {
        _gestorProyectos.EliminarProyecto(proyectoId, usuarioQueIntentaAgregarDTO);
    }

    public void ModificarFechaInicio(int proyectoId, DateTime nuevaFecha,
        UsuarioVerificarPermisosDTO usuarioQueIntentaModificarDTO)
    {
        _gestorProyectos.ModificarFechaInicio(proyectoId, nuevaFecha, usuarioQueIntentaModificarDTO);
    }
    
    public void ModificarDescripcion(int proyectoId, string nuevaDescripcion,
        UsuarioVerificarPermisosDTO usuarioQueIntentaModificarDTO)
    {
        _gestorProyectos.ModificarDescripcion(proyectoId, nuevaDescripcion, usuarioQueIntentaModificarDTO);
    }
    
    public void AsignarUsuarioAProyecto(UsuarioDTO usuarioAAsignar, int proyectoId, UsuarioVerificarPermisosDTO usuarioQueIntentaAsignar)
    {
        _gestorProyectos.AsignarUsuarioAProyecto(usuarioAAsignar,  proyectoId, usuarioQueIntentaAsignar);
    }
        
    public void EliminarUsuarioDeProyecto(UsuarioDTO usuarioAEliminar, int proyectoId, UsuarioVerificarPermisosDTO usuarioQueIntentaEliminar)
    {
        _gestorProyectos.EliminarUsuarioDeProyecto(usuarioAEliminar,  proyectoId, usuarioQueIntentaEliminar);
    }
    
    public void ModificarAdministradorDeProyecto(int proyectoId, UsuarioDTO nuevoAdministradorDeProyecto, UsuarioVerificarPermisosDTO administradorDeSistema)
    {
        _gestorProyectos.ModificarAdministradorDeProyecto(proyectoId,  nuevoAdministradorDeProyecto, administradorDeSistema);
    }
    
    public bool EsAdminDeAlgunProyecto(UsuarioVerificarPermisosDTO usuario)
    {
        return _gestorProyectos.EsAdminDeAlgunProyecto(usuario);
    }
    
    public ProyectoDTO ObtenerProyectoDTOPorId(int id)
    {
        return _gestorProyectos.ObtenerProyectoDTOPorId(id);
    }
    
    public List<ProyectoResumenDTO> ObtenerProyectosVisibles(UsuarioVerificarPermisosDTO usuario)
    {
        return _gestorProyectos.ObtenerProyectosVisibles(usuario);
    }
        
    public bool ObtenerDisponibilidadRecurso(RecursoCantidadDisponibleDTO recurso, DateTime fechaInicio, DateTime fechaFin)
    {
        return _gestorProyectos.ObtenerDisponibilidadRecurso(recurso,  fechaInicio, fechaFin);
    }
    
    public DateTime EncontrarFechaDisponible(RecursoCantidadDisponibleDTO recurso, int cantidadNecesaria, int duracionEnHoras)
    {
        return _gestorProyectos.EncontrarFechaDisponible(recurso,  cantidadNecesaria, duracionEnHoras);
    }
}