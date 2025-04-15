using Dominio.Excepciones;

namespace Dominio.Test;

[TestClass]
public class PruebasGestorUsuarios
{
    private GestorUsuarios gu;
    
    [TestInitialize]
    public void Setup()
    {
        gu = new GestorUsuarios();
    }
    
    [TestMethod]
    public void CrearGestorUsuario()
    {
        Assert.IsInstanceOfType<GestorUsuarios>(gu);
    }

    [TestMethod]
    public void ObtenerListaUsuarios()
    {
        CollectionAssert.AreEqual(new List<Usuario>(), gu.ListaUsuarios);
    }
    
    [TestMethod]
    public void ObtenerUsuarioLoggeadoRetornaNullSiNoHaySesionActiva()
    {
        Assert.IsNull(gu.ObtenerUsuarioLoggeado());
    }

    [TestMethod]
    [ExpectedException(typeof(CredencialesInvalidasException))]
    public void IniciarSesionConMailInvalido()
    {
        gu.IniciarSesion("no@existe.com", "Contraseña_Prueba1");
    }
    
    [TestMethod]
    public void AgregarAdministrador()
    {
        gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Inicial1");
        gu.IniciarSesion("mail@prueba.com", "Contraseña_Inicial1");
        var u = gu.ObtenerUsuarioLoggeado();
        Assert.IsTrue(u.EsAdminSistema);
    }
    
    [TestMethod]
    public void IniciarSesion()
    {
        gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Prueba1");
        gu.IniciarSesion("mail@prueba.com", "Contraseña_Prueba1");
        Assert.AreEqual(new Usuario("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Prueba1"),gu.ObtenerUsuarioLoggeado());
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void AgregarAdministradorSiNoEsElPrimero()
    {
        gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Inicial1");
        // Solo el primer administrador es permitido agregarse sin estar loggeado como administrador.
        gu.AgregarAdministrador("Nombre2", "Apellido2", "mail2@prueba.com", DateTime.Now, "Contraseña_Inicial2");
    }
    
    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void CrearUsuario()
    {
        var nombre = "Nombre";
        var apellido = "Apellido";
        var email = "prueba@mail.com";
        var fechaNac = DateTime.Now;
        var contrasena = "Contraseña_Inicial1";
        
        gu.AgregarUsuario(nombre, apellido, email, fechaNac, contrasena);
    }

    [TestMethod]
    public void AdministradorPuedeCrearUsuario()
    {
        gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Prueba1");
        gu.IniciarSesion("mail@prueba.com", "Contraseña_Prueba1");
        
        gu.AgregarUsuario("Nombre", "Apellido", "mail2@prueba.com", DateTime.Now, "Contraseña_Inicial1");
        CollectionAssert.Contains(gu.ListaUsuarios, new Usuario("Nombre", "Apellido", "mail2@prueba.com", DateTime.Now, "Contraseña_Inicial1"));
    }

    [TestMethod]
    [ExpectedException(typeof(MailYaExisteException))]
    public void CrearUsuarioConMailYaExistente()
    {
        // Agrego admin para que pueda crear los usuarios
        gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Inicial1");
        gu.IniciarSesion("mail@prueba.com", "Contraseña_Inicial1");
        
        gu.AgregarUsuario("Nombnre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Inicial1");
        gu.AgregarUsuario("Nombre2", "Apellido2", "mail@prueba.com", DateTime.Now, "Contraseña_Inicial2");
    }
    
    [TestMethod]
    [ExpectedException(typeof(CredencialesInvalidasException))]
    public void IniciarSesionConContrasenaInvalida()
    {
        // Agrego admin para que pueda agregar el usuario
        gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", DateTime.Now, "Contraseña_Inicial1");
        gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Prueba1");
        gu.IniciarSesion("mail@prueba.com", "Contraseña_Incorrecta1");
    }

    [TestMethod]
    public void AdministradorPuedeResetearContrasena()
    {
        gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", DateTime.Now, "Contraseña_Inicial1");
        gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Prueba1");
        string nuevaContrasena = gu.ResetearContrasena("mail@prueba.com");
        gu.IniciarSesion("mail@prueba.com", nuevaContrasena);
        Assert.IsTrue(gu.ObtenerUsuarioLoggeado().ComprobarContrasena(nuevaContrasena));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AdministradorReseteaContrasenaDeMailNoExistente()
    {
        gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", DateTime.Now, "Contraseña_Inicial1");
        gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        gu.ResetearContrasena("mail@prueba.com");
    }

    [TestMethod]
    public void AdministradorPuedeBorrarUsuario()
    {
        gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", DateTime.Now, "Contraseña_Inicial1");
        gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Prueba1");
        gu.EliminarUsuario("mail@prueba.com");
        CollectionAssert.DoesNotContain(gu.ListaUsuarios, new Usuario("", "", "mail@prueba.com", DateTime.Now, "Contraseña_Prueba1"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void BorrarUsuarioConMailNoExistente()
    {
        gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", DateTime.Now, "Contraseña_Inicial1");
        gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        gu.EliminarUsuario("mail@prueba.com");
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void BorrarUsuarioSinAdminLoggeado()
    {
        gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", DateTime.Now, "Contraseña_Inicial1");
        gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Prueba1");
        gu.IniciarSesion("mail@prueba.com", "Contraseña_Prueba1");
        
        gu.EliminarUsuario("mail@prueba.com");
    }
}