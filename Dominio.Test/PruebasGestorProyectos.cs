namespace Dominio.Test;

[TestClass]
public class PruebasGestorProyectos
{
    [TestMethod]
    public void CrearGestorProyectos()
    {
        GestorProyectos gp = new GestorProyectos();
        Assert.IsInstanceOfType<GestorProyectos>(gp);
    }
    
    [TestMethod]
    public void ObtenerListaProyectos()
    {
        GestorProyectos gp = new GestorProyectos();
        CollectionAssert.AreEqual(new List<Proyecto>(), gp.ListaProyectos);
    }
}