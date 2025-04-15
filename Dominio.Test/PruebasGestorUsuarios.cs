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
    public void CrearUsuario()
    {
        var nombre = "Nombre";
        var apellido = "Apellido";
        var email = "prueba@mail.com";
        var fechaNac = DateTime.Now;
        var contrasena = "Contraseña_Inicial1";
        
        gu.AgregarUsuario(nombre, apellido, email, fechaNac, contrasena);
        CollectionAssert.Contains(gu.ListaUsuarios, new Usuario(nombre, apellido, email, fechaNac, contrasena));
    }

    [TestMethod]
    [ExpectedException(typeof(MailYaExisteException))]
    public void CrearUsuarioConMailYaExistente()
    {
        gu.AgregarUsuario("Nombnre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Inicial1");
        gu.AgregarUsuario("Nombre2", "Apellido2", "mail@prueba.com", DateTime.Now, "Contraseña_Inicial2");
    }

    [TestMethod]
    public void IniciarSesion()
    {
        gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Prueba1");
        gu.IniciarSesion("mail@prueba.com", "Contraseña_Prueba1");
        Assert.AreEqual(new Usuario("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Prueba1"),gu.ObtenerUsuarioLoggeado());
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
    [ExpectedException(typeof(CredencialesInvalidasException))]
    public void IniciarSesionConContrasenaInvalida()
    {
        gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Prueba1");
        gu.IniciarSesion("mail@prueba.com", "Contraseña_Incorrecta1");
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
    [ExpectedException(typeof(NoAutorizadoException))]
    public void AgregarAdministradorSiNoEsElPrimero()
    {
        gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", DateTime.Now, "Contraseña_Inicial1");
        // Solo el primer administrador es permitido agregarse sin estar loggeado como administrador.
        gu.AgregarAdministrador("Nombre2", "Apellido2", "mail2@prueba.com", DateTime.Now, "Contraseña_Inicial2");
    }
}