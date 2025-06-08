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
                tarea.Duracion = dto.Duracion;
                tarea.FechaInicio = dto.FechaInicio;

                if (dto.ComienzoMasTemprano >= 0)
                    tarea.ComienzoMasTemprano = dto.ComienzoMasTemprano;

                if (dto.FinMasTardio >= 0)
                {
                    int comienzoTardio = dto.FinMasTardio - dto.Duracion;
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
}