using Dominio.Excepciones;

namespace Dominio;

public class GestorUsuarios
{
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
    }

    public Usuario ObtenerUsuarioLoggeado()
    {
        return new Usuario("", "", "mail@prueba.com", DateTime.Now, "Contraseña_Prueba1");
    }
}