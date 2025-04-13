namespace Dominio.Test;

[TestClass]
public class PruebasProyecto
{
    [TestMethod]
    public void CrearProyecto()
    {
        Proyecto p = new Proyecto();
        Assert.IsInstanceOfType<Proyecto>(p);
    }
    
    [TestMethod]
    public void AsignarNombre()
    {
        Proyecto p = new Proyecto();
        p.Nombre = "Nombre";
        Assert.AreEqual(p.Nombre, "Nombre");
    }

    [TestMethod]
    public void AsignarDescripcion()
    {
        Proyecto p = new Proyecto();
        p.Descripcion = "Descripcion";
        Assert.AreEqual(p.Descripcion, "Descripcion");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AsignarDescripcionMayora400()
    {
        Proyecto p = new Proyecto();
        p.Descripcion =
            new string('A', 401);
    }
    
    [TestMethod]
    public void AsignarFechaInicio()
    {
        Proyecto p = new Proyecto();
        var fechaActual = DateTime.Today;
        p.FechaInicio = fechaActual;
        Assert.AreEqual(p.FechaInicio, fechaActual);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AsignarFechaInicioPasada()
    {
        Proyecto p = new Proyecto();
        p.FechaInicio = DateTime.Today.AddDays(-1);
    }
}