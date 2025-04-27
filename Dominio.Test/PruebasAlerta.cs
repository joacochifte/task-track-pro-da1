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
}