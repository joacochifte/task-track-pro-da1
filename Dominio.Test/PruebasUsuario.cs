using Dominio;

namespace Dominio.Test;

[TestClass]
public class PruebasUsuario
{
    [TestMethod]
    public void CrearUsuario()
    {
        Usuario u = new Usuario();
        Assert.IsInstanceOfType(u, typeof(Usuario));
    }
}