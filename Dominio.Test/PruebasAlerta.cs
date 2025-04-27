namespace Dominio.Test;

[TestClass]
public class PruebasAlerta
{
    [TestMethod]
    public void CrearAlerta()
    {
        var a = new Alerta();
        Assert.IsInstanceOfType<Alerta>(a);
    }

    [TestMethod]
    public void ObtenerVistaPorDefectoEnFalso()
    {
        var a = new Alerta();
        Assert.IsFalse(a.Vista);
    }

    [TestMethod]
    public void MarcarComoVista()
    {
        var a = new Alerta();
        a.Vista = true;
        Assert.IsTrue(a.Vista);
    }
}