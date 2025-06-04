using Moq;
using Gestores.Interfaces;
using Controllers;
using DTO;

namespace Aplicacion.Test;

[TestClass]
public class PruebasControllerGestorTareas
{
    [TestMethod]
    public void CrearControllerGestorRecursos()
    {
        var mockGestor = new Mock<IGestorTareas>();
        var controlador = new ControllerGestorTareas(mockGestor.Object);
        Assert.IsInstanceOfType(controlador, typeof(ControllerGestorTareas));
    }
    
    [TestMethod]
    public void RecursosSinCantidadesDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorTareas>();
        var controlador = new ControllerGestorTareas(mockGestor.Object);

        var tareaDTO = new TareaAsignadosDTO();
        
        controlador.RecursosSinCantidades(tareaDTO);
        
        mockGestor.Verify(g => g.RecursosSinCantidades(tareaDTO), Times.Once);
    }
    
    [TestMethod]
    public void BloquearTareaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorTareas>();
        var controlador = new ControllerGestorTareas(mockGestor.Object);

        var tareaDTO = new TareaDTO();
        
        controlador.BloquearTarea(tareaDTO);
        
        mockGestor.Verify(g => g.BloquearTarea(tareaDTO), Times.Once);
    }
    
    [TestMethod]
    public void EstablecerTareaPendienteDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorTareas>();
        var controlador = new ControllerGestorTareas(mockGestor.Object);

        var tareaDTO = new TareaDTO();
        
        controlador.EstablecerTareaPendiente(tareaDTO);
        
        mockGestor.Verify(g => g.EstablecerTareaPendiente(tareaDTO), Times.Once);
    }
    
    [TestMethod]
    public void CompletarTareaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorTareas>();
        var controlador = new ControllerGestorTareas(mockGestor.Object);

        var tareaDTO = new TareaDTO();
        
        controlador.CompletarTarea(tareaDTO);
        
        mockGestor.Verify(g => g.CompletarTarea(tareaDTO), Times.Once);
    }
}