using Dominio.Excepciones;

namespace Dominio;

public class GestorUsuarios
{
    private Usuario? _usuarioLoggeado = null;
    public List<Usuario> ListaUsuarios { get; } = [];

    public void AgregarUsuario(string nombre, string apellido, string email, DateTime fechaNac, string contrasena)
    {
        if (ListaUsuarios.Any(u => u.Email == email))
        {
            throw new MailYaExisteException(email);
        }
        var usuario = new Usuario(nombre, apellido, email, fechaNac, contrasena);
        ListaUsuarios.Add(usuario);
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
        var u = new Usuario(nombre, apellido, email, fechaNac, contrasena);
        u.EsAdminSistema = true;
        ListaUsuarios.Add(u);
    }
}