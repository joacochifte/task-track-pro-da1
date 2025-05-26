namespace Aplicacion.Test;

[TestClass]
public class PruebasTareaResumenDTO
{
    [TestMethod]
    public void CrearTareaResumenDTO()
    {
        TareaResumenDTO tareaResumen = new TareaResumenDTO();
        Assert.IsInstanceOfType<TareaResumenDTO>(tareaResumen);
    }
}