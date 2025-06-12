using DTO;
using Gestores.Interfaces;

namespace Controllers;

public class ControllerGestorTareas
{
    private readonly IGestorTareas _gestorTareas;
    
    public ControllerGestorTareas(IGestorTareas gestor)
    {
        _gestorTareas = gestor;
    }
    
    public List<RecursoDTO> RecursosSinCantidades(TareaAsignadosDTO tareaDTO)
    {
        return _gestorTareas.RecursosSinCantidades(tareaDTO);
    }

    public void BloquearTarea(TareaDTO tareaDTO)
    {
        _gestorTareas.BloquearTarea(tareaDTO);
    }
    
    public void EstablecerTareaPendiente(TareaDTO tareaDTO)
    {
        _gestorTareas.EstablecerTareaPendiente(tareaDTO);
    }
    
    public void CompletarTarea(TareaDTO tareaDTO)
    {
        _gestorTareas.CompletarTarea(tareaDTO);
    }
    
    public void AgregarDependencia(TareaDTO tareaDTO, DependenciaDTO dependenciaDTO)
    {
        _gestorTareas.AgregarDependencia(tareaDTO, dependenciaDTO);
    }
    
    public void EliminarDependencia(TareaDTO tareaDTO, int dependenciaId)
    {
        _gestorTareas.EliminarDependencia(tareaDTO, dependenciaId);
    }

    public void ModificarDuracionDeTarea(TareaDTO tareaDTO, int duracion)
    {
        _gestorTareas.ModificarDuracion(tareaDTO, duracion);
    }
    
    public void MarcarTareaComoAtrasada(TareaDTO tareaDto)
    {
        _gestorTareas.MarcarTareaComoAtrasada(tareaDto);
    }

    public void MarcarTareaComoNoAtrasada(TareaDTO tareaDto)
    {
        _gestorTareas.MarcarTareaComoNoAtrasada(tareaDto);
    }

    public int UsoTotalDeRecurso(TareaDTO tareDto, RecursoDTO recursoDto)
    {
        return _gestorTareas.UsoTotalDeRecurso(tareDto, recursoDto);
    }

    public List<RecursoDTO> RecursosUsadosPorTarea(TareaDTO tareaDto)
    {
        return _gestorTareas.RecursosUsadosPorTarea(tareaDto);
    }

    public void EliminarTarea(int idTarea, ProyectoDTO proyectoDto,
        UsuarioVerificarPermisosDTO usuarioQueIntentaEliminar)
    {
        _gestorTareas.EliminarTarea(idTarea, proyectoDto, usuarioQueIntentaEliminar);
    }
}