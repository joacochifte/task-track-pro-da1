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
    
}