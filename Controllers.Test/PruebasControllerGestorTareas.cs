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
}