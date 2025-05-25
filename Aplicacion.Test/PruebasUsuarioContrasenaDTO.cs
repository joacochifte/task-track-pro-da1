namespace Aplicacion.Test;

public class PruebasUsuarioContrasenaDTO
{
    [TestMethod]
    public void CrearUsuarioContrasenaDTO()
    {
        UsuarioContrasenaDTO usuarioContrasena = new UsuarioContrasenaDTO();
        Assert.IsInstanceOfType<UsuarioContrasenaDTO>(usuarioContrasena);
    }
}