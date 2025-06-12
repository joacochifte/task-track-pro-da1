using System.Reflection;
using DataAccess.Repositorios;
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
    [ExpectedException(typeof(CredencialesInvalidasException))]
    public void IniciarSesionConMailInvalido()
    {
        _gu.IniciarSesion("no@existe.com", "Contraseña_Prueba1");
    }
    
    [TestMethod]
    public void AgregarAdministrador()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Inicial1", (Usuario?) null);
        var admin = _gu.IniciarSesion("mail@prueba.com", "Contraseña_Inicial1");
        Assert.AreEqual("mail@prueba.com", admin.Email);
        Assert.IsTrue(admin.EsAdminSistema);
    }
    
    [TestMethod]
    public void IniciarSesion()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1", (Usuario?) null);
        var user = _gu.IniciarSesion("mail@prueba.com", "Contraseña_Prueba1");
        Assert.AreEqual(new Usuario("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1"), user);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void AgregarAdministradorSiNoEsElPrimero()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Inicial1", (Usuario?) null);
        // Solo el primer administrador es permitido agregarse sin estar loggeado como administrador.
        _gu.AgregarAdministrador("Nombre2", "Apellido2", "mail2@prueba.com", _fechaEjemplo, "Contraseña_Inicial2", (Usuario?) null);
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

        var usuarioNoAdmin = new Usuario();
        
        _gu.AgregarUsuario(nombre, apellido, email, fechaNac, contrasena, usuarioNoAdmin);
    }

    [TestMethod]
    public void AdministradorPuedeCrearUsuario()
    {
        var admin = new Usuario { EsAdminSistema = true };
        
        _gu.AgregarUsuario("Nombre", "Apellido", "mail2@prueba.com", _fechaEjemplo, "Contraseña_Inicial1", admin);
        CollectionAssert.Contains(_gu.Usuarios, new Usuario("Nombre", "Apellido", "mail2@prueba.com", _fechaEjemplo, "Contraseña_Inicial1"));
    }

    [TestMethod]
    public void AdministradorPuedeCrearOtroAdministrador()
    {
        var admin = new Usuario { EsAdminSistema = true };
        
        _gu.AgregarAdministrador("Nombre2", "Apellido2", "admin2@mail.com", _fechaEjemplo, "Contraseña_Prueba1", admin);
        Assert.IsTrue(_gu.Usuarios.Any(u => u.Email == "admin2@mail.com" && u.EsAdminSistema));
    }

    [TestMethod]
    [ExpectedException(typeof(MailYaExisteException))]
    public void CrearUsuarioConMailYaExistente()
    {
        var admin = new Usuario { EsAdminSistema = true };
        
        _gu.AgregarUsuario("Nombnre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Inicial1", admin);
        _gu.AgregarUsuario("Nombre2", "Apellido2", "mail@prueba.com", _fechaEjemplo, "Contraseña_Inicial2", admin);
    }
    
    [TestMethod]
    [ExpectedException(typeof(CredencialesInvalidasException))]
    public void IniciarSesionConContrasenaInvalida()
    {
        var admin = new Usuario { EsAdminSistema = true };
        
        _gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1", admin);
        _gu.IniciarSesion("mail@prueba.com", "Contraseña_Incorrecta1");
    }

    [TestMethod]
    public void AdministradorPuedeResetearContrasena()
    {
        var admin = new Usuario { EsAdminSistema = true };
        
        _gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1", admin);
        string nuevaContrasena = _gu.ResetearContrasena("mail@prueba.com", admin);
        var usuario = _gu.IniciarSesion("mail@prueba.com", nuevaContrasena);
        Assert.IsTrue(usuario.ComprobarContrasena(nuevaContrasena));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AdministradorReseteaContrasenaDeMailNoExistente()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", _fechaEjemplo, "Contraseña_Inicial1", (Usuario?) null);
        var admin = _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        _gu.ResetearContrasena("mail@prueba.com", admin);
    }

    [TestMethod]
    public void AdministradorPuedeBorrarUsuario()
    {
        var admin = new Usuario { EsAdminSistema = true };
        
        _gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1", admin);
        _gu.EliminarUsuario("mail@prueba.com", admin);
        CollectionAssert.DoesNotContain(_gu.Usuarios, new Usuario("Usuario", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void BorrarUsuarioConMailNoExistente()
    {
        var admin = new Usuario { EsAdminSistema = true };
        
        _gu.EliminarUsuario("mail@prueba.com", admin);
    }
    
    [TestMethod]
    public void AdministradorPuedeRestablacerAContrasenaPorDefecto()
    {
        var admin = new Usuario { EsAdminSistema = true };
        
        _gu.AgregarUsuario("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1", admin);

        _gu.RestablecerContrasenaPorDefecto("mail@prueba.com", admin);
        var usuario = _gu.IniciarSesion("mail@prueba.com", "Usuario123!");
        Assert.IsTrue(usuario.ComprobarContrasena("Usuario123!"));
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AdministradorIntentaRestablecerContrasenaDeUsuarioNoExistente()
    {
        var admin = new Usuario { EsAdminSistema = true };
        
        _gu.RestablecerContrasenaPorDefecto("mail@prueba.com", admin);
    }
    
    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuariosNoPuedenResetearAContrasenaPorDefecto()
    {
        _gu.AgregarAdministrador("Nombre", "Apellido", "mail@prueba.com", _fechaEjemplo, "Contraseña_Prueba1", (Usuario?) null);
        
        var usuarioNoAdmin = new Usuario();
        
        _gu.RestablecerContrasenaPorDefecto("mail@prueba.com", usuarioNoAdmin);
    }

    [TestMethod]
    public void ObtenerUsuarioPorId()
    {
        
        _gu.AgregarAdministrador("Nombre", "Apellido", "admin@prueba.com", _fechaEjemplo, "Contraseña_Inicial1", (Usuario?) null);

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
        _gu.AgregarAdministrador("Nombre", "Apellido", email, _fechaEjemplo, "Contraseña_Inicial1", (Usuario?) null);
        var admin = _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");

        var nuevoNombre = "NuevoNombre";
        _gu.ModificarNombre(email, nuevoNombre, admin );
        Assert.AreEqual(nuevoNombre, admin.Nombre);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuariosNoAdminsNoPuedenModificarNombre()
    {
        var email = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", email, _fechaEjemplo, "Contraseña_Inicial1", (Usuario?) null);

        var usuarioNoAdmin = new Usuario();
        
        var nuevoNombre = "NuevoNombre";
        _gu.ModificarNombre(email, nuevoNombre, usuarioNoAdmin);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarNombreDeMailNoExistenteTiraExcepcion()
    {
        var email = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", email, _fechaEjemplo, "Contraseña_Inicial1", (Usuario?) null);
        var admin = _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");

        var nuevoNombre = "NuevoNombre";
        _gu.ModificarNombre("no@existe.com", nuevoNombre, admin);
    }

    [TestMethod]
    public void ModificarApellidoUsuario()
    {
        var email = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", email, _fechaEjemplo, "Contraseña_Inicial1", (Usuario?) null);
        var admin = _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");

        var nuevoApellido = "NuevoApellido";
        _gu.ModificarApellido(email, nuevoApellido, admin);
        Assert.AreEqual(nuevoApellido, admin.Apellido);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuariosNoAdminsNoPuedenModificarApellido()
    {
        var email = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", email, _fechaEjemplo, "Contraseña_Inicial1", (Usuario?) null);

        var usuarioNoAdmin = new Usuario();
        
        var nuevoApellido = "NuevoApellido";
        _gu.ModificarApellido(email, nuevoApellido, usuarioNoAdmin);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarApellidoDeMailNoExistenteTiraExcepcion()
    {
        var email = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", email, _fechaEjemplo, "Contraseña_Inicial1", (Usuario?) null);
        var admin = _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");

        var nuevoApellido = "NuevoApellido";
        _gu.ModificarApellido("no@existe.com", nuevoApellido, admin);
    }

    [TestMethod]
    public void ModificarEmailUsuario()
    {
        var antiguoMail = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", antiguoMail, _fechaEjemplo, "Contraseña_Inicial1", (Usuario?) null);
        var admin = _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");

        var nuevoMail = "nuevo@mail.com";
        _gu.ModificarEmail(antiguoMail, nuevoMail, admin);
        Assert.AreEqual(nuevoMail, admin.Email);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuariosNoAdminsNoPuedenModificarEmail()
    {
        var antiguoMail = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", antiguoMail, _fechaEjemplo, "Contraseña_Inicial1", (Usuario?) null);
        
        var usuarioNoAdmin = new Usuario();
        
        var nuevoMail = "nuevo@mail.com";
        _gu.ModificarEmail(antiguoMail, nuevoMail, usuarioNoAdmin);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarEmailDeMailNoExistenteTiraExcepcion()
    {
        var antiguoMail = "admin@prueba.com";
        _gu.AgregarAdministrador("Nombre", "Apellido", antiguoMail, _fechaEjemplo, "Contraseña_Inicial1", (Usuario?) null);
        var admin = _gu.IniciarSesion("admin@prueba.com", "Contraseña_Inicial1");
        
        var nuevoMail = "nuevo@mail.com";
        _gu.ModificarEmail("no@existe.com", nuevoMail, admin);
    }

    [TestMethod]
    public void HayUsuariosEsFalseCuandoNoHayUsuarios()
    {
        Assert.IsFalse(_gu.HayUsuarios());
    }

    [TestMethod]
    public void HayUsuariosEsTrueCuandoHayUsuarios()
    {
        _gu.AgregarAdministrador("Admin", "Admin", "admin@mail.com", _fechaEjemplo, "Pass_Admin1", (Usuario?) null);
        Assert.IsTrue(_gu.HayUsuarios());
    }
    
    [TestMethod]
    public void MiembrosDisponiblesParaAgregarAProyectoFunciona()
    {
        var admin = new Usuario { EsAdminSistema = true };
        _gu.AgregarUsuario("Joaco", "Chifte", "j@mail.com", _fechaEjemplo, "Test123!", admin);
        _gu.AgregarUsuario("Ana", "Liria", "ana@mail.com", _fechaEjemplo, "Test123!", admin);
        _gu.AgregarUsuario("Luis", "Solanque", "luis@mail.com", _fechaEjemplo, "Test123!", admin);
    
        var joaco = _gu.IniciarSesion("j@mail.com", "Test123!");
        var ana = _gu.IniciarSesion("ana@mail.com", "Test123!");
        var luis = _gu.IniciarSesion("luis@mail.com", "Test123!");

        var proyecto = new Proyecto();
        proyecto.AgregarMiembro(joaco);
        proyecto.AgregarMiembro(ana);

        var disponibles = _gu.MiembrosDisponiblesParaAgregarAProyecto(proyecto);
        Assert.AreEqual(1, disponibles.Count);
        Assert.AreEqual(luis, disponibles.First());
    }
    
    [TestMethod]
    public void ObtenerMiembrosDelProyectoNoAsignadosATareaFuncionaConUsuariosMayoresDeEdad()
    {
        var gu = new GestorUsuarios();
        var admin = new Usuario { EsAdminSistema = true };
        gu.AgregarUsuario("Joaco", "Chifte", "joaco@mail.com", _fechaEjemplo, "Test123!", admin);
        gu.AgregarUsuario("Ana", "Liria", "ana@mail.com", _fechaEjemplo, "Test123!", admin);
        gu.AgregarUsuario("Luis", "Solanque", "luis@mail.com", _fechaEjemplo, "Test123!", admin);

        var joaco = gu.IniciarSesion("joaco@mail.com", "Test123!");
        var ana = gu.IniciarSesion("ana@mail.com", "Test123!");
        var luis = gu.IniciarSesion("luis@mail.com", "Test123!");

        var proyecto = new Proyecto();
        proyecto.AgregarMiembro(joaco);
        proyecto.AgregarMiembro(ana);
        proyecto.AgregarMiembro(luis);

        var tarea = new Tarea("Limpiar", "Cocina", 3);
        tarea.UsuariosAsignados.Add(joaco);
        tarea.UsuariosAsignados.Add(ana);
        
        var disponibles = gu.MiembrosDelProyectoNoAsignadosATarea(proyecto, tarea);
        
        Assert.AreEqual(1, disponibles.Count);
        Assert.AreEqual(luis, disponibles.First());
    }
    
    [TestMethod]
    public void GestoresConMismoRepositorioCompartenLista()
    {
        var repo = new RepositorioEnMemoria<Usuario>();
        var gestor1 =  new GestorUsuarios(repo);
        var gestor2 =  new GestorUsuarios(repo);

        gestor1.AgregarAdministrador("Nombre", "Apellido", "admin@mail.com", _fechaEjemplo, "Pass_Admin1", (Usuario?) null);
        var usuarioAgregado = gestor1.Usuarios.First();
        
        CollectionAssert.Contains(gestor2.Usuarios, usuarioAgregado);
    }

    [TestMethod]
    public void EliminarUsuarioLoBorraDeProyecto()
    {
        _gu.AgregarAdministrador("Admin", "Admin", "admin@mail.com", _fechaEjemplo, "Pass_Admin1", (Usuario?) null);
        var usuario = _gu.Usuarios.First();
        var proyecto = new Proyecto();
        
        proyecto.AgregarMiembro(usuario);
        
        _gu.EliminarUsuario("admin@mail.com", usuario);

        proyecto.MiembrosDelProyecto.ForEach(u => Console.WriteLine(u.Email));
        
        CollectionAssert.DoesNotContain(proyecto.MiembrosDelProyecto, usuario);
    }

    [TestMethod]
    public void EliminarUsuarioLoBorraDeTareasAsignadas()
    {
        _gu.AgregarAdministrador("Admin", "Admin", "admin@mail.com", _fechaEjemplo, "Pass_Admin1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gu.AgregarUsuario("Usuario", "Usuario", "usuario@mail.com", _fechaEjemplo, "Pass_User1", admin);
        var adminProyecto = _gu.Usuarios.First(u => u.Email == "usuario@mail.com");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, adminProyecto);
        proyecto.AgregarMiembro(admin);
        var t = new Tarea();
        proyecto.AgregarTarea(t, admin);
        proyecto.AsignarMiembroATarea(admin, t, admin);
        
        _gu.EliminarUsuario("admin@mail.com", admin);
        
        CollectionAssert.DoesNotContain(t.UsuariosAsignados, admin);
    }
    
    [TestMethod]
    public void ModificarContrasenaDelegaEnUsuarioCorrectamente()
    {
        var usuario = new Usuario("Test123!");
        
        _gu.ModificarContrasena(usuario, "Test123!",  "Test124!");
        
        Assert.IsTrue(usuario.ComprobarContrasena("Test124!"));
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void NoSePermiteBorrarUsuarioQueEsAdministradorDeUnProyecto()
    {
        _gu.AgregarAdministrador("Admin", "Admin", "admin@mail.com", _fechaEjemplo, "Pass_Admin1", (Usuario?) null);
        var admin = _gu.Usuarios.First();

        var proyecto = new Proyecto("A", "A", DateTime.Today, admin);
        proyecto.AgregarMiembro(admin);
        // Se modifica usuario para retrigerear un saveChanges de la database y que se agregue al proyecto a pesar de
        // no tener gestor de proyectos.
        _gu.ModificarNombre("admin@mail.com", "NuevoNombre", admin);
        
        _gu.EliminarUsuario("admin@mail.com", admin);
    }

    [TestMethod]
    public void ObtenerUsuarioPorEmail()
    {
        _gu.AgregarAdministrador("Admin", "Admin", "admin@mail.com", _fechaEjemplo, "Pass_Admin1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        var resultado = _gu.ObtenerUsuarioPorEmail(admin.Email);
        Assert.Equals(admin, resultado);
    }
}