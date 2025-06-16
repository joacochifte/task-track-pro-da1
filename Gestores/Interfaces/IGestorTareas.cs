using DTO;

namespace Gestores.Interfaces;

public interface IGestorTareas
{
    public List<RecursoDTO> RecursosSinCantidades(TareaAsignadosDTO tareaDTO);

    public void BloquearTarea(TareaDTO tareaDTO);

    public void EstablecerTareaPendiente(TareaDTO tareaDTO);

    public void CompletarTarea(TareaDTO tareaDTO);

    public void AgregarDependencia(TareaDTO tareaDTO, DependenciaDTO dependenciaDTO);

    public void EliminarDependencia(TareaDTO tareaDTO, int dependenciaId);
    void ModificarDuracion(TareaDTO tareaDto, int duracionEnHoras);
    void MarcarTareaComoAtrasada(TareaDTO tareaDto);
    void MarcarTareaComoNoAtrasada(TareaDTO tareaDto);
    public int UsoTotalDeRecurso(TareaDTO tareaDto, RecursoDTO recursoDto);
    public List<RecursoDTO> RecursosUsadosPorTarea(TareaDTO tareaDto);
    public void EliminarTarea(int idTarea, ProyectoDTO proyectoDto,
        UsuarioVerificarPermisosDTO usuarioQueIntentaEliminar);

    public void ModificarFechaInicio(TareaDTO tarea, DateTime nuevaFecha);
}