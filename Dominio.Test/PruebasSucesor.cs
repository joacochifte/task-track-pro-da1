using Dominio.Enums;

namespace Dominio.Test;

[TestClass]
public class PruebasSucesor
{
    [TestMethod]
    public void CrearDependencia()
    {
        var dep = new Sucesor();
        Assert.IsInstanceOfType<Sucesor>(dep);
    }

    [TestMethod]
    public void ObtenerTarea()
    {
        var dep = new Sucesor();
        Assert.IsNull(dep.Tarea);
    }

    [TestMethod]
    public void EstablecerTarea()
    {
        var dep = new Sucesor();
        var t = new Tarea();
        dep.Tarea = t;
        Assert.AreEqual(dep.Tarea, t);
    }

    [TestMethod]
    public void ObtenerTipoDependencia()
    {
        var dep = new Sucesor();
        Assert.AreEqual(TipoDependencia.FinalAInicio, dep.Tipo);
    }

    [TestMethod]
    public void EstablecerTipoDependencia()
    {
        var dep = new Sucesor();
        dep.Tipo = TipoDependencia.InicioAInicio;
        Assert.AreEqual(TipoDependencia.InicioAInicio, dep.Tipo);
    }
}