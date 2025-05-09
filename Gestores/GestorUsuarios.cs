using Dominio;
using Dominio.Excepciones;
using Dominio.InterfacesRepositorios;
using Gestores.Interfaces;
using Gestores.Repositorios;

namespace Gestores;

public class GestorUsuarios : IGestorUsuarios
{
    private Usuario? _usuarioLoggeado;
    private IRepositorio<Usuario> _repositorio;
    public List<Usuario> Usuarios => _repositorio.ObtenerTodos().ToList();

    public GestorUsuarios()
    {
        _repositorio = new RepositorioEnMemoria<Usuario>();
    }

    public GestorUsuarios(IRepositorio<Usuario> repositorio)
    {
        _repositorio = repositorio;
    }

    public void AgregarUsuario(string nombre, string apellido, string email, DateTime fechaNac, string contrasena)
    {
        if (_usuarioLoggeado == null || !_usuarioLoggeado.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores de sistema pueden crear nuevos usuarios");
        }
        var usuario = new Usuario(nombre, apellido, email, fechaNac, contrasena);
        AgregarUsuarioHelper(usuario, false);
    }
    
    public void IniciarSesion(string email, string contrasena)
    {
        if (Usuarios.All(u => u.Email != email))
        {
            throw new CredencialesInvalidasException();
        }
        var usuario = Usuarios.Find(u => u.Email == email) ?? throw new NullReferenceException();
        if (!usuario.ComprobarContrasena(contrasena))
        {
            throw new CredencialesInvalidasException();
        }

        _usuarioLoggeado = usuario;
    }

    public void CerrarSesion()
    {
        _usuarioLoggeado = null;
    }

    public Usuario? ObtenerUsuarioLoggeado()
    {
        return _usuarioLoggeado;
    }

    public void AgregarAdministrador(string nombre, string apellido, string email, DateTime fechaNac, string contrasena)
    {
        if (Usuarios.Exists(u => u.EsAdminSistema) && !(_usuarioLoggeado?.EsAdminSistema ?? false))
        {
            throw new NoAutorizadoException("Debe ser un administrador de sistema para agregar nuevos administradores");
        }
        var u = new Usuario(nombre, apellido, email, fechaNac, contrasena);
        AgregarUsuarioHelper(u, true);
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

    public string ResetearContrasena(string email)
    {
        var u = Usuarios.Find(u => u.Email == email) ?? throw new ArgumentException("No existe un usuario asociado con ese correo");
        var nuevaContrasena = u.ResetearContrasena();
        return nuevaContrasena;
    }

    public void EliminarUsuario(string email)
    {
        if (_usuarioLoggeado == null || !_usuarioLoggeado.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden borrar usuarios");
        }
        var u = Usuarios.Find(u => u.Email == email) ?? throw new ArgumentException("No existe un usuario asociado con ese correo");
        _repositorio.Borrar(u.Id);
    }

    public void RestablecerContrasenaPorDefecto(string email)
    {
        if (_usuarioLoggeado == null || !_usuarioLoggeado.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden resetear la contraseña de usuarios");
        }
        
        var u = Usuarios.Find(u => u.Email == email) ?? throw new ArgumentException("No existe un usuario asociado con ese correo");
        u.RestablecerContrasenaPorDefecto();
    }

    public Usuario ObtenerUsuarioPorId(int id)
    {
        return _repositorio.ObtenerPorId(id);
    }

    public void ModificarNombre(string email, string nuevoNombre)
    {
        if (_usuarioLoggeado == null || !_usuarioLoggeado.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden modificar el nombre de un usuario");
        }

        var usuario = Usuarios.FirstOrDefault(u => u.Email == email) ??
                      throw new ArgumentException($"No existe un usuario asociado con el email {email}");
        usuario.Nombre = nuevoNombre;
    }

    public void ModificarApellido(string email, string nuevoApellido)
    {
        if (_usuarioLoggeado == null || !_usuarioLoggeado.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden modificar el nombre de un usuario");
        }
        
        var usuario = Usuarios.FirstOrDefault(u => u.Email == email) ??
                      throw new ArgumentException($"No existe un usuario asociado con el email {email}");
        usuario.Apellido = nuevoApellido;
    }

    public void ModificarEmail(string antiguoEmail, string nuevoEmail)
    {
        if (_usuarioLoggeado == null || !_usuarioLoggeado.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden modificar el nombre de un usuario");
        }
        
        var usuario = Usuarios.FirstOrDefault(u => u.Email == antiguoEmail) ??
                      throw new ArgumentException($"No existe un usuario asociado con el email {antiguoEmail}");
        usuario.Email = nuevoEmail;
    }

    public bool HayUsuarios()
    {
        return Usuarios.Count != 0;
    }
}