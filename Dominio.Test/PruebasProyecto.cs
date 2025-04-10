namespace Dominio.Test;

[TestClass]
public class PruebasProyecto
{
    [TestMethod]
    public void CrearProyecto()
    {
        Proyecto p = new Proyecto();
        Assert.IsInstanceOfType<Proyecto>(p);
    }
}