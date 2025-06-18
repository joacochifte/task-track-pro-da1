namespace Dominio.Test;

[TestClass]
public class PruebasDependencia
{
    private Dependencia _dependencia;
    
    [TestInitialize]
    public void Setup()
    {
        _dependencia = new Dependencia();
    }

    [TestMethod]
    public void InstanciarDependencia()
    {
        Assert.IsInstanceOfType<Dependencia>(_dependencia);
    }

    [TestMethod]
    public void ObtenerIdPorDefecto()
    {
        Assert.AreEqual(0, _dependencia.Id);
    }

    [TestMethod]
    public void EstablecerId()
    {
        const int idAsignado = 1;
        _dependencia.Id = idAsignado;
        Assert.AreEqual(idAsignado, _dependencia.Id);
    }

    [TestMethod]
    public void ObtenerTareaIdPorDefecto()
    {
        Assert.AreEqual(0, _dependencia.TareaId);
    }

    [TestMethod]
    public void EstablecerTareaId()
    {
        const int idAsignado = 1;
        _dependencia.TareaId = idAsignado;
        Assert.AreEqual(idAsignado, _dependencia.TareaId);
    }

    [TestMethod]
    public void ObtenerTareaSucesoraIdPorDefecto()
    {
        Assert.AreEqual(0, _dependencia.TareaSucesoraId);
    }

    [TestMethod]
    public void EstablecerTareaSucesoraId()
    {
        const int idAsignado = 1;
        _dependencia.TareaSucesoraId = 1;
        Assert.AreEqual(idAsignado, _dependencia.TareaSucesoraId);
    }
}