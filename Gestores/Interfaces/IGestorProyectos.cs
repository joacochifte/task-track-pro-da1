using Dominio;
using DateTime = System.DateTime;

using DTO;
using Dominio.InterfacesExportadores;

namespace Gestores.Interfaces;

public interface IGestorProyectos
{
    public void AgregarProyecto(string nombre, string descripcion, DateTime fechaInicio, UsuarioDTO adminDTO,
        UsuarioVerificarPermisosDTO usuarioQueIntentaAgregarDTO);
    public void AgregarProyecto(ProyectoDTO proyectoDto, UsuarioVerificarPermisosDTO usuarioQueIntentaAgregarDTO);
    
    public void EliminarProyecto(int proyectoId, UsuarioVerificarPermisosDTO usuarioQueIntentaEliminarDTO);

    public void ModificarFechaInicio(int proyectoId, DateTime nuevaFecha, UsuarioVerificarPermisosDTO usuarioQueIntentaModificarDTO);

    public void ModificarDescripcion(int proyectoId, string nuevaDescripcion, UsuarioVerificarPermisosDTO usuarioQueIntentaModificarDTO);

    public void AsignarUsuarioAProyecto(UsuarioDTO usuario, int proyectoId, UsuarioVerificarPermisosDTO usuarioQueIntentaAsignarDTO);

    public void EliminarUsuarioDeProyecto(UsuarioDTO usuarioAEliminarDTO, int proyectoId,
        UsuarioVerificarPermisosDTO usuarioQueIntentaEliminarDTO);

    public void ModificarAdministradorDeProyecto(int proyectoId, UsuarioDTO nuevoAdministradorDeProyectoDTO,
        UsuarioVerificarPermisosDTO administradorDeSistemaDTO);

    public bool EsAdminDeAlgunProyecto(UsuarioVerificarPermisosDTO usuarioDTO);

    public ProyectoDTO ObtenerProyectoDTOPorId(int id);

    public List<ProyectoResumenDTO> ObtenerProyectosVisibles(UsuarioVerificarPermisosDTO usuarioDTO);

    public bool ObtenerDisponibilidadRecurso(RecursoCantidadDisponibleDTO recursoDTO, DateTime fechaInicio, DateTime fechaFin, int cantidad);

    public DateTime EncontrarFechaDisponible(RecursoCantidadDisponibleDTO recursoDTO, int cantidadNecesaria, int duracionEnHoras);

    public void AgregarTareaAProyecto(ProyectoDTO proyectoDto, TareaDTO tareaDto,
        UsuarioVerificarPermisosDTO usuarioVerificarPermisosDto);

    public List<TareaDTO> TareasNoCompletadas(ProyectoDTO proyectoDto);

    public TareaDTO ObtenerTareaPorId(int tareaId, ProyectoDTO proyectoDTO);

    public List<TareaIdTituloDTO> TareasDisponiblesParaAsignar(TareaDTO tareaDTO, ProyectoDTO proyectoDTO);

    public void AsignarMiembroATarea(UsuarioDTO usuarioDTO, int tareaId,
        UsuarioVerificarPermisosDTO usuarioQueIntentaAsignarDTO, ProyectoDTO proyectoDTO);

    public void AsignarRecursoATarea(UsuarioVerificarPermisosDTO usuarioQueIntentaDTO, int tareaId,
        RecursoDTO recursoDTO, int cantidad, ProyectoDTO proyectoDTO);

    public void EliminarAsignacionDeTarea(UsuarioDTO miembroDeProyectoDTO, int tareaId,
        UsuarioVerificarPermisosDTO usuarioQueIntentaDesasignarDTO,
        ProyectoDTO proyectoDTO);

    public void DesasignarRecursoDeTarea(UsuarioVerificarPermisosDTO usuarioQueIntentaDesasignarDTO, int tareaId,
        RecursoDTO recursoDTO, ProyectoDTO proyectoDTO);

    public void EliminarTarea(int tareaId, UsuarioVerificarPermisosDTO usuarioQueIntentaEliminarDTO,
        ProyectoDTO proyectoDTO);
    
    // TODO: Estos métodos cambiarlos por DTOs
    public bool ObtenerDisponibilidadRecurso(Recurso recurso, DateTime fechaInicio, DateTime fechaFin, int cantidad);

    public DateTime EncontrarFechaDisponible(Recurso recurso, int cantidadNecesaria, int duracionEnHoras);

    public void ModificarLiderDeProyecto(ProyectoDTO proyectoDTO, UsuarioDTO nuevoLiderDTO,
        UsuarioVerificarPermisosDTO usuarioQueIntentaModificar);
    public List<Proyecto> ProyectosLideradosPor(Usuario usuario);
    public string ExportarProyectosLideradosPor(Usuario usuario, IExportadorProyectos exportador);
    public Dictionary<DateTime, int> DisponibilidadRecursoPorFechas(Recurso recurso, DateTime fechaInicio,
        DateTime fechaFin);

    void EliminarLiderDeProyecto(ProyectoDTO proyecto, UsuarioVerificarPermisosDTO usuarioQueIntentaAsignar);
}