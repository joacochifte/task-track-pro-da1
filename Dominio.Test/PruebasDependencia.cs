using Dominio.Enums;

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
        Assert.AreEqual(TipoDependencia.FinalAInicio, dep.Tipo);
    }

    [TestMethod]
    public void EstablecerTipoDependencia()
    {
        var dep = new Dependencia();
        dep.Tipo = TipoDependencia.InicioAInicio;
        Assert.AreEqual(TipoDependencia.InicioAInicio, dep.Tipo);
    }
}