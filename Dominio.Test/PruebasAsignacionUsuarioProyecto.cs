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
    
    [TestMethod]
    public void AsignarProyecto()
    {
        AsignacionUsuarioProyecto aup = new AsignacionUsuarioProyecto();
        Proyecto p = new Proyecto();
        
        aup.Proyecto = p;
        
        Assert.AreSame(aup.Proyecto, p);
    }
    
    [TestMethod]
    public void AsignarRolMiembroProyecto()
    {
        AsignacionUsuarioProyecto aup = new AsignacionUsuarioProyecto();
        
        aup.Rol = Rol.MiembroProyecto;
        
        Assert.AreEqual(aup.Rol, Rol.MiembroProyecto);
    }
    
    [TestMethod]
    public void AsignarRolAdministradorProyecto()
    {
        AsignacionUsuarioProyecto aup = new AsignacionUsuarioProyecto();
        
        aup.Rol = Rol.AdministradorProyecto;
        
        Assert.AreEqual(aup.Rol, Rol.AdministradorProyecto);
    }
}