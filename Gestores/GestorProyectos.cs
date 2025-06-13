using AutoMapper;
using DTO;
using DataAccess;
using DataAccess.InterfacesRepositorios;
using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Dominio;
using Dominio.Excepciones;
using Dominio.InterfacesExportadores;
using Gestores.Interfaces;

namespace Gestores;

public class GestorProyectos : IGestorProyectos
{
    private readonly Mapper _mapper;
    private IRepositorio<Proyecto> _repositorio;
    public List<Proyecto> Proyectos => _repositorio.ObtenerTodos().ToList();
    
    public GestorProyectos()
    {
        var nombreBd = Guid.NewGuid().ToString("N");
        var opciones = HelperBdEnMemoria.ObtenerContexto(nombreBd);
        _repositorio = new RepositorioProyectoDb(opciones);
    }

    public GestorProyectos(IRepositorio<Proyecto> repositorio)
    {
        _repositorio = repositorio;
    }

    public GestorProyectos(IRepositorio<Proyecto> repositorio, Mapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    public void AgregarProyecto(string nombre, string descripcion, DateTime fechaInicio, UsuarioDTO adminDto,
        UsuarioVerificarPermisosDTO usuarioQueIntentaAgregarDto)
    {
        Usuario usuarioQueIntentaAgregar = _mapper.MapUsuarioVerificarPermisos(usuarioQueIntentaAgregarDto);
        Usuario admin = _mapper.MapUsuario(adminDto);
        AgregarProyecto(nombre, descripcion, fechaInicio, admin,  usuarioQueIntentaAgregar);
    }
    
    public void AgregarProyecto(string nombre, string descripcion, DateTime fechaInicio, Usuario admin, Usuario usuarioQueIntentaAgregar)
    {   
        ValidarPermisosDeAgregarProyecto(usuarioQueIntentaAgregar);
        Proyecto p = new Proyecto(nombre, descripcion, fechaInicio, admin);
        if (!Proyectos.Contains(p))
        {
            _repositorio.Insertar(p);
        }
        else
        {
            throw new InvalidOperationException("Ya existe un proyecto con este nombre");
        }
    }

    public void AgregarProyecto(ProyectoDTO proyectoDto, UsuarioVerificarPermisosDTO usuarioQueIntentaAgregarDto)
    {
        Proyecto proyecto = _mapper.MapProyecto(proyectoDto);
        var adminProyecto = _mapper.MapUsuario(proyectoDto.Administrador);
        Usuario? liderProyecto;
        liderProyecto = proyectoDto.Lider is null ? null : _mapper.MapUsuario(proyectoDto.Lider);
        proyecto.Administrador = adminProyecto;
        proyecto.Lider = liderProyecto;
        Usuario usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioQueIntentaAgregarDto);
        AgregarProyecto(proyecto, usuarioQueIntenta);
    }
    
    public void AgregarProyecto(Proyecto p, Usuario usuarioQueIntentaAgregar)
    {
        ValidarPermisosDeAgregarProyecto(usuarioQueIntentaAgregar);
        if (!Proyectos.Contains(p))
        {
            _repositorio.Insertar(p);
        }
        else
        {
            throw new InvalidOperationException("Ya existe un proyecto con este nombre");
        }
    }

    public void EliminarProyecto(int proyectoId, UsuarioVerificarPermisosDTO usuarioQueIntentaEliminarDto)
    {
        Proyecto _proyecto = _repositorio.ObtenerPorId(proyectoId);
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioQueIntentaEliminarDto);
        EliminarProyecto(_proyecto, _usuarioQueIntenta);
    }
    
    public void EliminarProyecto(Proyecto p, Usuario usuarioQueIntentaEliminar)
    {
        ValidarProyectoPerteneceAListaDeProyectos(p);
        ValidarPermisosDeEliminacionYAsignacion(usuarioQueIntentaEliminar, p);
        _repositorio.Borrar(p.Id);
    }

    public void ModificarFechaInicio(int proyectoId, DateTime nuevaFecha,
        UsuarioVerificarPermisosDTO usuarioQueIntentaModificarDto)
    {
        Proyecto _proyecto = _repositorio.ObtenerPorId(proyectoId);
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioQueIntentaModificarDto);
        ModificarFechaInicio(_proyecto, nuevaFecha,
            _usuarioQueIntenta);
    }
    
    public void ModificarFechaInicio(Proyecto p, DateTime nuevaFecha, Usuario usuarioQueIntentaModificar)
    {
        ValidarPermisosDeModificacionDeProyecto(usuarioQueIntentaModificar, p);
        ValidarProyectoPerteneceAListaDeProyectos(p);
        p.FechaInicio = nuevaFecha;
    }

    public void ModificarDescripcion(int proyectoId, string nuevaDescripcion,
        UsuarioVerificarPermisosDTO usuarioQueIntentaModificarDto)
    {
        Proyecto _proyecto = _repositorio.ObtenerPorId(proyectoId);
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioQueIntentaModificarDto);
        ModificarDescripcion(_proyecto, nuevaDescripcion, _usuarioQueIntenta);
    }
    
    public void ModificarDescripcion(Proyecto p, String nuevaDescripcion, Usuario usuarioQueIntentaModificar)
    {
        ValidarPermisosDeModificacionDeProyecto(usuarioQueIntentaModificar, p);
        ValidarProyectoPerteneceAListaDeProyectos(p);
        p.Descripcion = nuevaDescripcion;
    }

    public void AsignarUsuarioAProyecto(UsuarioDTO usuarioDTO, int proyectoId, UsuarioVerificarPermisosDTO usuarioQueIntentaModificarDto)
    {
        Usuario _usuario = _mapper.MapUsuario(usuarioDTO);
        Proyecto _proyecto = ObtenerProyectoPorId(proyectoId);
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioQueIntentaModificarDto);
        AsignarUsuarioAProyecto(_usuario, _proyecto, _usuarioQueIntenta);
    }

    public void AsignarUsuarioAProyecto(Usuario usuario, Proyecto proyecto, Usuario usuarioQueIntentaModificar)
    {
        ValidarPermisosDeEliminacionYAsignacion(usuarioQueIntentaModificar, proyecto);
        proyecto.AgregarMiembro(usuario);
        _repositorio.Guardar();
    }

    public void EliminarUsuarioDeProyecto(UsuarioDTO usuarioAEliminarDto, int proyectoId,
        UsuarioVerificarPermisosDTO usuarioQueIntentaEliminarDto)
    {
        Usuario _usuarioAEliminar = _mapper.MapUsuario(usuarioAEliminarDto);
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioQueIntentaEliminarDto);
        Proyecto _proyecto = ObtenerProyectoPorId(proyectoId);
        EliminarUsuarioDeProyecto(_usuarioAEliminar, _proyecto, _usuarioQueIntenta);
    }

    public void EliminarUsuarioDeProyecto(Usuario usuarioAEliminar, Proyecto proyecto,
        Usuario usuarioQueIntentaEliminar)
    {
        ValidarMiembroDelProyecto(usuarioAEliminar, proyecto);
        ValidarPermisosDeEliminacionYAsignacion(usuarioQueIntentaEliminar, proyecto);
        
        foreach (var tarea in proyecto.Tareas)
        {
            tarea.UsuariosAsignados.Remove(usuarioAEliminar);
        }
        
        proyecto.MiembrosDelProyecto.Remove(usuarioAEliminar);
        usuarioAEliminar.ProyectosEnLosQueEsMiembro.Remove(proyecto);
        
        _repositorio.Guardar();
    }

    public void ModificarAdministradorDeProyecto(int proyectoId, UsuarioDTO nuevoAdministradorDeProyectoDto,
        UsuarioVerificarPermisosDTO administradorDeSistemaDto)
    {
        Proyecto _proyecto = ObtenerProyectoPorId(proyectoId);
        Usuario _nuevoAdministradorDeProyecto = _mapper.MapUsuario(nuevoAdministradorDeProyectoDto);
        Usuario _administradorDeSistema =  _mapper.MapUsuarioVerificarPermisos(administradorDeSistemaDto);
        ModificarAdministradorDeProyecto(_proyecto, _nuevoAdministradorDeProyecto, _administradorDeSistema);
    }
    
    public void ModificarAdministradorDeProyecto(Proyecto proyecto, Usuario nuevoAdministradorDeProyecto,
        Usuario administradorDeSistema)
    {
        ValidarProyectoPerteneceAListaDeProyectos(proyecto);
        ValidarPermisosModificacionDeAdministrador(administradorDeSistema);
        proyecto.Administrador = nuevoAdministradorDeProyecto;
    }

    public bool EsAdminDeAlgunProyecto(UsuarioVerificarPermisosDTO usuarioDto)
    {
        Usuario _usuario = _mapper.MapUsuarioVerificarPermisos(usuarioDto);
        return EsAdminDeAlgunProyecto(_usuario);
    }

    public bool EsAdminDeAlgunProyecto(Usuario usuario)
    {
        return Proyectos.Any(p => p.Administrador != null && p.Administrador.Equals(usuario));
    }
    
    private void ValidarProyectoPerteneceAListaDeProyectos(Proyecto proyecto)
    {
        if (!Proyectos.Contains(proyecto))
        {
            throw new InvalidOperationException("El proyecto no está en la lista.");
        }
    }
    
    private void ValidarPermisosDeAgregarProyecto(Usuario usuario)
    {
        if (!usuario.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solamente los administradores del sistema pueden agregar proyectos");
        }
    }
    
    private void ValidarPermisosDeModificacionDeProyecto(Usuario usuario, Proyecto proyecto)
    {
        if (!EsAdministradorDeProyecto(proyecto, usuario))
        {
            throw new NoAutorizadoException("Solo el administrador del proyecto puede modificar un proyecto.");
        }
    }
    
    private void ValidarMiembroDelProyecto(Usuario usuario, Proyecto proyecto)
    {
        if (!proyecto.MiembrosDelProyecto.Contains(usuario))
        {
            throw new InvalidOperationException("El usuario no es miembro del proyecto.");
        }
    }
    
    private void ValidarPermisosDeEliminacionYAsignacion(Usuario usuario, Proyecto proyecto)
    {
        if (!EsAdministradorDeProyecto(proyecto, usuario) && !usuario.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden eliminar o asignar a un usuario a un proyecto.");
        }
    }
    
    private bool EsAdministradorDeProyecto(Proyecto proyecto, Usuario usuario)
    {
        return usuario.Equals(proyecto.Administrador);
    }
    
    private void ValidarPermisosModificacionDeAdministrador(Usuario usuario)
    {
        if (!usuario.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores de sistema pueden realizar esta acción.");
        }
    }

    public ProyectoDTO ObtenerProyectoDTOPorId(int id)
    {
        Proyecto proyecto = _repositorio.ObtenerPorId(id);
        return _mapper.Map<ProyectoDTO>(proyecto);
    }

    public Proyecto ObtenerProyectoPorId(int id)
    {
        return _repositorio.ObtenerPorId(id);
    }

    public List<ProyectoResumenDTO> ObtenerProyectosVisibles(UsuarioVerificarPermisosDTO usuarioDto)
    {
        Usuario usuario = _mapper.MapUsuarioVerificarPermisos(usuarioDto);
        List<Proyecto> _proyectos = ObtenerProyectosVisibles(usuario);
        return _mapper.Map<List<ProyectoResumenDTO>>(_proyectos);
    }
    public List<Proyecto> ObtenerProyectosVisibles(Usuario usuario)
    {
        if (usuario.EsAdminSistema)
        {
            return Proyectos;
        }
        var proyectos = usuario.ProyectosEnLosQueEsMiembro.ToList();
        proyectos.AddRange(Proyectos.Where(p => (p.Administrador != null && p.Administrador.Equals(usuario) && !proyectos.Contains(p)) || (p.Lider != null && p.Lider.Equals(usuario) && !proyectos.Contains(p))));
        return proyectos;
    }

    public bool ObtenerDisponibilidadRecurso(RecursoCantidadDisponibleDTO recursoDto, DateTime fechaInicio,
        DateTime fechaFin, int cantidad)
    {
        Recurso _recurso = _mapper.MapRecursoCantidadDisponible(recursoDto);
        return ObtenerDisponibilidadRecurso(_recurso, fechaInicio, fechaFin, cantidad);
    }

    public bool ObtenerDisponibilidadRecurso(Recurso recurso, DateTime fechaInicio, DateTime fechaFin, int cantidad)
    {
        return DisponibilidadTotalRecurso(recurso, fechaInicio, fechaFin) >= cantidad;
    }

    private int DisponibilidadTotalRecurso(Recurso recurso, DateTime fechaInicio, DateTime fechaFin)
    {
        var usoTotalDelRecurso = 0;
        foreach (var proyecto in Proyectos)
        {
            usoTotalDelRecurso += proyecto.UsoTotalDeRecurso(recurso, fechaInicio, fechaFin);
        }
        return recurso.CantidadDisponible - usoTotalDelRecurso;
    }

    public DateTime EncontrarFechaDisponible(RecursoCantidadDisponibleDTO recursoDto, int cantidadNecesaria,
        int duracionEnHoras)
    {
        Recurso _recurso = _mapper.MapRecursoCantidadDisponible(recursoDto);
        return EncontrarFechaDisponible(_recurso, cantidadNecesaria, duracionEnHoras);
    }

    public DateTime EncontrarFechaDisponible(Recurso recurso, int cantidadNecesaria, int duracionEnHoras)
    {
        if (recurso.CantidadDisponible < cantidadNecesaria)
        {
            throw new RecursoIndisponibleException(recurso.Nombre);
        }
        
        bool seEncontroFecha = false;
        DateTime fecha = DateTime.Today;
        while (!seEncontroFecha)
        {
            var disponibilidadActual = DisponibilidadTotalRecurso(recurso, fecha, fecha.AddHours(duracionEnHoras));
            if (disponibilidadActual >= cantidadNecesaria)
            {
                seEncontroFecha = true;
            }
            else
            {
                fecha = fecha.AddDays(1);
            }
        }
        
        return fecha;
    }

    public void AgregarTareaAProyecto(ProyectoDTO proyectoDto, TareaDTO tareaDto, UsuarioVerificarPermisosDTO usuarioVerificarPermisosDto)
    {
        var tarea = new Tarea(tareaDto.Titulo, tareaDto.Descripcion, tareaDto.FechaInicio, tareaDto.Duracion);
        var usuario = _mapper.MapUsuarioVerificarPermisos(usuarioVerificarPermisosDto);

        var proyecto = _mapper.MapProyecto(proyectoDto);

        AgregarTareaAProyecto(proyecto, tarea, usuario);

        tareaDto.Id = tarea.Id;
    }

    public void AgregarTareaAProyecto(Proyecto proyecto, Tarea tarea, Usuario usuario)
    {
        ValidarProyectoPerteneceAListaDeProyectos(proyecto);

        proyecto.AgregarTarea(tarea, usuario);
        
        _repositorio.Actualizar(proyecto);
    }

    public List<TareaDTO> TareasNoCompletadas(ProyectoDTO proyectoDto)
    {
        Proyecto proyecto = _repositorio.ObtenerPorId(proyectoDto.Id);
        List<Tarea> tareas = TareasNoCompletadas(proyecto);
        return _mapper.Map<List<TareaDTO>>(tareas);
    }
    
    public List<Tarea> TareasNoCompletadas(Proyecto proyecto)
    {
        ValidarProyectoPerteneceAListaDeProyectos(proyecto);
        return proyecto.TareasNoCompletadas();
    }
    
    public TareaDTO ObtenerTareaPorId(int tareaId, ProyectoDTO proyectoDto)
    {
        var proyecto = _repositorio.ObtenerPorId(proyectoDto.Id);
        var tarea = proyecto.ObtenerTareaPorId(tareaId);
        var tareaDTO = _mapper.Map<TareaDTO>(tarea);
        tareaDTO.IdProyecto = proyecto.Id;
        return tareaDTO;
    }

    public Tarea ObtenerTareaPorId(int tareaId, Proyecto proyecto)
    {
        ValidarProyectoPerteneceAListaDeProyectos(proyecto);
        return proyecto.ObtenerTareaPorId(tareaId);
    }
    
    public List<TareaIdTituloDTO> TareasDisponiblesParaAsignar(TareaDTO tareaDto, ProyectoDTO proyectoDto)
    {
        Proyecto proyecto = _repositorio.ObtenerPorId(proyectoDto.Id);
        Tarea tarea = proyecto.ObtenerTareaPorId(tareaDto.Id);
        List<Tarea> tareas = TareasDisponiblesParaAsignar(tarea, proyecto);
        return _mapper.Map<List<TareaIdTituloDTO>>(tareas);
    }
    
    public List<Tarea> TareasDisponiblesParaAsignar(Tarea tarea, Proyecto proyecto)
    {
        ValidarProyectoPerteneceAListaDeProyectos(proyecto);
        return proyecto.TareasDisponiblesParaAsignar(tarea);
    }

    public void AsignarMiembroATarea(UsuarioDTO usuarioDto, int tareaId, UsuarioVerificarPermisosDTO usuarioQueIntentaAsignarDto, ProyectoDTO proyectoDto)
    {
        Usuario usuario = _mapper.MapUsuario(usuarioDto);
        Proyecto proyecto = _mapper.MapProyecto(proyectoDto);
        Usuario usuarioQueIntenta =  _mapper.MapUsuarioVerificarPermisos(usuarioQueIntentaAsignarDto);
        Tarea tarea = ObtenerTareaPorId(tareaId, proyecto);
        AsignarMiembroATarea(usuario, tarea, usuarioQueIntenta, proyecto);
        _repositorio.Guardar();
    }
        
    public void AsignarMiembroATarea(Usuario miembroDeProyecto, Tarea tarea, Usuario usuarioQueIntentaAsignar, Proyecto proyecto)
    {
        ValidarProyectoPerteneceAListaDeProyectos(proyecto);
        proyecto.AsignarMiembroATarea(miembroDeProyecto, tarea, usuarioQueIntentaAsignar);
    }

    public void AsignarRecursoATarea(UsuarioVerificarPermisosDTO usuarioQueIntentaDto, int tareaId, RecursoDTO recursoDto, int cantidad, ProyectoDTO proyectoDto)
    {
        Proyecto proyecto = _mapper.MapProyecto(proyectoDto);
        Usuario usuarioQueIntenta =  _mapper.MapUsuarioVerificarPermisos(usuarioQueIntentaDto);
        Recurso recurso = _mapper.MapRecurso(recursoDto);
        Tarea tarea = ObtenerTareaPorId(tareaId, proyecto);
        AsignarRecursoATarea(usuarioQueIntenta, tarea, recurso, cantidad, proyecto);
        _repositorio.Guardar();
    }
    
    public void AsignarRecursoATarea(Usuario usuario, Tarea tarea, Recurso recurso, int cantidad, Proyecto proyecto)
    {
        ValidarProyectoPerteneceAListaDeProyectos(proyecto);
        proyecto.AsignarRecursoATarea(usuario, tarea, recurso, cantidad);
    }

    public void EliminarAsignacionDeTarea(UsuarioDTO miembroDeProyectoDto, int tareaId, UsuarioVerificarPermisosDTO usuarioQueIntentaDesasignarDto,
        ProyectoDTO proyectoDto)
    {
        Proyecto proyecto = _mapper.MapProyecto(proyectoDto);
        Usuario usuarioQueIntenta =  _mapper.MapUsuarioVerificarPermisos(usuarioQueIntentaDesasignarDto);
        Usuario miembroDeProyecto = _mapper.MapUsuario(miembroDeProyectoDto);
        Tarea tarea = ObtenerTareaPorId(tareaId, proyecto);
        EliminarAsignacionDeTarea(miembroDeProyecto, tarea, usuarioQueIntenta, proyecto);
    }

    public void EliminarAsignacionDeTarea(Usuario miembroDeProyecto, Tarea tarea, Usuario usuarioQueIntentaDesasignar, Proyecto proyecto)
    {
        ValidarProyectoPerteneceAListaDeProyectos(proyecto);
        proyecto.EliminarAsignacionDeTarea(miembroDeProyecto, tarea, usuarioQueIntentaDesasignar);
        _repositorio.Guardar();
    }

    public void DesasignarRecursoDeTarea(UsuarioVerificarPermisosDTO usuarioQueIntentaDesasignarDto, int tareaId, RecursoDTO recursoDto, ProyectoDTO proyectoDto)
    {
        Proyecto proyecto = _mapper.MapProyecto(proyectoDto);
        Usuario usuarioQueIntenta =  _mapper.MapUsuarioVerificarPermisos(usuarioQueIntentaDesasignarDto);
        Recurso recurso = _mapper.MapRecurso(recursoDto);
        Tarea tarea = ObtenerTareaPorId(tareaId, proyecto);
        DesasignarRecursoDeTarea(usuarioQueIntenta, tarea, recurso, proyecto);
        _repositorio.Guardar();
    } 
    
    public void DesasignarRecursoDeTarea(Usuario usuario, Tarea tarea, Recurso recurso, Proyecto proyecto)
    {
        ValidarProyectoPerteneceAListaDeProyectos(proyecto);
        proyecto.DesasignarRecursoDeTarea(usuario, tarea, recurso);
    }

    public List<ProyectoDTO> ProyectosLideradosPor(UsuarioDTO usuarioDto)
    {
        var usuario = _mapper.MapUsuario(usuarioDto);
        var proyectosQueLidera = _repositorio
            .ObtenerTodos()
            .Where(p => p.Lider.Equals(usuario))
            .ToList();

        var proyectosDtoQueLidera = _mapper.Map<List<ProyectoDTO>>(proyectosQueLidera);
        
        return proyectosDtoQueLidera;
    }

    public string ExportarProyectosLideradosPor(UsuarioDTO usuarioDto, string tipoExportador)
    {
        var usuario =  _mapper.MapUsuario(usuarioDto);
        var proyectosDelLider = ProyectosLideradosPor(usuario);
        var exportador = ExportadorProyectosFactory.Crear(tipoExportador);
        return ExportarProyectosLideradosPor(usuario, exportador);
    }

    public Dictionary<DateTime, int> DisponibilidadRecursoPorFechas(RecursoCantidadDisponibleDTO recursoDto, DateTime fechaInicio,
        DateTime fechaFin)
    {
        var recurso = _mapper.MapRecursoCantidadDisponible(recursoDto);
        return DisponibilidadRecursoPorFechas(recurso, fechaInicio, fechaFin);
    }

    public HashSet<RecursoCantidadDisponibleDTO> RecursosUsadosPorProyecto(ProyectoDTO proyectoDto)
    {
        var proyecto = _mapper.MapProyecto(proyectoDto);
        var recursosUsados = proyecto.RecursosUsadosPorProyecto();
        var recursosDtoUsados = _mapper.Map<HashSet<RecursoCantidadDisponibleDTO>>(recursosUsados);

        return recursosDtoUsados;
    }

    public string ExportarProyectosLideradosPor(Usuario usuario, IExportadorProyectos exportador)
    {
        var proyectosDelLider = ProyectosLideradosPor(usuario);
        
        return exportador.Exportar(proyectosDelLider);
    }   
    
    public List<Proyecto> ProyectosLideradosPor(Usuario usuario)
    {
        return Proyectos
            .Where(p => p.Lider != null && p.Lider.Equals(usuario))
            .ToList();
    }
    
    public void ModificarLiderDeProyecto(ProyectoDTO proyectoDto, UsuarioDTO? nuevoLiderDto, UsuarioVerificarPermisosDTO usuarioQueIntentaModificar)
    {
        var proyecto = ObtenerProyectoPorId(proyectoDto.Id);
        Usuario? nuevoLider;
        nuevoLider = nuevoLiderDto is null ? null : _mapper.MapUsuario(nuevoLiderDto);
        Usuario usuario = _mapper.MapUsuarioVerificarPermisos(usuarioQueIntentaModificar);
        ModificarLiderDeProyecto(proyecto, nuevoLider, usuario);
    }
    public void ModificarLiderDeProyecto(Proyecto proyecto, Usuario? nuevoLider, Usuario usuarioQueIntentaModificar)
    {
        ValidarPermisosDeModificacionDeProyecto(usuarioQueIntentaModificar, proyecto);
        ValidarProyectoPerteneceAListaDeProyectos(proyecto);
        proyecto.Lider = nuevoLider;
    }

    public Dictionary<DateTime, int> DisponibilidadRecursoPorFechas(Recurso recurso, DateTime fechaInicio,
        DateTime fechaFin)
    {
        var dic = new  Dictionary<DateTime, int>();
        for (DateTime fechaActual = fechaInicio; fechaActual <= fechaFin; fechaActual = fechaActual.AddDays(1))
        {
            dic.TryAdd(fechaActual, DisponibilidadTotalRecurso(recurso, fechaActual, fechaActual.AddDays(1)));
        }

        return dic;
    }

    public void EliminarLiderDeProyecto(ProyectoDTO proyectoDto, UsuarioVerificarPermisosDTO usuarioQueIntentaEliminar)
    {
        var proyecto = ObtenerProyectoPorId(proyectoDto.Id);
        Usuario usuario = _mapper.MapUsuarioVerificarPermisos(usuarioQueIntentaEliminar);
        EliminarLiderDeProyecto(proyecto, usuario);
    }

    public void EliminarLiderDeProyecto(Proyecto proyecto, Usuario usuarioQueIntentaEliminar)
    {
        ValidarPermisosDeModificacionDeProyecto(usuarioQueIntentaEliminar, proyecto);
        ValidarProyectoPerteneceAListaDeProyectos(proyecto);
        proyecto.Lider = null;
    }
    
    
}