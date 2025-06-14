using AutoMapper;
using DataAccess.InterfacesRepositorios;
using Dominio;
using Dominio.Excepciones;
using DTO;
using Gestores.Interfaces;

namespace Gestores;

public class GestorTareas : IGestorTareas
{
    private readonly Mapper _mapper;
    private readonly IRepositorioTareas _repositorio;
    public GestorTareas() { }
    public GestorTareas(IRepositorioTareas repo, Mapper mapper)
    {
        _repositorio = repo;
        _mapper = mapper;
    }
    
    public List<RecursoDTO> RecursosSinCantidades(TareaAsignadosDTO tareaDto)
    {
        Tarea tarea = _mapper.MapTareaAsignados(tareaDto);
        List<Recurso> recursos = RecursosSinCantidades(tarea);
        return _mapper.Map<List<RecursoDTO>>(recursos);
    }
    
    public List<Recurso> RecursosSinCantidades(Tarea tarea)
    {
        return tarea.RecursosSinCantidades();
    }

    public void BloquearTarea(TareaDTO tareaDto)
    {
        var tarea = _mapper.MapTarea(tareaDto);

        tarea.BloquearTarea();

        _repositorio.Guardar();
    }
    
    public void BloquearTarea(Tarea tarea)
    {
        tarea.BloquearTarea();
    }
    
    public void EstablecerTareaPendiente(TareaDTO tareaDto)
    {
        var tarea = _mapper.MapTarea(tareaDto);

        tarea.EstablecerTareaPendiente();

        _repositorio.Guardar();
    }
        
    public void EstablecerTareaPendiente(Tarea tarea)
    {
        tarea.EstablecerTareaPendiente();
    }
    
    public void CompletarTarea(TareaDTO tareaDto)
    {
        var tarea = _mapper.MapTarea(tareaDto);

        tarea.CompletarTarea();

        _repositorio.Guardar();
    }
    
    public void CompletarTarea(Tarea tarea)
    {
        tarea.CompletarTarea();
    }

    public void AgregarDependencia(TareaDTO tareaDto, DependenciaDTO dependenciaDto)
    {
        var tarea = _mapper.MapTarea(tareaDto);
        var tareaPredecesoraDto = dependenciaDto.Tarea;
        var tareaPredecesora = _mapper.MapTarea(tareaPredecesoraDto);
        Dependencia dependencia = new()
        {
            Tarea = tareaPredecesora,
            Tipo = dependenciaDto.Tipo
        };
        AgregarDependencia(tarea, dependencia);
    }
        
    public void AgregarDependencia(Tarea tarea, Dependencia dependencia)
    {
        tarea.AgregarDependencia(dependencia);
        _repositorio.Guardar();
    }

    public void EliminarDependencia(TareaDTO tareaDto, int dependenciaId)
    {
        var tarea = _mapper.MapTarea(tareaDto);
        var dependencia = tarea.Dependencias.Single(d => d.Tarea.Id == dependenciaId);
        var sucesor = dependencia.Tarea.Sucesores.Single(d => d.Tarea.Id == tarea.Id);
        _repositorio.EliminarRelacionDependencia(dependencia);
        _repositorio.EliminarRelacionSucesor(sucesor);
        _repositorio.Guardar();
        tarea.RecalcularCaminoCriticoDeProyecto();
    }
        
    public void ModificarDuracion(TareaDTO tareaDto, int duracion)
    {
        var tarea = _mapper.MapTarea(tareaDto);
        tarea.DuracionEnHoras = duracion;

        _repositorio.Guardar(); 
    }

    public void MarcarTareaComoAtrasada(TareaDTO tareaDto)
    {
        var tarea = _mapper.MapTarea(tareaDto);
        tarea.Atrasada = true;
        _repositorio.Guardar();
    }

    public void MarcarTareaComoNoAtrasada(TareaDTO tareaDto)
    {
        var tarea = _mapper.MapTarea(tareaDto);
        tarea.Atrasada = false;
        _repositorio.Guardar();
    }

    public int UsoTotalDeRecurso(TareaDTO tareaDto, RecursoDTO recursoDto)
    {
        var tarea = _mapper.MapTarea(tareaDto);
        var recurso = _mapper.MapRecurso(recursoDto);
        return tarea.UsoTotalDeRecurso(recurso);
    }

    public List<RecursoDTO> RecursosUsadosPorTarea(TareaDTO tareaDto)
    {
        var tarea = _mapper.MapTarea(tareaDto);
        var recursosUsadosPorTarea = tarea.RecursosUsadosPorTarea();
        var recursosDtoUsadosPorTarea = _mapper.Map<List<RecursoDTO>>(recursosUsadosPorTarea);

        return recursosDtoUsadosPorTarea;
    }

    public void EliminarTarea(int idTarea, ProyectoDTO proyectoDto,
        UsuarioVerificarPermisosDTO usuarioVerificarPermisosDto)
    {
        var proyecto = _mapper.MapProyecto(proyectoDto);
        var usuario = _mapper.MapUsuarioVerificarPermisos(usuarioVerificarPermisosDto);
        
        var tienePermisos = proyecto.UsuarioTienePermisosDeLider(usuario);

        if (!tienePermisos)
        {
            throw new NoAutorizadoException("Solo los líderes o administradores pueden realizar esta acción.");
        }
        
        _repositorio.Borrar(idTarea);
    }
}