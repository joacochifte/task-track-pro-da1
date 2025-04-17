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
    
    [TestMethod]
    public void AsignarUsuario()
    {
        AsignacionUsuarioProyecto aup = new AsignacionUsuarioProyecto();
        Usuario u = new Usuario();
        
        aup.Usuario = u;
        
        Assert.AreSame(aup.Usuario, u);
    }
}