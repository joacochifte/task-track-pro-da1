using AutoMapper;
using Dominio;
using DTO;

namespace Gestores;

public class Mapper :  Profile
{
    public Mapper()
    {
        CreateMap<UsuarioVerificarPermisosDTO, Usuario>();
        CreateMap<Usuario, UsuarioVerificarPermisosDTO>();
        CreateMap<Usuario, UsuarioDTO>();
        CreateMap<UsuarioDTO, Usuario>();
        CreateMap<Usuario, UsuarioResumenDTO>();
        
        CreateMap<ProyectoDTO, Proyecto>();
        CreateMap<Proyecto, ProyectoDTO>();
        CreateMap<Proyecto, ProyectoResumenDTO>();
        CreateMap<ProyectoParticipantesDTO, Proyecto>();
        
        CreateMap<RecursoDTO, Recurso>();
        CreateMap<Recurso, RecursoDTO>();
        CreateMap<RecursoCantidadDisponibleDTO, Recurso>();
        CreateMap<Recurso, RecursoResumenDTO>();
        
        CreateMap<TareaDTO, Tarea>();
        CreateMap<Tarea, TareaDTO>();
        CreateMap<TareaAsignadosDTO, Tarea>();
        CreateMap<Tarea, TareaIdTituloDTO>();
        
        CreateMap<DependenciaDTO, Dependencia>();
    }
}