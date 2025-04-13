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

    [TestMethod]
    public void ObtenerListaUsuarios()
    {
        GestorUsuarios gu = new GestorUsuarios();
        CollectionAssert.AreEqual(new List<Usuario>(), gu.ListaUsuarios);
    }
}