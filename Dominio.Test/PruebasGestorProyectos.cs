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
}