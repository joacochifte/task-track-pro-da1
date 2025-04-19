namespace Dominio.Test;

[TestClass]
public class PruebasDependencia
{
    [TestMethod]
    public void CrearDependencia()
    {
        var dep = new Dependencia();
        Assert.IsInstanceOfType<Dependencia>(dep);
    }

    [TestMethod]
    public void ObtenerTarea()
    {
        var dep = new Dependencia();
        Assert.IsNull(dep.Tarea);
    }

    [TestMethod]
    public void EstablecerTarea()
    {
        var dep = new Dependencia();
        var t = new Tarea();
        dep.Tarea = t;
        Assert.AreEqual(dep.Tarea, t);
    }

    [TestMethod]
    public void ObtenerTipoDependencia()
    {
        var dep = new Dependencia();
        Assert.AreEqual(0, dep.Tipo);
    }

    [TestMethod]
    public void EstablecerTipoDependencia()
    {
        var dep = new Dependencia();
        dep.Tipo = 1;
        Assert.AreEqual(1, dep.Tipo);
    }
}