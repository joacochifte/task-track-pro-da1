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
    
    [TestMethod]
    public void AsignarFechaInicio()
    {
        CrearProyectoDTO proyecto = new CrearProyectoDTO();
        var fechaActual = DateTime.Today;
        proyecto.FechaInicio = fechaActual;
        Assert.AreEqual(proyecto.FechaInicio, fechaActual);
    }
    
    [TestMethod]
    public void AsignarUsuarioAdminId()
    {
        CrearProyectoDTO proyecto = new CrearProyectoDTO();
        proyecto.UsuarioAdminId = 1;
        Assert.AreEqual(proyecto.UsuarioAdminId, 1);
    }
}