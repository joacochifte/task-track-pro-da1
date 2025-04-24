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

    [TestMethod]
    public void ObtenerListaRecursos()
    {
        var _gr = new GestorRecursos();
        CollectionAssert.AreEqual(new List<Recurso>(), _gr.Recursos);
    }
}