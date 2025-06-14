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
    
    public void AgregarProyecto(string nombre, string descripcion, DateTime fechaInicio, UsuarioDTO adminDto,
        UsuarioVerificarPermisosDTO usuarioQueIntentaAgregarDto)
    {
        _gestorProyectos.AgregarProyecto(nombre, descripcion, fechaInicio, adminDto, usuarioQueIntentaAgregarDto);
    }
    
    public void AgregarProyecto(ProyectoDTO proyecto, UsuarioVerificarPermisosDTO usuarioQueIntentaAgregarDto)
    {
        _gestorProyectos.AgregarProyecto(proyecto, usuarioQueIntentaAgregarDto);
    }
    
    public void EliminarProyecto(int proyectoId, UsuarioVerificarPermisosDTO usuarioQueIntentaAgregarDto)
    {
        _gestorProyectos.EliminarProyecto(proyectoId, usuarioQueIntentaAgregarDto);
    }

    public void ModificarFechaInicio(int proyectoId, DateTime nuevaFecha,
        UsuarioVerificarPermisosDTO usuarioQueIntentaModificarDto)
    {
        _gestorProyectos.ModificarFechaInicio(proyectoId, nuevaFecha, usuarioQueIntentaModificarDto);
    }
    
    public void ModificarDescripcion(int proyectoId, string nuevaDescripcion,
        UsuarioVerificarPermisosDTO usuarioQueIntentaModificarDto)
    {
        _gestorProyectos.ModificarDescripcion(proyectoId, nuevaDescripcion, usuarioQueIntentaModificarDto);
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
    
    public List<TareaIdTituloDTO> TareasDisponiblesParaAsignar(TareaDTO tareaDto, ProyectoDTO proyectoDto)
    {
        return _gestorProyectos.TareasDisponiblesParaAsignar(tareaDto, proyectoDto);
    }
    
    public void AsignarMiembroATarea(UsuarioDTO usuarioDto, int tareaId,
        UsuarioVerificarPermisosDTO usuarioQueIntentaAsignarDto, ProyectoDTO proyectoDto)
    {
        _gestorProyectos.AsignarMiembroATarea(usuarioDto, tareaId, usuarioQueIntentaAsignarDto, proyectoDto);
    }
    
    public void AsignarRecursoATarea(UsuarioVerificarPermisosDTO usuarioQueIntentaDto, int tareaId,
        RecursoDTO recursoDto, int cantidad, ProyectoDTO proyectoDto)
    {
        _gestorProyectos.AsignarRecursoATarea(usuarioQueIntentaDto, tareaId, recursoDto, cantidad, proyectoDto);
    }
    
    public void EliminarAsignacionDeTarea(UsuarioDTO usuarioDto, int tareaId,
        UsuarioVerificarPermisosDTO usuarioQueIntentaDesasignarDto, ProyectoDTO proyectoDto)
    {
        _gestorProyectos.EliminarAsignacionDeTarea(usuarioDto, tareaId, usuarioQueIntentaDesasignarDto, proyectoDto);
    }
    
    public void DesasignarRecursoDeTarea(UsuarioVerificarPermisosDTO usuarioQueIntentaDesasignarDto, int tareaId,
        RecursoDTO recursoDto, ProyectoDTO proyectoDto)
    {
        _gestorProyectos.DesasignarRecursoDeTarea(usuarioQueIntentaDesasignarDto, tareaId, recursoDto, proyectoDto);
    }
    
    public string ExportarProyectosLideradosPor(UsuarioDTO usuario, string tipoExportacion)
    {
        return _gestorProyectos.ExportarProyectosLideradosPor(usuario, tipoExportacion);
    }

    public void ModificarLiderDeProyecto(ProyectoDTO proyectoDto, UsuarioDTO? nuevoLiderDto,
        UsuarioVerificarPermisosDTO usuarioQueRealizaAccion)
    {
        _gestorProyectos.ModificarLiderDeProyecto(proyectoDto, nuevoLiderDto, usuarioQueRealizaAccion);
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