using DTO;

namespace Gestores.Interfaces;

public interface IGestorTareas
{
    public List<RecursoResumenDTO> RecursosSinCantidades(TareaAsignadosDTO tareaDTO);

    public void BloquearTarea(TareaDTO tareaDTO);

    public void EstablecerTareaPendiente(TareaDTO tareaDTO);

    public void CompletarTarea(TareaDTO tareaDTO);

    public void AgregarDependencia(TareaDTO tareaDTO, DependenciaDTO dependenciaDTO);

    public void EliminarDependencia(TareaDTO tareaDTO, int dependenciaId);
}