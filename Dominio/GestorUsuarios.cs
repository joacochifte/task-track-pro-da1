namespace Dominio;

public class GestorUsuarios
{
    public List<Usuario> ListaUsuarios { get; } = [];

    public void AgregarUsuario(string nombre, string apellido, string email, DateTime fechaNac, string contrasena)
    {
        var usuario = new Usuario(nombre, apellido, email, fechaNac, contrasena);
        ListaUsuarios.Add(usuario);
    }
}