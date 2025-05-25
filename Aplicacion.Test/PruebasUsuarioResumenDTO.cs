namespace Aplicacion.Test;

[TestClass]
public class PruebasUsuarioResumenDTO
{
    [TestMethod]
    public void CrearUsuarioResumenDTO()
    {
        UsuarioResumenDTO usuarioResumen = new UsuarioResumenDTO();
        Assert.IsInstanceOfType<UsuarioResumenDTO>(usuarioResumen);
    }
    
    [TestMethod]
    public void AsignarNombre()
    {
        UsuarioResumenDTO usuarioResumen = new UsuarioResumenDTO();
        usuarioResumen.Nombre = "Nombre";
        Assert.AreEqual(usuarioResumen.Nombre, "Nombre");
    }
}