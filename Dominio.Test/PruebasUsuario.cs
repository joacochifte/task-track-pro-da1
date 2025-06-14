using Dominio;

namespace Dominio.Test;

[TestClass]
public class PruebasUsuario
{
    private static Usuario _usuario;
    
    [TestInitialize]
    public void Setup()
    {
        _usuario = new Usuario();
    }
    
    [TestMethod]
    public void CrearUsuario()
    {
        Assert.IsInstanceOfType(_usuario, typeof(Usuario));
    }

    [TestMethod]
    public void AsignarNombre()
    {
        _usuario.Nombre = "Nombre";
        Assert.AreEqual(_usuario.Nombre, "Nombre");
    }

    [TestMethod]
    public void AsignarApellido()
    {
        _usuario.Apellido = "Apellido";
        Assert.AreEqual(_usuario.Apellido, "Apellido");
    }

    [TestMethod]
    public void AsignarFechaNacimiento()
    {
        var fechaEjemplo = new DateTime(2000, 1, 1);
        _usuario.FechaNacimiento = fechaEjemplo;
        Assert.AreEqual(_usuario.FechaNacimiento, fechaEjemplo);
    }

    [TestMethod]
    public void AsignarEmail()
    {
        _usuario.Email = "ejemplo@mail.com";
        Assert.AreEqual(_usuario.Email, "ejemplo@mail.com");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AsignarMailSinArroba()
    {
        _usuario.Email = "mail inválido";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AsignarEmailSinNombre()
    {
        _usuario.Email = "@mail";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AsignarMailSinDominioValido()
    {
        _usuario.Email = "ejemplo@dominio";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AsignarMailSinTLDValido()
    {
        _usuario.Email = "ejemplo@dominio.tldinvalido";
    }

    [TestMethod]
    public void AsignarMailValidoConPuntosEnNombre()
    {
        _usuario.Email = "nombre.appellido@mail.com";
    }

    [TestMethod]
    public void AsignarMailvalidoConPuntosEnDominio()
    {
        _usuario.Email = "nombre@dominio.subdominio.tld";
    }

    [TestMethod]
    public void ComprobarContrasenaCorrecta()
    {
        var usuarioConContrasena = new Usuario("Contraseña_inicial1!");
        Assert.IsTrue(usuarioConContrasena.ComprobarContrasena("Contraseña_inicial1!"));
    }

    [TestMethod]
    public void ComprobarContrasenaIncorrecta()
    {
        var usuarioConContrasena = new Usuario("Contraseña_inicial1!");
        Assert.IsFalse(usuarioConContrasena.ComprobarContrasena("contraseña_incorrecta"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void EstablecerContrasenaConMenosde8Caracteres()
    {
        var usuarioContrasena = new Usuario("Corto!1");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void EstablecerContrasenaSinMayuscula()
    {
        var usuarioContrasena = new Usuario("contraseña_sin_mayuscula1!");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void EstablecerContrasenaSinMinuscula()
    {
        var usuarioContrasena = new Usuario("CONTRASEÑA_SIN_MINUSCULA1!");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void EstablecerContrasenaSinNumero()
    {
        var usuarioContrasena = new Usuario("Contraseña_sin_numero!");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void EstablecerContrasenaSinCaracterEspecial()
    {
        var usuarioContrasena = new Usuario("SinCaracterEspecial1");
    }

    [TestMethod]
    public void ModificarContrasenaConContrasenaCorrectaCompruebaCorrecta()
    {
        var usuarioContrasena = new Usuario("Contraseña_Inicial1");
        usuarioContrasena.ModificarContrasena("Contraseña_Inicial1", "Nueva_Contraseña1");
        Assert.IsTrue(usuarioContrasena.ComprobarContrasena("Nueva_Contraseña1"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarContrasenaConContrasenaIncorrecta()
    {
        var usuarioContrasena = new Usuario("Contraseña_Inicial1");
        usuarioContrasena.ModificarContrasena("Contraseña_Incorrecta", "Nueva_Contraseña1");
    }

    [TestMethod]
    public void ModificarContrasenaConContrasenaCorrectaComprobacionIncorrecta()
    {
        var usuarioContrasena = new Usuario("Contraseña_Inicial1");
        usuarioContrasena.ModificarContrasena("Contraseña_Inicial1", "Nueva_Contraseña1");
        Assert.IsFalse(usuarioContrasena.ComprobarContrasena("Contraseña_Incorrecta"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarContrasenaConContrasenaInvalida()
    {
        var usuarioContrasena = new Usuario("Contraseña_Inicial1");
        usuarioContrasena.ModificarContrasena("Contraseña_Inicial1", "contraseñainvalida");
    }

    [TestMethod]
    public void ObtenerEsAdminPorDefectoEnFalso()
    {
        Assert.IsFalse(_usuario.EsAdminSistema);
    }

    [TestMethod]
    public void EstablecerEsAdminDeSistema()
    {
        _usuario.EsAdminSistema = true;
        Assert.IsTrue(_usuario.EsAdminSistema);
    }
    
    [TestMethod]
    public void ObtenerListaAsignaciones()
    {
        CollectionAssert.AreEqual(new List<Proyecto>(), _usuario.ProyectosEnLosQueEsMiembro);
    }
    
    [TestMethod]
    public void ObtenerTareasAsignadas()
    {
        CollectionAssert.AreEqual(new List<Tarea>(), _usuario.TareasAsignadas);
    }
    
    [TestMethod]
    public void NoAgregarAsignacionRepetida()
    {
        var proyecto = new Proyecto();

        _usuario.AsignarAProyecto(proyecto);
        _usuario.AsignarAProyecto(proyecto);

        Assert.AreEqual(1, _usuario.ProyectosEnLosQueEsMiembro.Count);
    }

    [TestMethod]
    public void UsuarioTieneContrasenaPorDefecto()
    {
        Assert.IsTrue(_usuario.ComprobarContrasena("Usuario123!"));
    }

    [TestMethod]
    public void ResetearContrasenaPorDefecto()
    {
        _usuario.ModificarContrasena("Usuario123!", "Nueva_Contraseña1");
        _usuario.RestablecerContrasenaPorDefecto();
        Assert.IsTrue(_usuario.ComprobarContrasena("Usuario123!"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NoAsignarFechaDeUsuarioMenorDeEdad()
    {
        var fechaActual = DateTime.Today;
        _usuario.FechaNacimiento = fechaActual;
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NoAsignarFechaDeUsuarioMenorDeEdadPorUnDia()
    {
        var fechaActual = DateTime.Today;
        int añoEjemplo = fechaActual.Year - 18;
        int mesEjemplo = fechaActual.Month;
        int diaEjemplo = fechaActual.Day; // No le sumo un día acá porque puedo pasarme del útlimo día del mes.
        var fechaEjemplo = new DateTime(añoEjemplo,mesEjemplo,diaEjemplo);
        var fechaFinal = fechaEjemplo.AddDays(1); // Se lo sumo acá, AddDays maneja esos casos correctamente.
        _usuario.FechaNacimiento = fechaFinal;
    }

    [TestMethod]
    public void ObtenerListaDeAlertas()
    {
        CollectionAssert.AreEqual(new List<Alerta>(), _usuario.Alertas);
    }

    [TestMethod]
    public void AgregarAlerta()
    {
        var alerta = new Alerta
        {
            Titulo = "Título",
            Mensaje = "Mensaje"
        };
        _usuario.AgregarAlerta(alerta);
        CollectionAssert.Contains(_usuario.Alertas, alerta);
    }
    
    [TestMethod]
    public void MarcarAlertaComoVista()
    {
        var alerta = new Alerta()  {Titulo = "Título", Mensaje = "Mensaje"};
        _usuario.AgregarAlerta(alerta);
        
        _usuario.MarcarAlertaComoVista("Título");
        var alertaObtenida = _usuario.Alertas.FirstOrDefault(a => a.Titulo == "Título");
        
        Assert.IsNotNull(alerta);
        Assert.IsTrue(alerta.Vista);
    }

    [TestMethod]
    public void NoAgregarAlertaRepetida()
    {
        var alerta1 = new Alerta
        {
            Titulo = "Título",
            Mensaje = "Mensaje"
        };
        var alerta2 = new Alerta
        {
            Titulo = "Título",
            Mensaje = "Mensaje"
        };
        _usuario.AgregarAlerta(alerta1);
        _usuario.AgregarAlerta(alerta2);
        Assert.AreEqual(1, _usuario.Alertas.Count(alerta => alerta.Titulo == "Título"));
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void MarcarAlertaQueNoExisteComoVista()
    {
        _usuario.MarcarAlertaComoVista("Esta alerta no existe");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NombreUsuarioNoPuedeSerVacio()
    {
        _usuario.Nombre = "   ";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ApellidoUsuarioNoPuedeSerVacio()
    {
        _usuario.Apellido = "   ";
    }

    [TestMethod]
    public void UsuariosConMismoCorreoTienenHashCodeDiferente()
    {
        var usuario1 = new Usuario { Id = 1 };
        var usuario2 = new Usuario { Id = 2 };
        
        Assert.AreNotEqual(usuario1.GetHashCode(), usuario2.GetHashCode());
    }
}