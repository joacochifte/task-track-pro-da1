namespace Aplicacion.Test;

[TestClass]
public class PruebasCrearProyectoDTO
{
    [TestMethod]
    public void CrearCrearProyectoDTO()
    {
        CrearProyectoDTO proyecto = new CrearProyectoDTO();
        Assert.IsInstanceOfType<CrearProyectoDTO>(proyecto);
    }
    
    [TestMethod]
    public void AsignarNombre()
    {
        CrearProyectoDTO proyecto = new CrearProyectoDTO();
        proyecto.Nombre = "Nombre";
        Assert.AreEqual(proyecto.Nombre, "Nombre");
    }
    
    [TestMethod]
    public void AsignarDescripcion()
    {
        CrearProyectoDTO proyecto = new CrearProyectoDTO();
        proyecto.Descripcion = "Descripcion";
        Assert.AreEqual(proyecto.Descripcion, "Descripcion");
    }
}