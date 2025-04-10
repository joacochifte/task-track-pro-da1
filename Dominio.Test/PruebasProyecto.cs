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
            "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA";
    }
}