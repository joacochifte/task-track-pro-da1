namespace Gestores.Test;

[TestClass]
public class PruebasGestorTareas
{
    [TestMethod]
    public void CrearGestorTareas()
    {
        GestorTareas gestorTareas = new GestorTareas();
        Assert.IsInstanceOfType<GestorTareas>(gestorTareas);
    }
}