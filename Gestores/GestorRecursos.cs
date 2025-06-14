using AutoMapper;
using DTO;
using DataAccess;
using DataAccess.InterfacesRepositorios;
using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Dominio;
using Dominio.Excepciones;
using Gestores.Interfaces;

namespace Gestores;

public class GestorRecursos : IGestorRecursos
{
    private readonly Mapper _mapper;
    private IRepositorio<Recurso> _repositorio;
    public List<Recurso> Recursos => _repositorio.ObtenerTodos().ToList();

    public GestorRecursos()
    {
        var nombreBd = Guid.NewGuid().ToString("N");
        var opciones = HelperBdEnMemoria.ObtenerContexto(nombreBd);
        _repositorio = new RepositorioRecursoDb(opciones);
    }
    
    public GestorRecursos(IRepositorio<Recurso> repositorio)
    {
        _repositorio = repositorio;
    }
    
    public GestorRecursos(IRepositorio<Recurso> repositorio, Mapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    public List<RecursoDTO> ObtenerRecursos()
    {
        return _mapper.Map<List<RecursoDTO>>((Recursos));
    }

    public void AgregarRecurso(UsuarioVerificarPermisosDTO usuarioDto, RecursoDTO recursoDto)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioDto);
        Recurso _recurso = _mapper.MapRecurso(recursoDto);
        AgregarRecurso(_usuarioQueIntenta, _recurso);
    }

    public void AgregarRecurso(Usuario usuario, Recurso recurso)
    {
        if (!usuario.EsAdminSistema) throw new NoAutorizadoException("Solo administradores pueden agregar nuevos recursos");
        if (Recursos.Contains(recurso))
        {
            throw new RecursoYaExisteException(recurso.Nombre);
        }
        _repositorio.Insertar(recurso);
    }

    public void AgregarRecurso(UsuarioVerificarPermisosDTO usuarioDto, string nombre, string tipo, int cantidad = 1,
        string? descripcion = null,
        ProyectoParticipantesDTO? proyectoDto = null)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioDto);
        Proyecto _proyecto = null;
        if (proyectoDto != null)
        {
            _proyecto = _mapper.MapProyectoParticipantes(proyectoDto);
        }
        AgregarRecurso(_usuarioQueIntenta, nombre, tipo, cantidad, descripcion, _proyecto);
    }

    public void AgregarRecurso(Usuario usuario, string nombre, string tipo, int cantidad = 1, string? descripcion = null, Proyecto? proyecto = null)
    {
        if (!usuario.EsAdminSistema && (proyecto == null || !proyecto.Administrador.Equals(usuario))) throw new NoAutorizadoException("Solo administradores pueden agregar nuevos recursos");
        if (Recursos.Any(r => r.Nombre == nombre))
        {
            throw new RecursoYaExisteException(nombre);
        }
        var recurso = new Recurso();
        recurso.Nombre = nombre;
        recurso.Tipo = tipo;
        recurso.CantidadDisponible = cantidad;
        if (!string.IsNullOrEmpty(descripcion))
        {
            recurso.Descripcion = descripcion;
        }
        _repositorio.Insertar(recurso);
    }

    public void EliminarRecurso(UsuarioVerificarPermisosDTO usuarioDto, string nombre)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioDto);
        EliminarRecurso(_usuarioQueIntenta, nombre);
    }

    public void EliminarRecurso(Usuario usuario, string nombre)
    {
        var recurso = Recursos.FirstOrDefault(r => r.Nombre == nombre) ??
                      throw new ArgumentException($"No existe ningún recurso con nombre {nombre}");
        var estaAutorizado = EstaAutorizado(usuario, recurso);

        if (!estaAutorizado) throw new NoAutorizadoException("Solo los administradores pueden eliminar recursos");
        if (recurso.EnUso()) throw new RecursoEnUsoException();
        _repositorio.Borrar(recurso.Id);
    }

    private static bool EstaAutorizado(Usuario usuario, Recurso recurso)
    {
        if (usuario.EsAdminSistema) return true;
        if (!recurso.EsExclusivo()) return false;
        var proy = recurso.ObtenerProyectoExclusivo();
        if (proy != null)
        {
            if (proy.Administrador.Equals(usuario)) return true;
        }

        return false;
    }

    public void ModificarNombre(UsuarioVerificarPermisosDTO usuarioDto, string antiguoNombre, string nuevoNombre)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioDto);
        ModificarNombre(_usuarioQueIntenta, antiguoNombre, nuevoNombre);
    }

    public void ModificarNombre(Usuario usuario, string antiguoNombre, string nuevoNombre)
    {
        var recurso = Recursos.FirstOrDefault(r => r.Nombre == antiguoNombre) ??
                      throw new ArgumentException($"No existe un recurso con el nombre {nuevoNombre}");
        if (!EstaAutorizado(usuario, recurso))
            throw new NoAutorizadoException("Solo los administradores pueden modificar recursos");
        if (Recursos.Any(r => r.Nombre == nuevoNombre))
        {
            throw new ArgumentException($"Ya existe un recurso con el nombre {nuevoNombre}");
        }
        recurso.Nombre = nuevoNombre;
    }

    public void ModificarTipo(UsuarioVerificarPermisosDTO usuarioDto, string nombre, string nuevoTipo)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioDto);
        ModificarTipo(_usuarioQueIntenta, nombre, nuevoTipo);
    }

    public void ModificarTipo(Usuario usuario, string nombre, string nuevoTipo)
    {
        var recurso = Recursos.FirstOrDefault(r => r.Nombre == nombre) ?? throw new ArgumentException(
            $"No existe un recurso con el nombre {nombre}");
        if (!EstaAutorizado(usuario, recurso)) throw new NoAutorizadoException("Solo administradores pueden modificar recursos");
        recurso.Tipo = nuevoTipo;
    }

    public void ModificarDescripcion(UsuarioVerificarPermisosDTO usuarioDto, string nombre, string nuevaDescripcion)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioDto);
        ModificarDescripcion(_usuarioQueIntenta, nombre, nuevaDescripcion);
    }

    public void ModificarDescripcion(Usuario usuario, string nombre, string nuevaDescripcion)
    {
        var recurso = Recursos.FirstOrDefault(r => r.Nombre == nombre) ??
                      throw new ArgumentException($"No existe un recurso con el nombre {nombre}");
        if (!EstaAutorizado(usuario, recurso))
            throw new NoAutorizadoException("Solo los administradores pueden modificar recursos");
        recurso.Descripcion = nuevaDescripcion;
    }

    public void ModificarCantidad(UsuarioVerificarPermisosDTO usuarioDto, string nombre, int nuevaCantidad)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioDto);
        ModificarCantidad(_usuarioQueIntenta,  nombre, nuevaCantidad);
    }

    public void ModificarCantidad(Usuario usuario, string nombre, int nuevaCantidad)
    {
        var recurso = Recursos.FirstOrDefault(r => r.Nombre == nombre) ??
                      throw new ArgumentException($"No existe un recurso con el nombre {nombre}");
        if (!EstaAutorizado(usuario, recurso))
            throw new NoAutorizadoException("Solo los administradores pueden modificar recursos");
        recurso.CantidadDisponible = nuevaCantidad;
    }

    public RecursoDTO ObtenerRecursoDTOPorId(int id)
    {
        Recurso _recurso = ObtenerRecursoPorId(id);
        return _mapper.Map<RecursoDTO>(_recurso);
    }
      
    public Recurso ObtenerRecursoPorId(int id)
    {
        return _repositorio.ObtenerPorId(id);
    }

    public List<RecursoResumenDTO> RecursosNoAsignadosATarea(TareaAsignadosDTO tareaDto)
    {
        Tarea _tarea = _mapper.MapTareaAsignados(tareaDto);
        List<Recurso> _recursos = RecursosNoAsignadosATarea(_tarea);
        List<RecursoResumenDTO> _recursosDto = _mapper.Map<List<RecursoResumenDTO>>(_recursos);
        return  _recursosDto;
    }

    public List<Recurso> RecursosNoAsignadosATarea(Tarea tarea)
    {
        return Recursos.Where(r => tarea.UsoTotalDeRecurso(r) == 0).ToList();
    }
}