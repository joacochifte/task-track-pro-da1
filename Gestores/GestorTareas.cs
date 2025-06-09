using AutoMapper;
using DataAccess.InterfacesRepositorios;
using Dominio;
using DTO;
using Gestores.Interfaces;

namespace Gestores;

public class GestorTareas : IGestorTareas
{
    private readonly Mapper _mapper;
    private readonly IRepositorio<Proyecto> _repositorio;
    public GestorTareas()
    {
        
    }

    public GestorTareas(IRepositorio<Proyecto> repo, Mapper mapper)
    {
        _repositorio = repo;
        _mapper = mapper;
    }
    
    public List<RecursoDTO> RecursosSinCantidades(TareaAsignadosDTO tareaDTO)
    {
        Tarea tarea = _mapper.MapTareaAsignados(tareaDTO);
        List<Recurso> recursos = RecursosSinCantidades(tarea);
        return _mapper.Map<List<RecursoDTO>>(recursos);
    }
    
    public List<Recurso> RecursosSinCantidades(Tarea tarea)
    {
        return tarea.RecursosSinCantidades();
    }

    public void BloquearTarea(TareaDTO tareaDTO)
    {
        var proyecto = _repositorio.ObtenerPorId(tareaDTO.IdProyecto);
        var tarea = proyecto.ObtenerTareaPorId(tareaDTO.Id);

        tarea.BloquearTarea();

        proyecto.CaminoCritico();
        _repositorio.Actualizar(proyecto);
    }
    
    public void BloquearTarea(Tarea tarea)
    {
        tarea.BloquearTarea();
    }
    
    public void EstablecerTareaPendiente(TareaDTO tareaDto)
    {
        var proyecto = _repositorio.ObtenerPorId(tareaDto.IdProyecto);
        var tarea = proyecto.ObtenerTareaPorId(tareaDto.Id);

        tarea.EstablecerTareaPendiente();

        proyecto.CaminoCritico();
        _repositorio.Actualizar(proyecto);
    }
        
    public void EstablecerTareaPendiente(Tarea tarea)
    {
        tarea.EstablecerTareaPendiente();
    }
    
    public void CompletarTarea(TareaDTO tareaDTO)
    {
        var proyecto = _repositorio.ObtenerPorId(tareaDTO.IdProyecto);
        var tarea = proyecto.ObtenerTareaPorId(tareaDTO.Id);

        tarea.CompletarTarea();

        proyecto.CaminoCritico();
        _repositorio.Actualizar(proyecto);
    }
    
    public void CompletarTarea(Tarea tarea)
    {
        tarea.CompletarTarea();
    }

    public void AgregarDependencia(TareaDTO tareaDTO, DependenciaDTO dependenciaDTO)
    {
        var proyecto = _repositorio.ObtenerPorId(tareaDTO.IdProyecto);
        var tarea = proyecto.ObtenerTareaPorId(tareaDTO.Id);
        var tareaPredecesoraId = dependenciaDTO.Tarea.Id;
        var tareaPredecesora = proyecto.ObtenerTareaPorId(tareaPredecesoraId);
        Dependencia dependencia = new()
        {
            Tarea = tareaPredecesora,
            Tipo = dependenciaDTO.Tipo
        };
        tarea.AgregarDependencia(dependencia);
        _repositorio.Guardar();
    }
        
    public void AgregarDependencia(Tarea tarea, Dependencia dependencia)
    {
        tarea.AgregarDependencia(dependencia);
    }

    public void EliminarDependencia(TareaDTO tareaDTO, int dependenciaId)
    {
        var proyecto = _repositorio.ObtenerPorId(tareaDTO.IdProyecto);
        var tarea = proyecto.ObtenerTareaPorId(tareaDTO.Id);
        tarea.EliminarDependencia(dependenciaId);
        _repositorio.Guardar();
    }
        
    public void EliminarDependencia(Tarea tarea, int dependenciaId)
    {
        tarea.EliminarDependencia(dependenciaId);
    }

    public void ModificarDuracion(TareaDTO tareaDTO, int duracion)
    {
        var proyecto = _repositorio.ObtenerPorId(tareaDTO.IdProyecto);
        var tarea = proyecto.ObtenerTareaPorId(tareaDTO.Id);
        tarea.Duracion = duracion;

        _repositorio.Actualizar(proyecto); 
    }

    public void MarcarTareaComoAtrasada(TareaDTO tareaDTO)
    {
        var proyecto = _repositorio.ObtenerPorId(tareaDTO.IdProyecto);
        var tarea = proyecto.ObtenerTareaPorId(tareaDTO.Id);
        tarea.Atrasada = true;
        _repositorio.Actualizar(proyecto); 
    }

    public void MarcarTareaComoNoAtrasada(TareaDTO tareaDTO)
    {
        var proyecto = _repositorio.ObtenerPorId(tareaDTO.IdProyecto);
        var tarea = proyecto.ObtenerTareaPorId(tareaDTO.Id);
        tarea.Atrasada = false;
        _repositorio.Actualizar(proyecto); 
    }

    public int UsoTotalDeRecurso(TareaDTO tareaDto, RecursoDTO recursoDto)
    {
        var proyecto = _repositorio.ObtenerPorId(tareaDto.IdProyecto);
        var tarea = proyecto.ObtenerTareaPorId(tareaDto.Id);
        var recurso = _mapper.MapRecurso(recursoDto);
        return tarea.UsoTotalDeRecurso(recurso);
    }

    public List<RecursoDTO> RecursosUsadosPorTarea(TareaDTO tareaDto)
    {
        var proyecto = _repositorio.ObtenerPorId(tareaDto.IdProyecto);
        var tarea = proyecto.ObtenerTareaPorId(tareaDto.Id);
        var recursosUsadosPorTarea = tarea.RecursosUsadosPorTarea();
        var recursosDtoUsadosPorTarea = _mapper.Map<List<RecursoDTO>>(recursosUsadosPorTarea);

        return recursosDtoUsadosPorTarea;
    }
}