namespace Dominio.Test;

[TestClass]
public class PruebasRecurso
{
    [TestMethod]
    public void CrearRecurso()
    {
        var r = new Recurso();
    }

    [TestMethod]
    public void ObtenerNombrePorDefecto()
    {
        var r = new Recurso();
        Assert.AreEqual("Sin nombre", r.Nombre);
    }
}