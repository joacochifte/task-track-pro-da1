namespace Dominio.Test;

[TestClass]
public class PruebasGestorRecursos
{
    private GestorRecursos _gr;
    
    [TestInitialize]
    public void Setup()
    {
        _gr = new GestorRecursos();
    }
    
    [TestMethod]
    public void CrearGestorRecursos()
    {
        Assert.IsInstanceOfType<GestorRecursos>(_gr);
    }

    [TestMethod]
    public void ObtenerListaRecursos()
    {
        CollectionAssert.AreEqual(new List<Recurso>(), _gr.Recursos);
    }
}