namespace Aplicacion.Test;

[TestClass]
public class PruebasRecursoDTO
{
    [TestMethod]
    public void CrearRecursoDTO()
    {
        RecursoDTO recurso = new RecursoDTO();
        Assert.IsInstanceOfType<RecursoDTO>(recurso);
    }
}