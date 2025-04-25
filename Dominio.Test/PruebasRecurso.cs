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
    
    [TestMethod]
    public void ModificarNombre()
    {
        var r = new Recurso();
        r.Nombre = "Otro nombre";
        Assert.AreEqual("Otro nombre", r.Nombre);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NombreNoPuedeSerVacio()
    {
        var r = new Recurso();
        r.Nombre = "";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NombreNoPuedeSerNull()
    {
        var r = new Recurso();
        r.Nombre = null;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NombreNoPuedeSerEspacios()
    {
        var r = new Recurso();
        r.Nombre = "  ";
    }

    [TestMethod]
    public void ObtenerTipoPorDefecto()
    {
        var r = new Recurso();
        Assert.AreEqual("Sin tipo", r.Tipo);
    }

    [TestMethod]
    public void ModificarTipo()
    {
        var r = new Recurso();
        r.Tipo = "Humano";
        Assert.AreEqual("Humano", r.Tipo);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TipoNoPuedeSerVacio()
    {
        var r = new Recurso();
        r.Tipo = "";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TipoNoPuedeSerNull()
    {
        var r = new Recurso();
        r.Tipo = null;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TipoNoPuedeSerEspacios()
    {
        var r = new Recurso();
        r.Tipo = "  ";
    }

    [TestMethod]
    public void ObtenerDescripcionPorDefecto()
    {
        var r = new Recurso();
        Assert.AreEqual("", r.Descripcion);
    }

    [TestMethod]
    public void ModificarDescripcion()
    {
        var r = new Recurso();
        r.Descripcion = "Otra descripción";
        Assert.AreEqual("Otra descripción", r.Descripcion);
    }
    
    [TestMethod]
    public void Test_Recurso_Equals_Y_GetHashCode()
    {
        var recurso1 = new Recurso { Nombre = "Empleado 1", Tipo = "Humano" };
        var recurso2 = new Recurso { Nombre = "Empleado 1", Tipo = "Humano" };
        var recurso3 = new Recurso { Nombre = "Empleado 2", Tipo = "Humano" };
        
        Assert.IsTrue(recurso1.Equals(recurso2));
        Assert.IsFalse(recurso1.Equals(recurso3));
        Assert.AreEqual(recurso1.GetHashCode(), recurso2.GetHashCode());
        Assert.AreNotEqual(recurso1.GetHashCode(), recurso3.GetHashCode());
    }

    [TestMethod]
    public void Recurso_Es_Exclusivo_Por_Defecto()
    {
        var r = new Recurso();
        Assert.IsTrue(r.EsExclusivo());
    }
}