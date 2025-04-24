namespace Dominio.Test;

[TestClass]
public class PruebasGestorRecursos
{
    [TestMethod]
    public void CrearGestorRecursos()
    {
        var _gr = new GestorRecursos();
        Assert.IsInstanceOfType<GestorRecursos>(_gr);
    }
}