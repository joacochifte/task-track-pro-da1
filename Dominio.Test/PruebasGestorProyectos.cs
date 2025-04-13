namespace Dominio.Test;

[TestClass]
public class PruebasGestorProyectos
{
    [TestMethod]
    public void CrearGestorProyectos()
    {
        GestorProyectos gp = new GestorProyectos();
        Assert.IsInstanceOfType<GestorProyectos>(gp);
    }

    [TestMethod]
    public void ObtenerListaProyectos()
    {
        GestorProyectos gp = new GestorProyectos();
        CollectionAssert.AreEqual(new List<Proyecto>(), gp.ListaProyectos);
    }
    
    [TestMethod]
    public void AgregarProyecto()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        
        GestorProyectos gp = new GestorProyectos();
        gp.AgregarProyecto(nombre, descripcion, fechaInicio);
        
        Assert.IsTrue(gp.ListaProyectos.Any(p => p.Nombre == nombre && p.Descripcion == descripcion && p.FechaInicio == fechaInicio));
    }
}