using Moq;
using Gestores.Interfaces;
using Controllers;
namespace Aplicacion.Test;

[TestClass]
public class PruebasControllerGestorProyectos
{
    [TestMethod]
    public void CrearGestorProyectos()
    {
        var _mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(_mockGestor.Object);
        Assert.IsInstanceOfType<ControllerGestorProyectos>(gestorProyectoContoller);
    }
}