namespace Dominio.Test;

[TestClass]
public class PruebasAsignacionUsuarioProyecto
{
    [TestMethod]
    public void CrearAsignacionUsuarioProyecto()
    {
        AsignacionUsuarioProyecto aup = new AsignacionUsuarioProyecto();
        Assert.IsInstanceOfType<AsignacionUsuarioProyecto>(aup);
    }
}