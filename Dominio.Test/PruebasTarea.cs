using Dominio;

namespace Dominio.Test;

[TestClass]
public class PruebasTarea
{
    [TestMethod]
    public void CrearTarea()
    {
        Tarea t = new Tarea();
        Assert.IsInstanceOfType(t, typeof(Tarea));
    }

    [TestMethod]
    public void AsignarTituloTarea()
    {
        Tarea t = new Tarea();
        t.Titulo = "Tarea 1";
        Assert.AreEqual(t.Titulo, "Tarea 1");
    }
    
    [TestMethod]
    public void AsignarDescripcionTarea()
    {
        Tarea t = new Tarea();
        t.Descripcion = "Se debe de utilizar unicamente el color rojo";
        Assert.AreEqual(t.Descripcion, "Se debe de utilizar unicamente el color rojo");
    }
    
    [TestMethod]
    public void AsignarFechaInicioTarea()
    {
        Tarea t = new Tarea();
        t.FechaInicio = (2025, 04, 13) ;
        Assert.AreEqual(t.FechaInicio, (2025, 04, 13));
    }
}