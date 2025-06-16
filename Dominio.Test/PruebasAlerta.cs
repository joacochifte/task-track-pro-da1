namespace Dominio.Test;

[TestClass]
public class PruebasAlerta
{
    private Alerta _a;
    
    [TestInitialize]
    public void Setup()
    {
        _a = new Alerta();
    }
    
    [TestMethod]
    public void CrearAlerta()
    {
        Assert.IsInstanceOfType<Alerta>(_a);
    }

    [TestMethod]
    public void ObtenerVistaPorDefectoEnFalso()
    {
        Assert.IsFalse(_a.Vista);
    }

    [TestMethod]
    public void MarcarComoVista()
    {
        _a.Vista = true;
        Assert.IsTrue(_a.Vista);
    }

    [TestMethod]
    public void ObtenerTituloPorDefecto()
    {
        Assert.AreEqual("Sin título", _a.Titulo);
    }

    [TestMethod]
    public void ModificarTitulo()
    {
        _a.Titulo = "Nuevo título";
        Assert.AreEqual("Nuevo título", _a.Titulo);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TituloNoPuedeSerVacio()
    {
        _a.Titulo = "";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TituloNoPuedeSerEspaciosVacios()
    {
        _a.Titulo = "     ";
    }

    [TestMethod]
    public void ObtenerMensajePorDefecto()
    {
        Assert.AreEqual("", _a.Mensaje);
    }

    [TestMethod]
    public void ModificarMensaje()
    {
        _a.Mensaje = "Nuevo mensaje";
        Assert.AreEqual("Nuevo mensaje", _a.Mensaje);
    }
    
    [TestMethod]
    public void EqualsRetornaTrueConTitulosIguales()
    {
        var a2 = new Alerta();
        
        Assert.IsTrue(_a.Equals(a2));
    }

    [TestMethod]
    public void EqualsRetornaFalseConTitulosDistintos()
    {
        var a2 = new Alerta();
        a2.Titulo = "Otro título";
        Assert.IsFalse(_a.Equals(a2));
    }

    [TestMethod]
    public void ObtenerHashCodeDeAlerta()
    {
        Assert.IsInstanceOfType<int>(_a.GetHashCode());
    }

    [TestMethod]
    public void ObtenerIdPorDefecto()
    {
        Assert.AreEqual(0, _a.Id);
    }

    [TestMethod]
    public void EstablecerId()
    {
        const int idAsignado = 1;
        _a.Id = idAsignado;
        Assert.AreEqual(idAsignado, _a.Id);
    }

    [TestMethod]
    public void EqualsEsFalsoCuandoSeComparaConNull()
    {
        Assert.IsFalse(_a.Equals(null));
    }
}