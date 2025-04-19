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
    
    [TestMethod]
    public void ConstructorConParametros()
    {
        var usuario = new Usuario();
        var proyecto = new  Proyecto();
        
        AsignacionUsuarioProyecto aup1 = new AsignacionUsuarioProyecto();
        aup1.Usuario = usuario;
        aup1.Proyecto = proyecto;
        aup1.Rol = Rol.AdministradorProyecto;
        
        AsignacionUsuarioProyecto aup2 = new AsignacionUsuarioProyecto(usuario, proyecto, Rol.AdministradorProyecto);
        Assert.IsTrue(aup1.Usuario == aup2.Usuario && aup1.Proyecto == aup2.Proyecto && aup1.Rol == aup2.Rol);
    }
    
    [TestMethod]
    public void ConstructorAgregaAsignacionEnListaDeProyecto()
    {
        var usuario = new Usuario();
        var proyecto = new  Proyecto();
        
        AsignacionUsuarioProyecto aup = new AsignacionUsuarioProyecto(usuario, proyecto, Rol.AdministradorProyecto);
        
        Assert.IsTrue(aup.Proyecto.ListaAsignaciones.Any(a => a.Usuario == usuario && a.Proyecto == proyecto && a.Rol == Rol.AdministradorProyecto));
    }
    
    [TestMethod]
    public void ConstructorAgregaAsignacionEnListaDeUsuario()
    {
        var usuario = new Usuario();
        var proyecto = new  Proyecto();
        
        AsignacionUsuarioProyecto aup = new AsignacionUsuarioProyecto(usuario, proyecto, Rol.AdministradorProyecto);
        
        Assert.IsTrue(aup.Usuario.ListaAsignaciones.Any(a => a.Usuario == usuario && a.Proyecto == proyecto && a.Rol == Rol.AdministradorProyecto));
    }
    
    [TestMethod]
    public void AsignacionesIguales()
    {
        var usuario = new Usuario();
        var proyecto = new Proyecto();
        Rol rol = Rol.AdministradorProyecto;
        AsignacionUsuarioProyecto aup1 = new AsignacionUsuarioProyecto(usuario, proyecto, rol);
        AsignacionUsuarioProyecto aup2 = new AsignacionUsuarioProyecto(usuario, proyecto, rol);

        Assert.IsTrue(aup1.Equals(aup2));
    }
    
    [TestMethod]
    public void AsignacionDiferenteANull()
    {
        var usuario = new Usuario();
        var proyecto = new Proyecto();
        Rol rol = Rol.AdministradorProyecto;
        AsignacionUsuarioProyecto aup = new AsignacionUsuarioProyecto(usuario, proyecto, rol);
        Assert.IsFalse(aup.Equals(null));
    }
    
    [TestMethod]
    public void AsignacionDiferenteAInstanciaDeOtraClase()
    {
        var usuario = new Usuario();
        var proyecto = new Proyecto();
        Rol rol = Rol.AdministradorProyecto;
        var recurso = new Recurso();
        
        AsignacionUsuarioProyecto aup = new AsignacionUsuarioProyecto(usuario, proyecto, rol);
        
        Assert.IsFalse(aup.Equals(recurso));
    }
    
    [TestMethod]
    public void AsignacionesConUsuarioDiferenteSonDiferentes()
    {
        var usuario1 = new Usuario("juan", "perez",  "juan@gmail.com", DateTime.Today, "Abcd1234*");
        var usuario2 = new Usuario("marcos", "gonzalez",  "marcos@gmail.com", DateTime.Today, "Abcd1234*");
        var proyecto = new Proyecto();
        Rol rol = Rol.AdministradorProyecto;
        
        AsignacionUsuarioProyecto aup1 = new AsignacionUsuarioProyecto(usuario1, proyecto, rol);
        AsignacionUsuarioProyecto aup2 = new AsignacionUsuarioProyecto(usuario2, proyecto, rol);
        
        Assert.IsFalse(aup1.Equals(aup2));
    }
    
    [TestMethod]
    public void AsignacionesConProyectoDiferenteSonDiferentes()
    {
        var usuario = new Usuario("juan", "perez",  "juan@gmail.com", DateTime.Today, "Abcd1234*");
        var proyecto1 = new Proyecto("Proyecto 1", "descripción", DateTime.Today);
        var proyecto2 = new Proyecto("Proyecto 2", "descripción", DateTime.Today);
        Rol rol = Rol.AdministradorProyecto;
        
        AsignacionUsuarioProyecto aup1 = new AsignacionUsuarioProyecto(usuario, proyecto1, rol);
        AsignacionUsuarioProyecto aup2 = new AsignacionUsuarioProyecto(usuario, proyecto2, rol);
        
        Assert.IsFalse(aup1.Equals(aup2));
    }
    
    [TestMethod]
    public void AsignacionesConRolesDiferenteSonDiferentes()
    {
        var usuario = new Usuario("juan", "perez",  "juan@gmail.com", DateTime.Today, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto 1", "descripción", DateTime.Today);
        Rol rol1 = Rol.AdministradorProyecto;
        Rol rol2 = Rol.MiembroProyecto;
        
        AsignacionUsuarioProyecto aup1 = new AsignacionUsuarioProyecto(usuario, proyecto, rol1);
        AsignacionUsuarioProyecto aup2 = new AsignacionUsuarioProyecto(usuario, proyecto, rol2);
        
        Assert.IsFalse(aup1.Equals(aup2));
    }
}