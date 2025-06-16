using Dominio.Enums;

namespace DTO.Test;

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
        tareaResumen.DuracionEnHoras = 2;
        Assert.AreEqual(tareaResumen.DuracionEnHoras, 2);
    }
    
    [TestMethod]
    public void AsignarHolgura()
    {
        TareaResumenDTO tareaResumen = new TareaResumenDTO();
        tareaResumen.Holgura = 2;
        Assert.AreEqual(tareaResumen.Holgura, 2);
    }
    
    [TestMethod]
    public void AsignarComienzoMasTardio()
    {
        TareaResumenDTO tareaResumen = new TareaResumenDTO();
        tareaResumen.ComienzoMasTardio = 2;
        Assert.AreEqual(tareaResumen.ComienzoMasTardio, 2);
    }
    
    [TestMethod]
    public void AsignarComienzoMasTemprano()
    {
        TareaResumenDTO tareaResumen = new TareaResumenDTO();
        tareaResumen.ComienzoMasTemprano = 1;
        Assert.AreEqual(tareaResumen.ComienzoMasTemprano, 1);
    }
    
    [TestMethod]
    public void AsignarAtrasada()
    {
        TareaResumenDTO tareaResumen = new TareaResumenDTO();
        tareaResumen.Atrasada = false;
        Assert.AreEqual(tareaResumen.Atrasada, false);
    }
    
    [TestMethod]
    public void AsignarId()
    {
        TareaResumenDTO tareaResumen = new TareaResumenDTO();
        tareaResumen.Id = 1;
        Assert.AreEqual(tareaResumen.Id, 1);
    }
}