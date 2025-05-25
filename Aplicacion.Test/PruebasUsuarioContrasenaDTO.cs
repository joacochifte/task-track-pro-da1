namespace Aplicacion.Test;

[TestClass]
public class PruebasUsuarioContrasenaDTO
{
    [TestMethod]
    public void CrearUsuarioContrasenaDTO()
    {
        UsuarioContrasenaDTO usuarioContrasena = new UsuarioContrasenaDTO();
        Assert.IsInstanceOfType<UsuarioContrasenaDTO>(usuarioContrasena);
    }
    
    [TestMethod]
    public void AsignarContrasenaAnterior()
    {
        UsuarioContrasenaDTO usuarioContrasena = new UsuarioContrasenaDTO();
        usuarioContrasena.ContrasenaAnterior = "Usuario123!";
        Assert.AreEqual(usuarioContrasena.ContrasenaAnterior, "Usuario123!");
    }
    
    [TestMethod]
    public void AsignarContrasenaNueva()
    {
        UsuarioContrasenaDTO usuarioContrasena = new UsuarioContrasenaDTO();
        usuarioContrasena.ContrasenaNueva = "Usuario124!";
        Assert.AreEqual(usuarioContrasena.ContrasenaNueva, "Usuario124!");
    }
}