using Dominio.Enums;

namespace Dominio.Test;

[TestClass]
public class PruebasSucesor
{
    private Sucesor _sucesor;
    
    [TestInitialize]
    public void Setup()
    {
        _sucesor = new Sucesor();
    }
    
    [TestMethod]
    public void CrearSucesor()
    {
        Assert.IsInstanceOfType<Sucesor>(_sucesor);
    }

    [TestMethod]
    public void ObtenerTarea()
    {
        Assert.IsNull(_sucesor.Tarea);
    }

    [TestMethod]
    public void EstablecerTarea()
    {
        var t = new Tarea();
        _sucesor.Tarea = t;
        Assert.AreEqual(_sucesor.Tarea, t);
    }

    [TestMethod]
    public void ObtenerTipoDependencia()
    {
        Assert.AreEqual(TipoDependencia.FinalAInicio, _sucesor.Tipo);
    }

    [TestMethod]
    public void EstablecerTipoDependencia()
    {
        _sucesor.Tipo = TipoDependencia.InicioAInicio;
        Assert.AreEqual(TipoDependencia.InicioAInicio, _sucesor.Tipo);
    }

    [TestMethod]
    public void ObtenerIdPorDefecto()
    {
        Assert.AreEqual(0, _sucesor.Id);
    }

    [TestMethod]
    public void EstablecerId()
    {
        const int idAsignado = 1;
        _sucesor.Id = idAsignado;
        Assert.AreEqual(idAsignado, _sucesor.Id);
    }

    [TestMethod]
    public void ObtenerTareaIdPorDefecto()
    {
        Assert.AreEqual(0, _sucesor.TareaId);
    }

    [TestMethod]
    public void EstablecerTareaId()
    {
        const int idAsignado = 1;
        _sucesor.TareaId = idAsignado;
        Assert.AreEqual(idAsignado, _sucesor.TareaId);
    }

    [TestMethod]
    public void ObtenerTareaPredecesoraIdPorDefecto()
    {
        Assert.AreEqual(0, _sucesor.Id);
    }

    [TestMethod]
    public void EstablecerTareaPredecesoraId()
    {
        const int idAsignado = 1;
        _sucesor.TareaPredecesoraId = idAsignado;
        Assert.AreEqual(idAsignado, _sucesor.TareaPredecesoraId);
    }
}