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
    
    public List<RecursoDTO> RecursosSinCantidades(TareaAsignadosDTO tareaDto)
    {
        return _gestorTareas.RecursosSinCantidades(tareaDto);
    }

    public void BloquearTarea(TareaDTO tareaDto)
    {
        _gestorTareas.BloquearTarea(tareaDto);
    }
    
    public void EstablecerTareaPendiente(TareaDTO tareaDto)
    {
        _gestorTareas.EstablecerTareaPendiente(tareaDto);
    }
    
    public void CompletarTarea(TareaDTO tareaDto)
    {
        _gestorTareas.CompletarTarea(tareaDto);
    }
    
    public void AgregarDependencia(TareaDTO tareaDto, DependenciaDTO dependenciaDto)
    {
        _gestorTareas.AgregarDependencia(tareaDto, dependenciaDto);
    }
    
    public void EliminarDependencia(TareaDTO tareaDto, int dependenciaId)
    {
        _gestorTareas.EliminarDependencia(tareaDto, dependenciaId);
    }

    public void ModificarDuracionDeTarea(TareaDTO tareaDto, int duracion)
    {
        _gestorTareas.ModificarDuracion(tareaDto, duracion);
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
    public void ModificarFechaInicioDeTarea(TareaDTO tareaDto, DateTime nuevaFecha)
    {
        _gestorTareas.ModificarFechaInicio(tareaDto, nuevaFecha);
    }

    
}