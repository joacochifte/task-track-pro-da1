using Dominio;
using DTO;
using Gestores.Interfaces;
using Moq;

namespace Controllers.Test;

[TestClass]
public class PruebasControllerGestorUsuarios
{
    [TestMethod]
    public void CrearGestorProyectos()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);
        Assert.IsInstanceOfType<ControllerGestorUsuarios>(gestorUsuariosContoller);
    }
    
    [TestMethod]
    public void IniciarSesionDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);
        
        var email ="hola@gmail.com";
        var contrasena = "123456";
        
        gestorUsuariosContoller.IniciarSesion(email, contrasena);
        
        mockGestor.Verify(g => g.IniciarSesionDTO(email, contrasena), Times.Once);
    }
    
    [TestMethod]
    public void HayUsuariosDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);
        
        gestorUsuariosContoller.HayUsuarios();
        
        mockGestor.Verify(g => g.HayUsuarios(), Times.Once);
    }
    
    [TestMethod]
    public void ObtenerUsuarioPorIdDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);
        
        var usuario = new Usuario();
        
        gestorUsuariosContoller.ObtenerUsuarioPorId(usuario.Id);
        
        mockGestor.Verify(g => g.ObtenerUsuarioDTOPorId(usuario.Id), Times.Once);
    }
    
    [TestMethod]
    public void MiembrosDisponiblesParaAgregarAProyectoDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);
        
        var proyecto = new ProyectoParticipantesDTO();
        
        gestorUsuariosContoller.MiembrosDisponiblesParaAgregarAProyecto(proyecto);
        
        mockGestor.Verify(g => g.MiembrosDisponiblesParaAgregarAProyecto(proyecto), Times.Once);
    }
    
    [TestMethod]
    public void MiembrosDelProyectoNoAsignadosATareaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);
        
        var proyecto = new ProyectoParticipantesDTO();
        var tarea = new TareaAsignadosDTO();
        
        gestorUsuariosContoller.MiembrosDelProyectoNoAsignadosATarea(proyecto, tarea);
        
        mockGestor.Verify(g => g.MiembrosDelProyectoNoAsignadosATarea(proyecto, tarea), Times.Once);
    }
    
    [TestMethod]
    public void ModificarContrasenaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);
        
        var usuario = new Usuario("Test123!");
        var nuevaContrasena = "Test124!";
        
        gestorUsuariosContoller.ModificarContrasena(usuario.Id, "Test123!", nuevaContrasena);
        
        mockGestor.Verify(g => g.ModificarContrasena(usuario.Id, "Test123!", nuevaContrasena), Times.Once);
    }
    
    [TestMethod]
    public void AgregarUsuarioDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);

        var nombre = "Juan";
        var apellido = "Perez";
        var email = "Test123@test.com";
        var fechaNacimiento = new DateTime(1997, 09, 01);
        var contrasena = "Test123!";
        var usuario = new UsuarioVerificarPermisosDTO();
        
        gestorUsuariosContoller.AgregarUsuario(nombre, apellido,  email, fechaNacimiento,
            contrasena, usuario);
        
        mockGestor.Verify(g => g.AgregarUsuario(nombre, apellido,  email, fechaNacimiento,
             contrasena, usuario), Times.Once);
    }
    
    [TestMethod]
    public void AgregarAdministradorDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);

        var nombre = "Juan";
        var apellido = "Perez";
        var email = "Test123@test.com";
        var fechaNacimiento = new DateTime(1997, 09, 01);
        var contrasena = "Test123!";
        var usuario = new UsuarioVerificarPermisosDTO();
        
        gestorUsuariosContoller.AgregarAdministrador(nombre, apellido,  email, fechaNacimiento,
            contrasena, usuario);
        
        mockGestor.Verify(g => g.AgregarAdministrador(nombre, apellido,  email, fechaNacimiento,
            contrasena, usuario), Times.Once);
    }
    
    [TestMethod]
    public void EliminarUsuarioDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);

        var usuario = new Usuario();
        var usuarioQueIntenta = new UsuarioVerificarPermisosDTO();
        
        gestorUsuariosContoller.EliminarUsuario(usuario.Email, usuarioQueIntenta);
        
        mockGestor.Verify(g => g.EliminarUsuario(usuario.Email, usuarioQueIntenta), Times.Once);
    }
    
    [TestMethod]
    public void ModificarNombreDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);

        var usuario = new Usuario();
        var nuevoNombre = "Juan";
        var usuarioQueIntenta = new UsuarioVerificarPermisosDTO();
        
        gestorUsuariosContoller.ModificarNombre(usuario.Email, nuevoNombre, usuarioQueIntenta);
        
        mockGestor.Verify(g => g.ModificarNombre(usuario.Email, nuevoNombre, usuarioQueIntenta), Times.Once);
    }
    
    [TestMethod]
    public void ModificarApellidoDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);

        var usuario = new Usuario();
        var nuevoApellido = "Perez";
        var usuarioQueIntenta = new UsuarioVerificarPermisosDTO();
        
        gestorUsuariosContoller.ModificarApellido(usuario.Email, nuevoApellido, usuarioQueIntenta);
        
        mockGestor.Verify(g => g.ModificarApellido(usuario.Email, nuevoApellido, usuarioQueIntenta), Times.Once);
    }
    
    [TestMethod]
    public void ModificarEmailDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);

        var usuario = new Usuario();
        var nuevoEmail = "Test123@test.com";
        var usuarioQueIntenta = new UsuarioVerificarPermisosDTO();
        
        gestorUsuariosContoller.ModificarEmail(usuario.Email, nuevoEmail, usuarioQueIntenta);
        
        mockGestor.Verify(g => g.ModificarEmail(usuario.Email, nuevoEmail, usuarioQueIntenta), Times.Once);
    }
    
    [TestMethod]
    public void ResetearContrasenaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);

        var usuario = new Usuario();
        var usuarioQueIntenta = new UsuarioVerificarPermisosDTO();
        
        gestorUsuariosContoller.ResetearContrasena(usuario.Email, usuarioQueIntenta);
        
        mockGestor.Verify(g => g.ResetearContrasena(usuario.Email, usuarioQueIntenta), Times.Once);
    }
    
    [TestMethod]
    public void RestablecerContrasenaPorDefectoDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        ControllerGestorUsuarios gestorUsuariosContoller = new ControllerGestorUsuarios(mockGestor.Object);

        var usuario = new Usuario();
        var usuarioQueIntenta = new UsuarioVerificarPermisosDTO();
        
        gestorUsuariosContoller.RestablecerContrasenaPorDefecto(usuario.Email, usuarioQueIntenta);
        
        mockGestor.Verify(g => g.RestablecerContrasenaPorDefecto(usuario.Email, usuarioQueIntenta), Times.Once);
    }

    [TestMethod]
    public void ObtenerAlertasDeUsuarioDelegaEnGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        var controllerGu = new ControllerGestorUsuarios(mockGestor.Object);

        var usuario = new Usuario();
        controllerGu.ObtenerAlertasDeUsuario(usuario.Id);
        
        mockGestor.Verify(g => g.ObtenerAlertasDeUsuario(usuario.Id), Times.Once);
    }
    
    [TestMethod]
    public void MarcarAlertaComoVistaDelegaEnGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorUsuarios>();
        var controllerGu = new ControllerGestorUsuarios(mockGestor.Object);

        var usuario = new Usuario();
        const string tituloAlerta = "titulo";
        var alerta = new Alerta
        {
            Titulo = tituloAlerta,
            Mensaje = ""
        };
        usuario.AgregarAlerta(alerta);
        controllerGu.MarcarAlertaComoVista(usuario.Id, tituloAlerta);
        
        mockGestor.Verify(g => g.MarcarAlertaComoVista(usuario.Id, tituloAlerta), Times.Once);
    }
}