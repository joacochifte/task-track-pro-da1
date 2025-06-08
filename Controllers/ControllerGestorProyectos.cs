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
    
    public void AgregarProyecto(string nombre, string descripcion, DateTime fechaInicio, UsuarioDTO adminDTO,
        UsuarioVerificarPermisosDTO usuarioQueIntentaAgregarDTO)
    {
        _gestorProyectos.AgregarProyecto(nombre, descripcion, fechaInicio, adminDTO, usuarioQueIntentaAgregarDTO);
    }
    
    public void AgregarProyecto(ProyectoDTO proyecto, UsuarioVerificarPermisosDTO usuarioQueIntentaAgregarDTO)
    {
        _gestorProyectos.AgregarProyecto(proyecto, usuarioQueIntentaAgregarDTO);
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
    
    public ProyectoDTO ObtenerProyectoPorId(int id)
    {
        return _gestorProyectos.ObtenerProyectoDTOPorId(id);
    }
    
    public List<ProyectoResumenDTO> ObtenerProyectosVisibles(UsuarioVerificarPermisosDTO usuario)
    {
        return _gestorProyectos.ObtenerProyectosVisibles(usuario);
    }
        
    public bool ObtenerDisponibilidadRecurso(RecursoCantidadDisponibleDTO recurso, DateTime fechaInicio, DateTime fechaFin, int cantidad)
    {
        return _gestorProyectos.ObtenerDisponibilidadRecurso(recurso,  fechaInicio, fechaFin, cantidad);
    }
    
    public DateTime EncontrarFechaDisponible(RecursoCantidadDisponibleDTO recurso, int cantidadNecesaria, int duracionEnHoras)
    {
        return _gestorProyectos.EncontrarFechaDisponible(recurso,  cantidadNecesaria, duracionEnHoras);
    }

    public void AgregarTareaAProyecto(ProyectoDTO proyectoDto, TareaDTO tareaDto, UsuarioVerificarPermisosDTO usuarioQueIntentaAgregarDto)
    {
        _gestorProyectos.AgregarTareaAProyecto(proyectoDto, tareaDto, usuarioQueIntentaAgregarDto);
    }

    public List<TareaDTO> TareasNoCompletadas(ProyectoDTO proyectoDto)
    {
        return _gestorProyectos.TareasNoCompletadas(proyectoDto);
    }
    
    public TareaDTO ObtenerTareaPorId(int tareaId, ProyectoDTO proyectoDto)
    {
        return _gestorProyectos.ObtenerTareaPorId(tareaId, proyectoDto);
    }
    
    public List<TareaIdTituloDTO> TareasDisponiblesParaAsignar(TareaDTO tareaDTO, ProyectoDTO proyectoDTO)
    {
        return _gestorProyectos.TareasDisponiblesParaAsignar(tareaDTO, proyectoDTO);
    }
    
    public void AsignarMiembroATarea(UsuarioDTO usuarioDTO, int tareaId,
        UsuarioVerificarPermisosDTO usuarioQueIntentaAsignarDTO, ProyectoDTO proyectoDTO)
    {
        _gestorProyectos.AsignarMiembroATarea(usuarioDTO, tareaId, usuarioQueIntentaAsignarDTO, proyectoDTO);
    }
    
    public void AsignarRecursoATarea(UsuarioVerificarPermisosDTO usuarioQueIntentaDTO, int tareaId,
        RecursoDTO recursoDTO, int cantidad, ProyectoDTO proyectoDTO)
    {
        _gestorProyectos.AsignarRecursoATarea(usuarioQueIntentaDTO, tareaId, recursoDTO, cantidad, proyectoDTO);
    }
    
    public void EliminarAsignacionDeTarea(UsuarioDTO usuarioDTO, int tareaId,
        UsuarioVerificarPermisosDTO usuarioQueIntentaDesasignarDTO, ProyectoDTO proyectoDTO)
    {
        _gestorProyectos.EliminarAsignacionDeTarea(usuarioDTO, tareaId, usuarioQueIntentaDesasignarDTO, proyectoDTO);
    }
    
    public void DesasignarRecursoDeTarea(UsuarioVerificarPermisosDTO usuarioQueIntentaDesasignarDTO, int tareaId,
        RecursoDTO recursoDTO, ProyectoDTO proyectoDTO)
    {
        _gestorProyectos.DesasignarRecursoDeTarea(usuarioQueIntentaDesasignarDTO, tareaId, recursoDTO, proyectoDTO);
    }
    
    public void EliminarTarea(int tareaId, UsuarioVerificarPermisosDTO usuarioQueIntentaEliminarDTO,
        ProyectoDTO proyectoDTO)
    {
        _gestorProyectos.EliminarTarea(tareaId, usuarioQueIntentaEliminarDTO, proyectoDTO);
    }

    public string ExportarProyectosLideradosPor(UsuarioDTO usuario, string tipoExportacion)
    {
        return _gestorProyectos.ExportarProyectosLideradosPor(usuario, tipoExportacion);
    }

    public void ModificarLiderDeProyecto(ProyectoDTO proyectoDTO, UsuarioDTO? nuevoLiderDTO,
        UsuarioVerificarPermisosDTO UsuarioQueRealizaAccion)
    {
        _gestorProyectos.ModificarLiderDeProyecto(proyectoDTO, nuevoLiderDTO, UsuarioQueRealizaAccion);
    }
    
    public void EliminarLiderDeProyecto(ProyectoDTO proyecto, UsuarioVerificarPermisosDTO usuarioQueIntentaAsignar)
    {
        _gestorProyectos.EliminarLiderDeProyecto(proyecto, usuarioQueIntentaAsignar);
    }
    
    public HashSet<RecursoCantidadDisponibleDTO> RecursosUsadosPorProyecto(ProyectoDTO proyectoDto)
    {
        return _gestorProyectos.RecursosUsadosPorProyecto(proyectoDto);
    }
    
    public Dictionary<DateTime, int> DisponibilidadRecursoPorFechas(RecursoCantidadDisponibleDTO recursoDto, DateTime fechaInicio,
        DateTime fechaFin)
    {
        return _gestorProyectos.DisponibilidadRecursoPorFechas(recursoDto, fechaInicio, fechaFin);
    }

    
}