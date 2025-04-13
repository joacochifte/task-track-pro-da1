namespace Dominio.Test;

[TestClass]
public class PruebasGestorUsuarios
{
    [TestMethod]
    public void CrearGestorUsuario()
    {
        GestorUsuarios gu = new GestorUsuarios();
        Assert.IsInstanceOfType<GestorUsuarios>(gu);
    }
}