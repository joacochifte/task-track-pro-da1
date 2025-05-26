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
    
    [TestMethod]
    public void AsignarTitulo()
    {
        TareaResumenDTO tareaResumen = new TareaResumenDTO();
        tareaResumen.Titulo = "Título";
        Assert.AreEqual(tareaResumen.Titulo, "Título");
    }
}