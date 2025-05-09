using System.Reflection;
using Dominio;
using Dominio.Excepciones;

namespace Gestores.Test;

[TestClass]
public class PruebasGestorUsuarios
{
    private GestorUsuarios _gu;
    private readonly DateTime _fechaEjemplo = new DateTime(2000, 1, 1);

    
    [TestInitialize]
    public void Setup()
    {
        _gu = new GestorUsuarios();
    }
    
    [TestMethod]
    public void CrearGestorUsuario()
    {
        Assert.IsInstanceOfType<GestorUsuarios>(_gu);
    }

    [TestMethod]
    public void ObtenerListaUsuarios()
    {
        CollectionAssert.AreEqual(new List<Usuario>(), _gu.Usuarios);
    }
    
    [TestMethod]
    public void ObtenerUsuarioLoggeadoRetornaNullSiNoHaySesionActiva()
    {
        Assert.IsNull(_gu.ObtenerUsuarioLoggeado());
    }

    [TestMethod]
    [ExpectedException(typeof(CredencialesInvalidasException))]
    public void IniciarSesionConMailInvalido()
    {
        _gu.IniciarSesion("no@existe.com", "Contraseña_Prueba1");
    }
    
    [TestMethod]
    public void AgregarAdministrador()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("mail@prueba.com", "Contraseña_Inicial1");
        var u = _gu.ObtenerUsuarioLoggeado();
        Assert.IsTrue(u.EsAdminSistema);
    }
    
    [TestMethod]
    public void IniciarSesion()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1");
        _gu.IniciarSesion("mail@prueba.com", "Contraseña_Prueba1");
        Assert.AreEqual(new Usuario("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1"),_gu.ObtenerUsuarioLoggeado());
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void AgregarAdministradorSiNoEsElPrimero()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        // Solo el primer administrador es permitido agregarse sin estar loggeado como administrador.
        _gu.AgregarAdministrador("Nombre2", "Apellido2", "mail2@prueba.com", _fechaEjemplo, "Contraseña_Inicial2");
    }
    
    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void CrearUsuario()
    {
        const string nombre = "Nombre";
        const string apellido = "Apellido";
        const string email = "prueba@mail.com";
        var fechaNac = _fechaEjemplo;
        const string contrasena = "Contraseña_Inicial1";
        
        _gu.AgregarUsuario(nombre, apellido, email, fechaNac, contrasena);
    }

    [TestMethod]
    public void AdministradorPuedeCrearUsuario()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1");
        _gu.IniciarSesion("mail@prueba.com", "Contraseña_Prueba1");
        
        _gu.AgregarUsuario("Nombre", "Apellido", "mail2@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        CollectionAssert.Contains(_gu.Usuarios, new Usuario("Nombre", "Apellido", "mail2@prueba.com", _fechaEjemplo, "Contraseña_Inicial1"));
    }

    [TestMethod]
    public void AdministradorPuedeCrearOtroAdministrador()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1");
        _gu.IniciarSesion("mail@prueba.com", "Contraseña_Prueba1");
        
        _gu.AgregarAdministrador("Nombre2", "Apellido2", "admin2@mail.com", _fechaEjemplo, "Contraseña_Prueba1");
        Assert.IsTrue(_gu.Usuarios.Any(u => u.Email == "admin2@mail.com" && u.EsAdminSistema));
    }

    [TestMethod]
    [ExpectedException(typeof(MailYaExisteException))]
    public void CrearUsuarioConMailYaExistente()
    {
        // Agrego admin para que pueda crear los usuarios
        _gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("mail@prueba.com", "Contraseña_Inicial1");
        
        _gu.AgregarUsuario("Nombnre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.AgregarUsuario("Nombre2", "Apellido2", "mail@prueba.com", _fechaEjemplo, "Contraseña_Inicial2");
    }
    
    [TestMethod]
    [ExpectedException(typeof(CredencialesInvalidasException))]
    public void IniciarSesionConContrasenaInvalida()
    {
        // Agrego admin para que pueda agregar el usuario
        _gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        _gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1");
        _gu.IniciarSesion("mail@prueba.com", "Contraseña_Incorrecta1");
    }

    [TestMethod]
    public void AdministradorPuedeResetearContrasena()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        _gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1");
        string nuevaContrasena = _gu.ResetearContrasena("mail@prueba.com");
        _gu.IniciarSesion("mail@prueba.com", nuevaContrasena);
        Assert.IsTrue(_gu.ObtenerUsuarioLoggeado().ComprobarContrasena(nuevaContrasena));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AdministradorReseteaContrasenaDeMailNoExistente()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        _gu.ResetearContrasena("mail@prueba.com");
    }

    [TestMethod]
    public void AdministradorPuedeBorrarUsuario()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        _gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1");
        _gu.EliminarUsuario("mail@prueba.com");
        CollectionAssert.DoesNotContain(_gu.Usuarios, new Usuario("", "", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void BorrarUsuarioConMailNoExistente()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        _gu.EliminarUsuario("mail@prueba.com");
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void BorrarUsuarioSinAdminLoggeado()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        _gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1");
        _gu.IniciarSesion("mail@prueba.com", "Contraseña_Prueba1");
        
        _gu.EliminarUsuario("mail@prueba.com");
    }

    [TestMethod]
    public void AdministradorPuedeRestablacerAContrasenaPorDefecto()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        _gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1");

        _gu.RestablecerContrasenaPorDefecto("mail@prueba.com");
        _gu.IniciarSesion("mail@prueba.com", "Usuario123!");
        Assert.IsTrue(_gu.ObtenerUsuarioLoggeado().ComprobarContrasena("Usuario123!"));
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AdministradorIntentaRestablecerContrasenaDeUsuarioNoExistente()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        _gu.RestablecerContrasenaPorDefecto("mail@prueba.com");
    }
    
    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuariosNoPuedenResetearAContrasenaPorDefecto()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        _gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1");
        _gu.IniciarSesion("mail@prueba.com", "Contraseña_Prueba1");
        
        _gu.RestablecerContrasenaPorDefecto("mail@prueba.com");
    }

    [TestMethod]
    public void CerrarSesionSeteaUsuarioLogeadoEnNull()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");

        _gu.CerrarSesion();
        Assert.IsNull(_gu.ObtenerUsuarioLoggeado());
    }

    [TestMethod]
    public void ObtenerUsuarioPorId()
    {
        typeof(Usuario).GetField("_contadorIds", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, 1);
        
        _gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");

        var usuario = _gu.ObtenerUsuarioPorId(1);
        Assert.AreEqual(1, usuario.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ObtenerUsuarioPorIdNoExistenteTiraExcepcion()
    {
        var usuario = _gu.ObtenerUsuarioPorId(0);
    }

    [TestMethod]
    public void ModificarNombreUsuario()
    {
        var email = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", email, _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");

        var nuevoNombre = "NuevoNombre";
        _gu.ModificarNombre(email, nuevoNombre);
        Assert.AreEqual(nuevoNombre, _gu.ObtenerUsuarioLoggeado().Nombre);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuariosNoAdminsNoPuedenModificarNombre()
    {
        var email = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", email, _fechaEjemplo, "Contraseña_Inicial1");
        
        var nuevoNombre = "NuevoNombre";
        _gu.ModificarNombre(email, nuevoNombre);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarNombreDeMailNoExistenteTiraExcepcion()
    {
        var email = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", email, _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");

        var nuevoNombre = "NuevoNombre";
        _gu.ModificarNombre("no@existe.com", nuevoNombre);
    }

    [TestMethod]
    public void ModificarApellidoUsuario()
    {
        var email = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", email, _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");

        var nuevoApellido = "NuevoApellido";
        _gu.ModificarApellido(email, nuevoApellido);
        Assert.AreEqual(nuevoApellido, _gu.ObtenerUsuarioLoggeado().Apellido);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuariosNoAdminsNoPuedenModificarApellido()
    {
        var email = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", email, _fechaEjemplo, "Contraseña_Inicial1");

        var nuevoApellido = "NuevoApellido";
        _gu.ModificarApellido(email, nuevoApellido);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarApellidoDeMailNoExistenteTiraExcepcion()
    {
        var email = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", email, _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");

        var nuevoApellido = "NuevoApellido";
        _gu.ModificarApellido("no@existe.com", nuevoApellido);
    }

    [TestMethod]
    public void ModificarEmailUsuario()
    {
        var antiguoMail = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", antiguoMail, _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");

        var nuevoMail = "nuevo@mail.com";
        _gu.ModificarEmail(antiguoMail, nuevoMail);
        Assert.AreEqual(nuevoMail, _gu.ObtenerUsuarioLoggeado().Email);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuariosNoAdminsNoPuedenModificarEmail()
    {
        var antiguoMail = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", antiguoMail, _fechaEjemplo, "Contraseña_Inicial1");
        
        var nuevoMail = "nuevo@mail.com";
        _gu.ModificarEmail(antiguoMail, nuevoMail);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarEmailDeMailNoExistenteTiraExcepcion()
    {
        var antiguoMail = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", antiguoMail, _fechaEjemplo, "Contraseña_Inicial1");
        _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        var nuevoMail = "nuevo@mail.com";
        _gu.ModificarEmail("no@existe.com", nuevoMail);
    }

    [TestMethod]
    public void HayUsuariosEsFalseCuandoNoHayUsuarios()
    {
        Assert.IsFalse(_gu.HayUsuarios());
    }

    [TestMethod]
    public void HayUsuariosEsTrueCuandoHayUsuarios()
    {
        _gu.AgregarAdministrador("Admin", "Admin", "admin@mail.com", _fechaEjemplo, "Pass_Admin1");
        Assert.IsTrue(_gu.HayUsuarios());
    }
}