using Dominio;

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
    
    [TestMethod]
    public void AsignarEstado()
    {
        TareaResumenDTO tareaResumen = new TareaResumenDTO();
        tareaResumen.Estado = EstadoTarea.Pendiente;
        Assert.AreEqual(tareaResumen.Estado, EstadoTarea.Pendiente);
    }
    
    [TestMethod]
    public void AsignarDuracion()
    {
        TareaResumenDTO tareaResumen = new TareaResumenDTO();
        tareaResumen.Duracion = 2;
        Assert.AreEqual(tareaResumen.Duracion, 2);
    }
}