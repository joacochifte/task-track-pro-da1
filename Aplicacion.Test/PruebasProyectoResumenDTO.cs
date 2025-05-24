using Aplicacion;

namespace Aplicacion.Test;

[TestClass]
public class PruebasProyectoResumenDTO
{
    [TestMethod]
    public void CrearProyectoResumenDTO()
    {
        ProyectoResumenDTO proyectoResumen = new ProyectoResumenDTO();
        Assert.IsInstanceOfType<ProyectoResumenDTO>(proyectoResumen);
    }
    
    [TestMethod]
    public void AsignarNombre()
    {
        ProyectoResumenDTO proyectoResumen = new ProyectoResumenDTO();
        proyectoResumen.Nombre = "Nombre";
        Assert.AreEqual(proyectoResumen.Nombre, "Nombre");
    }
    
    [TestMethod]
    public void AsignarDescripcion()
    {
        ProyectoResumenDTO proyectoResumen = new ProyectoResumenDTO();
        proyectoResumen.Descripcion = "Descripcion";
        Assert.AreEqual(proyectoResumen.Descripcion, "Descripcion");
    }
    
    [TestMethod]
    public void AsignarFechaInicio()
    {
        ProyectoResumenDTO proyectoResumen = new ProyectoResumenDTO();
        var fechaActual = DateTime.Today;
        proyectoResumen.FechaInicio = fechaActual;
        Assert.AreEqual(proyectoResumen.FechaInicio, fechaActual);
    }
    
    [TestMethod]
    public void AsignarId()
    {
        ProyectoResumenDTO proyectoResumen = new ProyectoResumenDTO();
        var Id = 1;
        proyectoResumen.Id = 1;
        Assert.AreEqual(proyectoResumen.Id, 1);
    }
}