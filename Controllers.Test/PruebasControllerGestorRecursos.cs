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
    public void ObtenerRecursosdDelegaEnElGestorCorrectamente()
    {
        var mockGestorRecursos = new Mock<IGestorRecursos>();
        var controlador = new ControllerGestorRecursos(mockGestorRecursos.Object);

        controlador.ObtenerRecursos();

        mockGestorRecursos.Verify(g => g.ObtenerRecursos(), Times.Once);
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
    public void AgregarRecursoConParametrosIndividualesDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorRecursos>();
        var controlador = new ControllerGestorRecursos(mockGestor.Object);

        var usuario = new UsuarioVerificarPermisosDTO();
        string nombre = "Teclado";
        string tipo = "Hardware";
        int cantidad = 3;
        string descripcion = "Mouse bueno";
        var proyecto = new ProyectoParticipantesDTO();

        controlador.AgregarRecurso(usuario, nombre, tipo, cantidad, descripcion, proyecto);

        mockGestor.Verify(g =>
                g.AgregarRecurso(usuario, nombre, tipo, cantidad, descripcion, proyecto),
            Times.Once);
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

    [TestMethod]
    public void ModificarNombreDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorRecursos>();
        var controlador = new ControllerGestorRecursos(mockGestor.Object);

        var usuarioDTO = new UsuarioVerificarPermisosDTO { Email = "admin@correo.com" };
        string antiguoNombre = "recurso viejo";
        string nuevoNombre = "recurso nuevo";
        
        controlador.ModificarNombre(usuarioDTO, antiguoNombre, nuevoNombre);
        
        mockGestor.Verify(g => g.ModificarNombre(usuarioDTO, antiguoNombre, nuevoNombre), Times.Once);
    }
    
    [TestMethod]
    public void ModificarTipoDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorRecursos>();
        var controlador = new ControllerGestorRecursos(mockGestor.Object);

        var usuarioDTO = new UsuarioVerificarPermisosDTO { Email = "admin@correo.com" };
        string nombre = "recurso";
        string nuevoTipo = "API";

        controlador.ModificarTipo(usuarioDTO, nombre, nuevoTipo);

        mockGestor.Verify(g => g.ModificarTipo(usuarioDTO, nombre, nuevoTipo), Times.Once);
    }
    
    [TestMethod]
    public void ModificarDescripcionDelegaEnElGestorCorrectamente()
    {
        var mockGestorRecursos = new Mock<IGestorRecursos>();
        var controlador = new ControllerGestorRecursos(mockGestorRecursos.Object);

        var usuarioDTO = new UsuarioVerificarPermisosDTO { Email = "admin@mail.com" };
        string nombre = "Servidor";
        string nuevaDescripcion = "Base de datos";

        controlador.ModificarDescripcion(usuarioDTO, nombre, nuevaDescripcion);

        mockGestorRecursos.Verify(g => g.ModificarDescripcion(usuarioDTO, nombre, nuevaDescripcion), Times.Once);
    }
    
    [TestMethod]
    public void ModificarCantidadDelegaEnElGestorCorrectamente()
    {
        var mockGestorRecursos = new Mock<IGestorRecursos>();
        var controlador = new ControllerGestorRecursos(mockGestorRecursos.Object);

        var usuarioDTO = new UsuarioVerificarPermisosDTO { Email = "admin@mail.com" };
        string nombre = "Servidor";
        int nuevaCantidad = 5;

        controlador.ModificarCantidad(usuarioDTO, nombre, nuevaCantidad);

        mockGestorRecursos.Verify(g => g.ModificarCantidad(usuarioDTO, nombre, nuevaCantidad), Times.Once);
    }
    
    [TestMethod]
    public void RecursosNoAsignadosATareaDelegaEnElGestorCorrectamente()
    {
        var mockGestorRecursos = new Mock<IGestorRecursos>();
        var controlador = new ControllerGestorRecursos(mockGestorRecursos.Object);

        var tareaDTO = new TareaAsignadosDTO();

        controlador.RecursosNoAsignadosATarea(tareaDTO);

        mockGestorRecursos.Verify(g => g.RecursosNoAsignadosATarea(tareaDTO), Times.Once);
    }
    
    [TestMethod]
    public void ObtenerRecursoDTOPorIdDelegaEnElGestorCorrectamente()
    {
        var mockGestorRecursos = new Mock<IGestorRecursos>();
        var controlador = new ControllerGestorRecursos(mockGestorRecursos.Object);

        int id = 1;

        controlador.ObtenerRecursoDTOPorId(id);

        mockGestorRecursos.Verify(g => g.ObtenerRecursoDTOPorId(id), Times.Once);
    }
}