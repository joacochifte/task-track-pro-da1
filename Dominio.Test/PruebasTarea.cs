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
}