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
}