using Dominio;

namespace Gestores.Interfaces;

public interface IGestorUsuarios
{
    public List<Usuario> Usuarios { get; }
    
    public void AgregarUsuario(string nombre, string apellido, string email, DateTime fechaNacimiento,
        string contrasena);

    public void AgregarAdministrador(string nombre, string apellido, string email, DateTime fechaNacimiento,
        string contrasena);

    public void IniciarSesion(string email, string contrasena);

    public void CerrarSesion();

    public Usuario? ObtenerUsuarioLoggeado();
    
    public string ResetearContrasena(string email);

    public void RestablecerContrasenaPorDefecto(string email);
    
    public void EliminarUsuario(string email);

    public Usuario ObtenerUsuarioPorId(int id);

    public void ModificarNombre(string email, string nuevoNombre);

    public void ModificarApellido(string email, string nuevoApellido);

    public void ModificarEmail(string antiguoEmail, string nuevoEmail);

    public bool HayUsuarios();
}