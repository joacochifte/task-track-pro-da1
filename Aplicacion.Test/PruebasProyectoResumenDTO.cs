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
}