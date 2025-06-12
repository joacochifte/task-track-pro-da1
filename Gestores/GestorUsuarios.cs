using AutoMapper;
using DTO;
using DataAccess;
using DataAccess.InterfacesRepositorios;
using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Dominio;
using Dominio.Excepciones;
using Gestores.Interfaces;

namespace Gestores;

public class GestorUsuarios : IGestorUsuarios
{
    private readonly Mapper _mapper;
    private IRepositorio<Usuario> _repositorio;
    public List<Usuario> Usuarios => _repositorio.ObtenerTodos().ToList();
    public List<UsuarioDTO> UsuariosDTO => Usuarios.Select(u => _mapper.Map<UsuarioDTO>(u)).ToList();

    public GestorUsuarios()
    {
        var nombreBd = Guid.NewGuid().ToString("N");
        var opciones = HelperBdEnMemoria.ObtenerContexto(nombreBd);
        _repositorio = new RepositorioUsuarioDb(opciones);
    }

    public GestorUsuarios(IRepositorio<Usuario> repositorio)
    {
        _repositorio = repositorio;
    }
    
    public GestorUsuarios(IRepositorio<Usuario> repositorio, Mapper mapper)
    {
        _repositorio = repositorio;
        _mapper = mapper;
    }

    public void AgregarUsuario(string nombre, string apellido, string email, DateTime fechaNacimiento,
        string contrasena, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioQueRealizaOperacionDTO);
        AgregarUsuario(nombre, apellido, email, fechaNacimiento, contrasena, _usuarioQueIntenta);
    }

    public void AgregarUsuario(string nombre, string apellido, string email, DateTime fechaNac, string contrasena, Usuario usuarioQueRealizaOperacion)
    {
        ValidarPermisosParaAgregarUsuario(usuarioQueRealizaOperacion);
        var usuario = new Usuario(nombre, apellido, email, fechaNac, contrasena);
        AgregarUsuarioHelper(usuario, false);
    }

    public UsuarioDTO IniciarSesionDTO(string email, string contrasena)
    {
        Usuario _usuario = IniciarSesion(email, contrasena);
        return _mapper.Map<UsuarioDTO>(_usuario);
    }
    
    public Usuario IniciarSesion(string email, string contrasena)
    {
        var usuario = _repositorio.ObtenerTodos()
            .SingleOrDefault(u => u.Email == email) ?? throw new CredencialesInvalidasException();
        if (!usuario.ComprobarContrasena(contrasena))
        {
            throw new CredencialesInvalidasException();
        }

        return usuario;
    }

    public void AgregarAdministrador(string nombre, string apellido, string email, DateTime fechaNacimiento,
        string contrasena, UsuarioVerificarPermisosDTO? usuarioQueRealizaOperacionDTO)
    {
        Usuario? usuario = null;
        if (usuarioQueRealizaOperacionDTO != null)
        {
            usuario = _mapper.MapUsuarioVerificarPermisos(usuarioQueRealizaOperacionDTO);
        }
        AgregarAdministrador(nombre, apellido, email, fechaNacimiento, contrasena, usuario);
    }

    public void AgregarAdministrador(string nombre, string apellido, string email, DateTime fechaNac, string contrasena, Usuario? usuarioQueRealizaOperacion)
    {
        if (Usuarios.Exists(u => u.EsAdminSistema) && !(usuarioQueRealizaOperacion?.EsAdminSistema ?? false))
        {
            throw new NoAutorizadoException("Debe ser un administrador de sistema para agregar nuevos administradores");
        }
        var nuevoAdmin = new Usuario(nombre, apellido, email, fechaNac, contrasena);
        AgregarUsuarioHelper(nuevoAdmin, true);
    }

    private void AgregarUsuarioHelper(Usuario u, bool esAdminSistema)
    {
        if (Usuarios.Any(user => user.Email == u.Email))
        {
            throw new MailYaExisteException(u.Email);
        }
        u.EsAdminSistema = esAdminSistema;
        _repositorio.Insertar(u);
    }

    public string ResetearContrasena(string email, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioQueRealizaOperacionDTO);
        return ResetearContrasena(email, _usuarioQueIntenta);
    }

    public string ResetearContrasena(string email, Usuario usuarioQueRealizaOperacion)
    {
        var u = Usuarios.Find(u => u.Email == email) ?? throw new ArgumentException("No existe un usuario asociado con ese correo");
        var nuevaContrasena = u.ResetearContrasena();
        _repositorio.Guardar();
        return nuevaContrasena;
    }

    public void EliminarUsuario(string email, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioQueRealizaOperacionDTO);
        EliminarUsuario(email, _usuarioQueIntenta);
    }

    public void EliminarUsuario(string email, Usuario usuarioQueRealizaOperacion)
    {
        if (!usuarioQueRealizaOperacion.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden borrar usuarios");
        }
        var u = Usuarios.Find(u => u.Email == email) ?? throw new ArgumentException("No existe un usuario asociado con ese correo");
        foreach (var proyecto in u.ProyectosEnLosQueEsMiembro)
        {
            proyecto.EliminarMiembro(u);
        }
        _repositorio.Borrar(u.Id);
    }

    public void RestablecerContrasenaPorDefecto(string email, UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioQueRealizaOperacionDTO);
        RestablecerContrasenaPorDefecto(email, _usuarioQueIntenta);
    }

    public void RestablecerContrasenaPorDefecto(string email, Usuario usuarioQueRealizaOperacion)
    {
        if (!usuarioQueRealizaOperacion.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden resetear la contraseña de usuarios");
        }
        
        var u = Usuarios.Find(u => u.Email == email) ?? throw new ArgumentException("No existe un usuario asociado con ese correo");
        u.RestablecerContrasenaPorDefecto();
        _repositorio.Guardar();
    }

    public UsuarioDTO ObtenerUsuarioDTOPorId(int id)
    {
        Usuario _usuario = ObtenerUsuarioPorId(id);
        return _mapper.Map<UsuarioDTO>(_usuario);
    }

    public Usuario ObtenerUsuarioPorId(int id)
    {
        return _repositorio.ObtenerPorId(id);
    }

    public void ModificarNombre(string email, string nuevoNombre,
        UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioQueRealizaOperacionDTO);
        ModificarNombre(email, nuevoNombre, _usuarioQueIntenta);
    }

    public void ModificarNombre(string email, string nuevoNombre, Usuario usuarioQueRealizaOperacion)
    {
        if (!usuarioQueRealizaOperacion.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden modificar el nombre de un usuario");
        }

        var usuario = Usuarios.FirstOrDefault(u => u.Email == email) ??
                      throw new ArgumentException($"No existe un usuario asociado con el email {email}");
        usuario.Nombre = nuevoNombre;
        _repositorio.Guardar();
    }

    public void ModificarApellido(string email, string nuevoApellido,
        UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioQueRealizaOperacionDTO);
        ModificarApellido(email, nuevoApellido, _usuarioQueIntenta);
    }

    public void ModificarApellido(string email, string nuevoApellido, Usuario usuarioQueRealizaOperacion)
    {
        if (!usuarioQueRealizaOperacion.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden modificar el nombre de un usuario");
        }
        
        var usuario = Usuarios.FirstOrDefault(u => u.Email == email) ??
                      throw new ArgumentException($"No existe un usuario asociado con el email {email}");
        usuario.Apellido = nuevoApellido;
        _repositorio.Guardar();
    }

    public void ModificarEmail(string antiguoEmail, string nuevoEmail,
        UsuarioVerificarPermisosDTO usuarioQueRealizaOperacionDTO)
    {
        Usuario _usuarioQueIntenta = _mapper.MapUsuarioVerificarPermisos(usuarioQueRealizaOperacionDTO);
        ModificarEmail(antiguoEmail, nuevoEmail, _usuarioQueIntenta);
    }

    public void ModificarEmail(string antiguoEmail, string nuevoEmail, Usuario usuarioQueRealizaOperacion)
    {
        if (!usuarioQueRealizaOperacion.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden modificar el nombre de un usuario");
        }
        
        var usuario = Usuarios.FirstOrDefault(u => u.Email == antiguoEmail) ??
                      throw new ArgumentException($"No existe un usuario asociado con el email {antiguoEmail}");
        usuario.Email = nuevoEmail;
        _repositorio.Guardar();
    }

    public bool HayUsuarios()
    {
        return _repositorio.ObtenerTodos().Any();
    }

    public List<UsuarioResumenDTO> MiembrosDisponiblesParaAgregarAProyecto(ProyectoParticipantesDTO proyectoDTO)
    {
        Proyecto _proyecto = _mapper.MapProyectoParticipantes(proyectoDTO);
        List<Usuario> _usuarios = MiembrosDisponiblesParaAgregarAProyecto(_proyecto);
        return _mapper.Map<List<UsuarioResumenDTO>>(_usuarios);
    }
    
    public List<Usuario> MiembrosDisponiblesParaAgregarAProyecto(Proyecto proyecto)
    {
        return Usuarios.Where(u => !proyecto.MiembrosDelProyecto.Contains(u)).ToList();
    }

    public List<UsuarioResumenDTO> MiembrosDelProyectoNoAsignadosATarea(ProyectoParticipantesDTO proyectoDTO,
        TareaAsignadosDTO tareaDTO)
    {
        Proyecto _proyecto = _mapper.MapProyectoParticipantes(proyectoDTO);
        Tarea _tarea = _mapper.MapTareaAsignados(tareaDTO);
        List<Usuario> _usuarios = MiembrosDelProyectoNoAsignadosATarea(_proyecto, _tarea);
        return _mapper.Map<List<UsuarioResumenDTO>>(_usuarios);
    }
    public List<Usuario> MiembrosDelProyectoNoAsignadosATarea(Proyecto proyecto, Tarea tarea)
    {
        return proyecto.MiembrosDelProyecto.Where(u => !tarea.UsuariosAsignados.Contains(u)).ToList();
    }

    public void ModificarContrasena(int usuarioId, string antiguaContrasena, string nuevaContrasena)
    {
        Usuario usuario = ObtenerUsuarioPorId(usuarioId);
        ModificarContrasena(usuario, antiguaContrasena, nuevaContrasena);
    }
    
    public void ModificarContrasena(Usuario usuario, string antiguaContrasena, string nuevaContrasena)
    {
        usuario.ModificarContrasena(antiguaContrasena, nuevaContrasena);
        _repositorio.Guardar();
    }

    public List<AlertaDTO> ObtenerAlertasDeUsuario(int idUsuario)
    {
        var usuario = ObtenerUsuarioPorId(idUsuario);
        return _mapper.Map<List<AlertaDTO>>(usuario.Alertas);
    }

    public void MarcarAlertaComoVista(int idUsuario, string tituloAlerta)
    {
        var usuario = ObtenerUsuarioPorId(idUsuario);
        var alerta = usuario.Alertas.First(a => a.Titulo == tituloAlerta);
        alerta.Vista = true;
        _repositorio.Guardar();
    }
    
    private void ValidarPermisosParaAgregarUsuario(Usuario usuario)
    {
        if (!usuario.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores de sistema pueden crear nuevos usuarios");
        }
    }
}