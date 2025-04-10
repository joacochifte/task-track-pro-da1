namespace Dominio.Test;

[TestClass]
public class PruebasProyecto
{
    [TestMethod]
    public void TestMethod1()
    {
        Proyecto p = new Proyecto();
        Assert.IsInstanceOfType<Proyecto>(p);
    }
}