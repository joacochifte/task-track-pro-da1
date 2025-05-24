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
}