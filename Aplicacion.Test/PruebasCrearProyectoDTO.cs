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
}