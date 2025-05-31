using Moq;
using Gestores.Interfaces;
using Controllers;
using Dominio;
using DTO;

namespace Aplicacion.Test;

[TestClass]
public class PruebasControllerGestorRecursos
{
    [TestMethod]
    public void CrearControllerGestorRecursos()
    {
        var mockGestor = new Mock<IGestorRecursos>();
        var controlador = new ControllerGestorRecursos(mockGestor.Object);
        Assert.IsInstanceOfType(controlador, typeof(ControllerGestorRecursos));
    }
    
    [TestMethod]
    public void AgregarRecursoDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorRecursos>();
        var controlador = new ControllerGestorRecursos(mockGestor.Object);

        var usuarioDTO = new UsuarioVerificarPermisosDTO { Email = "admin@mail.com" };
        var recursoDTO = new RecursoDTO();
        recursoDTO.Nombre = "Recurso 1";
        recursoDTO.CantidadDisponible = 3;
        recursoDTO.Tipo = "Humano";
        
        controlador.AgregarRecurso(usuarioDTO, recursoDTO);
        
        mockGestor.Verify(g => g.AgregarRecurso(usuarioDTO, recursoDTO), Times.Once);
    }
    
    [TestMethod]
    public void EliminarRecursoDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorRecursos>();
        var controlador = new ControllerGestorRecursos(mockGestor.Object);

        var usuarioDTO = new UsuarioVerificarPermisosDTO { Email = "admin@dominio.com" };
        var nombreRecurso = "Servidor Principal";
        
        controlador.EliminarRecurso(usuarioDTO, nombreRecurso);

        mockGestor.Verify(g => g.EliminarRecurso(usuarioDTO, nombreRecurso), Times.Once);
    }


}