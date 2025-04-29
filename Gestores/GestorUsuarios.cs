using Dominio;
using Dominio.Excepciones;

namespace Gestores;

public class GestorUsuarios
{
    private Usuario? _usuarioLoggeado;
    public List<Usuario> ListaUsuarios { get; } = [];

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
        if (ListaUsuarios.All(u => u.Email != email))
        {
            throw new CredencialesInvalidasException();
        }
        var usuario = ListaUsuarios.Find(u => u.Email == email) ?? throw new NullReferenceException();
        if (!usuario.ComprobarContrasena(contrasena))
        {
            throw new CredencialesInvalidasException();
        }

        _usuarioLoggeado = usuario;
    }

    public Usuario? ObtenerUsuarioLoggeado()
    {
        return _usuarioLoggeado;
    }

    public void AgregarAdministrador(string nombre, string apellido, string email, DateTime fechaNac, string contrasena)
    {
        if (ListaUsuarios.Exists(u => u.EsAdminSistema))
        {
            throw new NoAutorizadoException("Debe ser un administrador de sistema para agregar nuevos administradores");
        }
        var u = new Usuario(nombre, apellido, email, fechaNac, contrasena);
        AgregarUsuarioHelper(u, true);
    }

    private void AgregarUsuarioHelper(Usuario u, bool esAdminSistema)
    {
        if (ListaUsuarios.Any(user => user.Email == u.Email))
        {
            throw new MailYaExisteException(u.Email);
        }
        u.EsAdminSistema = esAdminSistema;
        ListaUsuarios.Add(u);
    }

    public string ResetearContrasena(string email)
    {
        var u = ListaUsuarios.Find(u => u.Email == email) ?? throw new ArgumentException("No existe un usuario asociado con ese correo");
        var nuevaContrasena = u.ResetearContrasena();
        return nuevaContrasena;
    }

    public void EliminarUsuario(string email)
    {
        if (_usuarioLoggeado == null || !_usuarioLoggeado.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden borrar usuarios");
        }
        var u = ListaUsuarios.Find(u => u.Email == email) ?? throw new ArgumentException("No existe un usuario asociado con ese correo");
        ListaUsuarios.Remove(u);
    }

    public void RestablecerContrasenaPorDefecto(string email)
    {
        if (_usuarioLoggeado == null || !_usuarioLoggeado.EsAdminSistema)
        {
            throw new NoAutorizadoException("Solo los administradores pueden resetear la contraseña de usuarios");
        }
        
        var u = ListaUsuarios.Find(u => u.Email == email) ?? throw new ArgumentException("No existe un usuario asociado con ese correo");
        u.RestablecerContrasenaPorDefecto();
    }
}