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
}