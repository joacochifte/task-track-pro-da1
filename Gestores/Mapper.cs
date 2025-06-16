using AutoMapper;
using Dominio;
using DTO;
using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using DataAccess.InterfacesRepositorios;

namespace Gestores;

public class Mapper :  Profile
{
    private IRepositorio<Proyecto> _repositorioProyectos;
    private IRepositorio<Usuario> _repositorioUsuarios;
    private IRepositorio<Recurso> _repositorioRecursos;
    private IRepositorio<Tarea> _repositorioTareas;
    private readonly IMapper _autoMapper;

    public Mapper(IRepositorio<Proyecto> repositorioProyectos, IRepositorio<Usuario> repositorioUsuarios, IRepositorio<Recurso> repositorioRecursos, IRepositorio<Tarea> repositorioTareas, IMapper autoMapper)
    {
        _repositorioProyectos = repositorioProyectos;
        _repositorioUsuarios =  repositorioUsuarios;
        _repositorioRecursos = repositorioRecursos;
        _repositorioTareas = repositorioTareas;
        _autoMapper = autoMapper;
    }
    
    public Mapper()
    {
        CreateMap<UsuarioVerificarPermisosDTO, Usuario>();
        CreateMap<Usuario, UsuarioVerificarPermisosDTO>();
        CreateMap<Usuario, UsuarioDTO>();
        CreateMap<UsuarioDTO, Usuario>();
        CreateMap<Usuario, UsuarioResumenDTO>();

        CreateMap<ProyectoDTO, Proyecto>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
        CreateMap<Proyecto, ProyectoDTO>();
        CreateMap<Proyecto, ProyectoResumenDTO>();
        CreateMap<ProyectoResumenDTO, Proyecto>();
        CreateMap<ProyectoParticipantesDTO, Proyecto>();
        
        CreateMap<RecursoDTO, Recurso>();
        CreateMap<Recurso, RecursoDTO>();
        CreateMap<RecursoCantidadDisponibleDTO, Recurso>();
        CreateMap<Recurso, RecursoCantidadDisponibleDTO>();
        CreateMap<Recurso, RecursoResumenDTO>();
        
        CreateMap<TareaDTO, Tarea>()
            .ForMember(dest => dest.FinMasTardio, opt => opt.Ignore())
            .ForMember(dest => dest.Holgura, opt => opt.Ignore())
            .ForMember(dest => dest.ComienzoMasTardio, opt => opt.Ignore())
            .ForMember(dest => dest.ComienzoMasTemprano, opt => opt.Ignore())
            .ForMember(dest => dest.FinMasTemprano, opt => opt.Ignore())
            .AfterMap((dto, tarea) =>
            {
                tarea.DuracionEnHoras = dto.DuracionEnHoras;
                tarea.FechaInicio = dto.FechaInicio;

                if (dto.ComienzoMasTemprano >= 0)
                    tarea.ComienzoMasTemprano = dto.ComienzoMasTemprano;

                if (dto.FinMasTardio >= 0)
                {
                    int comienzoTardio = dto.FinMasTardio - dto.DuracionEnHoras;
                    int holgura = (dto.ComienzoMasTemprano >= 0)
                        ? comienzoTardio - dto.ComienzoMasTemprano
                        : 0;

                    if (holgura >= 0)
                        tarea.FinMasTardio = dto.FinMasTardio;
                    // Si holgura sería negativa, mejor no setear nada
                }
            });

        CreateMap<Tarea, TareaDTO>();
        CreateMap<TareaAsignadosDTO, Tarea>();
        CreateMap<Tarea, TareaIdTituloDTO>();
        
        CreateMap<DependenciaDTO, Dependencia>();
        CreateMap<Dependencia, DependenciaDTO>();

        CreateMap<SucesorDTO, Sucesor>();
        CreateMap<Sucesor, SucesorDTO>();

        CreateMap<Alerta, AlertaDTO>();
        CreateMap<AlertaDTO, Alerta>();

        CreateMap<RecursoTareaDTO, RecursoTarea>();
        CreateMap<RecursoTarea, RecursoTareaDTO>();
    }
    
    public TDestino Map<TDestino>(object source)
    {
        return _autoMapper.Map<TDestino>(source);
    }

    public Proyecto MapProyecto(ProyectoDTO dto)
    {
        try
        {
            Proyecto proyecto = _repositorioProyectos.ObtenerPorId(dto.Id);
            return proyecto;
        }
        catch (Exception)
        {
            var administrador = _repositorioUsuarios.ObtenerPorId(dto.Administrador.Id);
            var proyecto = new Proyecto(
                dto.Nombre,
                dto.Descripcion,
                dto.FechaInicio,
                administrador
            );
            
            foreach (var miembroDto in dto.MiembrosDelProyecto)
            {
                var miembro = _repositorioUsuarios.ObtenerPorId(miembroDto.Id);
                proyecto.MiembrosDelProyecto.Add(miembro);;
            }

            if (dto.Lider is not null)
            {
                var lider = _repositorioUsuarios.ObtenerPorId(dto.Lider.Id);
                proyecto.Lider = lider;
            }
            
            foreach (var tareaDto in dto.Tareas)
            {
                var tarea = MapTarea(tareaDto);
                proyecto.Tareas.Add(tarea);
            }

            return proyecto;
        }
    }
    
    public Proyecto MapProyectoParticipantes(ProyectoParticipantesDTO dto)
    {
        try
        {
            Proyecto proyecto = _repositorioProyectos.ObtenerPorId(dto.Id);
            return proyecto;
        }
        catch (Exception)
        {
            return _autoMapper.Map<Proyecto>(dto);
        }
    }
    
    public Proyecto MapProyectoResumen(ProyectoResumenDTO dto)
    {
        try
        {
            Proyecto proyecto = _repositorioProyectos.ObtenerPorId(dto.Id);
            return proyecto;
        }
        catch (Exception)
        {
            return _autoMapper.Map<Proyecto>(dto);
        }
    }
    
    public Usuario MapUsuario(UsuarioDTO dto)
    {
        try
        {
            Usuario usuario = _repositorioUsuarios.ObtenerPorId(dto.Id);
            return usuario;
        }
        catch (Exception)
        {
            return _autoMapper.Map<Usuario>(dto);
        }
    }
    
    public Usuario MapUsuarioResumen(UsuarioResumenDTO dto)
    {
        try
        {
            Usuario usuario = _repositorioUsuarios.ObtenerPorId(dto.Id);
            return usuario;
        }
        catch (Exception)
        {
            return _autoMapper.Map<Usuario>(dto);
        }
    }
    
    public Usuario MapUsuarioVerificarPermisos(UsuarioVerificarPermisosDTO dto)
    {
        try
        {
            Usuario usuario = _repositorioUsuarios.ObtenerPorId(dto.Id);
            return usuario;
        }
        catch (Exception)
        {
            var usuario = new Usuario();
            usuario.EsAdminSistema = dto.EsAdminSistema;
            
            foreach (var proyectoDTO in dto.ProyectosEnLosQueEsMiembro)
            {
                var proyecto = MapProyectoResumen(proyectoDTO);
                usuario.ProyectosEnLosQueEsMiembro.Add(proyecto);
            }
            
            usuario.Email = dto.Email;
            usuario.Nombre = dto.Nombre;
            
            return usuario;
        }
    }
    
    public Recurso MapRecurso(RecursoDTO dto)
    {
        try
        {
            Recurso recurso = _repositorioRecursos.ObtenerPorId(dto.Id);
            return recurso;
        }
        catch (Exception)
        {
            var recurso = new Recurso();
            recurso.Nombre = dto.Nombre;
            recurso.Tipo = dto.Tipo;
            recurso.Descripcion = dto.Descripcion;
            recurso.CantidadDisponible = dto.CantidadDisponible;

            return recurso;
        }
    }
    
    public Recurso MapRecursoCantidadDisponible(RecursoCantidadDisponibleDTO dto)
    {
        try
        {
            Recurso recurso = _repositorioRecursos.ObtenerPorId(dto.Id);
            return recurso;
        }
        catch (Exception)
        {
            return _autoMapper.Map<Recurso>(dto);
        }
    }
    
    public Tarea MapTarea(TareaDTO dto)
    {
        try
        {
            Tarea tarea = _repositorioTareas.ObtenerPorId(dto.Id);
            return tarea;
        }
        catch (Exception)
        {
            var tarea = new Tarea(dto.Titulo, dto.Descripcion, dto.FechaInicio, dto.DuracionEnHoras); 
            tarea.Holgura = dto.Holgura;
            
            foreach (var recursoTareaDTO in dto.Recursos)
            {
                var recurso = _autoMapper.Map<RecursoTarea>(recursoTareaDTO);
                tarea.Recursos.Add(recurso);
            }
            
            foreach (var sucesorDTO in dto.Sucesores)
            {
                var sucesor = _autoMapper.Map<Sucesor>(sucesorDTO);
                tarea.Sucesores.Add(sucesor);
            }
            
            foreach (var dependeciaDTO in dto.Dependencias)
            {
                var dependecia = _autoMapper.Map<Dependencia>(dependeciaDTO);
                tarea.Dependencias.Add(dependecia);
            }
            
            tarea.FechaCompletada = dto.FechaCompletada;
            
            foreach (var usuarioDto in dto.UsuariosAsignados)
            {
                var usuario = _repositorioUsuarios.ObtenerPorId(usuarioDto.Id);
                tarea.UsuariosAsignados.Add(usuario);
            }
            
            tarea.ComienzoMasTemprano = dto.ComienzoMasTemprano;
            tarea.FinMasTardio = dto.FinMasTardio;
            tarea.Atrasada = dto.Atrasada;

            return tarea;
        }
    }
    
    public Tarea MapTareaAsignados(TareaAsignadosDTO dto)
    {
        try
        {
            Tarea tarea = _repositorioTareas.ObtenerPorId(dto.Id);
            return tarea;
        }
        catch (Exception)
        {
            var tarea = new Tarea();
            
            foreach (var recursoTareaDTO in dto.Recursos)
            {
                var recurso = _autoMapper.Map<RecursoTarea>(recursoTareaDTO);
                tarea.Recursos.Add(recurso);
            }
            
            foreach (var usuarioDto in dto.UsuariosAsignados)
            {
                var usuario = _repositorioUsuarios.ObtenerPorId(usuarioDto.Id);
                tarea.UsuariosAsignados.Add(usuario);
            }
            
            return tarea;
        }
    }
}