using Moq;
using Gestores.Interfaces;
using Controllers;
using Dominio;
using DTO;

namespace Aplicacion.Test;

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
}