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
}