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
    
    [TestMethod]
    public void AsignarNombre()
    {
        RecursoDTO recurso = new RecursoDTO();
        recurso.Nombre = "Nombre";
        Assert.AreEqual(recurso.Nombre, "Nombre");
    }
}