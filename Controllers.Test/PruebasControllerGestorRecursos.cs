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
}