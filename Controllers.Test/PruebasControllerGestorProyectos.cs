using Moq;
using Gestores.Interfaces;
using Controllers;
using Dominio;
using DTO;

namespace Aplicacion.Test;

[TestClass]
public class PruebasControllerGestorProyectos
{
    [TestMethod]
    public void CrearGestorProyectos()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        Assert.IsInstanceOfType<ControllerGestorProyectos>(gestorProyectoContoller);
    }
    
    [TestMethod]
    public void AgregarProyectoConParamsDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        
        var usuario = new UsuarioVerificarPermisosDTO();
        var admin = new UsuarioDTO();
        var fechaInicio = DateTime.Today;
        var descripcion = "Escritorio";
        var nombre = "Escritorio";
        
        gestorProyectoContoller.AgregarProyecto(nombre, descripcion, fechaInicio, admin, usuario);
        
        mockGestor.Verify(g => g.AgregarProyecto(nombre, descripcion, fechaInicio, admin, usuario), Times.Once);
    }
    
    [TestMethod]
    public void AgregarProyectoDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        
        var proyecto = new ProyectoDTO("nombre", "desc", DateTime.Today);
        var usuario = new UsuarioVerificarPermisosDTO();
        
        gestorProyectoContoller.AgregarProyecto(proyecto, usuario);
        
        mockGestor.Verify(g => g.AgregarProyecto(proyecto, usuario), Times.Once);
    }
    
    [TestMethod]
    public void EliminarProyectoDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        
        var proyecto = new Proyecto("nombre", "desc", DateTime.Today);
        var usuario = new UsuarioVerificarPermisosDTO();
        
        gestorProyectoContoller.EliminarProyecto(proyecto.Id, usuario);
        
        mockGestor.Verify(g => g.EliminarProyecto(proyecto.Id, usuario), Times.Once);
    }
    
    [TestMethod]
    public void ModificarFechaInicioDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        
        var proyecto = new Proyecto("nombre", "desc", DateTime.Today);
        var usuario = new UsuarioVerificarPermisosDTO();
        var nuevaFecha = DateTime.Today.AddDays(1);
        
        gestorProyectoContoller.ModificarFechaInicio(proyecto.Id, nuevaFecha, usuario);
        
        mockGestor.Verify(g => g.ModificarFechaInicio(proyecto.Id, nuevaFecha, usuario), Times.Once);
    }
    
    [TestMethod]
    public void ModificarDescripcionDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        
        var proyecto = new Proyecto("nombre", "desc", DateTime.Today);
        var usuario = new UsuarioVerificarPermisosDTO();
        var nuevaDescripcion = "desc2";
        
        gestorProyectoContoller.ModificarDescripcion(proyecto.Id, nuevaDescripcion, usuario);
        
        mockGestor.Verify(g => g.ModificarDescripcion(proyecto.Id, nuevaDescripcion, usuario), Times.Once);
    }
    
    [TestMethod]
    public void AsignarUsuarioAProyectoDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        
        var proyecto = new Proyecto("nombre", "desc", DateTime.Today);
        var usuarioQueIntentaAsignar = new UsuarioVerificarPermisosDTO();
        var usuarioAAsignar = new UsuarioDTO();
        
        gestorProyectoContoller.AsignarUsuarioAProyecto(usuarioAAsignar, proyecto.Id, usuarioQueIntentaAsignar);
        
        mockGestor.Verify(g => g.AsignarUsuarioAProyecto(usuarioAAsignar, proyecto.Id, usuarioQueIntentaAsignar), Times.Once);
    }
    
    [TestMethod]
    public void EliminarUsuarioDeProyectoDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        
        var proyecto = new Proyecto("nombre", "desc", DateTime.Today);
        var usuarioQueIntentaEliminar = new UsuarioVerificarPermisosDTO();
        var usuarioAEliminar = new UsuarioDTO();
        
        gestorProyectoContoller.EliminarUsuarioDeProyecto(usuarioAEliminar, proyecto.Id, usuarioQueIntentaEliminar);
        
        mockGestor.Verify(g => g.EliminarUsuarioDeProyecto(usuarioAEliminar, proyecto.Id, usuarioQueIntentaEliminar), Times.Once);
    }
    
    [TestMethod]
    public void ModificarAdministradorDeProyectoDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        
        var proyecto = new Proyecto("nombre", "desc", DateTime.Today);
        var administradorDeSistema = new UsuarioVerificarPermisosDTO();
        var nuevoAdministradorDeProyecto = new UsuarioDTO();
        
        gestorProyectoContoller.ModificarAdministradorDeProyecto(proyecto.Id, nuevoAdministradorDeProyecto, administradorDeSistema);
        
        mockGestor.Verify(g => g.ModificarAdministradorDeProyecto(proyecto.Id, nuevoAdministradorDeProyecto, administradorDeSistema), Times.Once);
    }
    
    [TestMethod]
    public void EsAdminDeAlgunProyectoDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);

        var usuario = new UsuarioVerificarPermisosDTO();
        
        gestorProyectoContoller.EsAdminDeAlgunProyecto(usuario);
        
        mockGestor.Verify(g => g.EsAdminDeAlgunProyecto(usuario), Times.Once);
    }
    
    [TestMethod]
    public void ObtenerProyectoDTOPorIdDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        
        var proyecto = new Proyecto("nombre", "desc", DateTime.Today);
        
        gestorProyectoContoller.ObtenerProyectoPorId(proyecto.Id);
        
        mockGestor.Verify(g => g.ObtenerProyectoDTOPorId(proyecto.Id), Times.Once);
    }
    
    [TestMethod]
    public void ObtenerProyectosVisiblesDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        
        var usuario = new UsuarioVerificarPermisosDTO();
        
        gestorProyectoContoller.ObtenerProyectosVisibles(usuario);
        
        mockGestor.Verify(g => g.ObtenerProyectosVisibles(usuario), Times.Once);
    }
    
    [TestMethod]
    public void ObtenerDisponibilidadRecursoDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        
        var recurso = new RecursoCantidadDisponibleDTO();
        var fechaInicio = DateTime.Today;
        var fechaFin = DateTime.Today.AddDays(1);
        
        gestorProyectoContoller.ObtenerDisponibilidadRecurso(recurso, fechaInicio, fechaFin, 1);
        
        mockGestor.Verify(g => g.ObtenerDisponibilidadRecurso(recurso, fechaInicio, fechaFin, 1), Times.Once);
    }
    
    [TestMethod]
    public void EncontrarFechaDisponibleDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        
        var recurso = new RecursoCantidadDisponibleDTO();
        var cantidadNecesaria = 1;
        var duracionEnHoras = 1;
        
        gestorProyectoContoller.EncontrarFechaDisponible(recurso, cantidadNecesaria, duracionEnHoras);
        
        mockGestor.Verify(g => g.EncontrarFechaDisponible(recurso, cantidadNecesaria, duracionEnHoras), Times.Once);
    }
    
    [TestMethod]
    public void TareasNoCompletadasDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);

        var proyecto = new ProyectoDTO();
        
        gestorProyectoContoller.TareasNoCompletadas(proyecto);
        
        mockGestor.Verify(g => g.TareasNoCompletadas(proyecto), Times.Once);
    }
    
    [TestMethod]
    public void ObtenerTareaPorIdDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);

        var proyecto = new ProyectoDTO();
        var tarea = new Tarea();
        
        gestorProyectoContoller.ObtenerTareaPorId(tarea.Id, proyecto);
        
        mockGestor.Verify(g => g.ObtenerTareaPorId(tarea.Id, proyecto), Times.Once);
    }
    
    [TestMethod]
    public void TareasDisponiblesParaAsignarDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);

        var proyecto = new ProyectoDTO();
        var tarea = new TareaDTO();
        
        gestorProyectoContoller.TareasDisponiblesParaAsignar(tarea, proyecto);
        
        mockGestor.Verify(g => g.TareasDisponiblesParaAsignar(tarea, proyecto), Times.Once);
    }
    
    [TestMethod]
    public void AsignarMiembroATareaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);

        var proyecto = new ProyectoDTO();
        var usuario = new UsuarioDTO();
        var tarea = new Tarea();
        var usuarioQueIntentaAsignar =  new UsuarioVerificarPermisosDTO();
        
        gestorProyectoContoller.AsignarMiembroATarea(usuario, tarea.Id, usuarioQueIntentaAsignar, proyecto);
        
        mockGestor.Verify(g => g.AsignarMiembroATarea(usuario, tarea.Id, usuarioQueIntentaAsignar, proyecto), Times.Once);
    }
    
    [TestMethod]
    public void AsignarRecursoATareaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);

        var proyecto = new ProyectoDTO();
        var tarea = new Tarea();
        var recurso = new RecursoDTO();
        var usuarioQueIntentaAsignar =  new UsuarioVerificarPermisosDTO();
        var cantidad = 3;
        
        gestorProyectoContoller.AsignarRecursoATarea(usuarioQueIntentaAsignar, tarea.Id, recurso, cantidad, proyecto);
        
        mockGestor.Verify(g => g.AsignarRecursoATarea(usuarioQueIntentaAsignar, tarea.Id, recurso, cantidad, proyecto), Times.Once);
    }
    
    [TestMethod]
    public void EliminarAsignacionDeTareaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);

        var proyecto = new ProyectoDTO();
        var usuario = new UsuarioDTO();
        var tarea = new Tarea();
        var usuarioQueIntentaAsignar =  new UsuarioVerificarPermisosDTO();
        
        gestorProyectoContoller.EliminarAsignacionDeTarea(usuario, tarea.Id, usuarioQueIntentaAsignar, proyecto);
        
        mockGestor.Verify(g => g.EliminarAsignacionDeTarea(usuario, tarea.Id, usuarioQueIntentaAsignar, proyecto), Times.Once);
    }
    
    [TestMethod]
    public void DesasignarRecursoDeTareaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);

        var proyecto = new ProyectoDTO();
        var tarea = new Tarea();
        var recurso = new RecursoDTO();
        var usuarioQueIntentaAsignar =  new UsuarioVerificarPermisosDTO();
        
        gestorProyectoContoller.DesasignarRecursoDeTarea(usuarioQueIntentaAsignar, tarea.Id, recurso, proyecto);
        
        mockGestor.Verify(g => g.DesasignarRecursoDeTarea(usuarioQueIntentaAsignar, tarea.Id, recurso, proyecto), Times.Once);
    }
    
    [TestMethod]
    public void EliminarTareaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);

        var proyecto = new ProyectoDTO();
        var tarea = new Tarea();
        var recurso = new RecursoDTO();
        var usuarioQueIntentaAsignar =  new UsuarioVerificarPermisosDTO();
        
        gestorProyectoContoller.EliminarTarea(tarea.Id, usuarioQueIntentaAsignar, proyecto);
        
        mockGestor.Verify(g => g.EliminarTarea(tarea.Id, usuarioQueIntentaAsignar, proyecto), Times.Once);
    }
    
    [TestMethod]
    public void ModificarLiderDeProyectoDelegaCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);

        var proyecto = new ProyectoDTO();
        var nuevoLider = new UsuarioDTO();
        var usuarioQueIntentaAsignar =  new UsuarioVerificarPermisosDTO();
        
        gestorProyectoContoller.ModificarLiderDeProyecto(proyecto, nuevoLider, usuarioQueIntentaAsignar);
        
        mockGestor.Verify(g => g.ModificarLiderDeProyecto(proyecto, nuevoLider, usuarioQueIntentaAsignar), Times.Once);
    }
    
    [TestMethod]
    public void EliminarLiderDeProyectoDelegaCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);

        var proyecto = new ProyectoDTO();
        var nuevoLider = new UsuarioDTO();
        var usuarioQueIntentaAsignar =  new UsuarioVerificarPermisosDTO();
        
        gestorProyectoContoller.EliminarLiderDeProyecto(proyecto, usuarioQueIntentaAsignar);
        
        mockGestor.Verify(g => g.EliminarLiderDeProyecto(proyecto, usuarioQueIntentaAsignar), Times.Once);
    }
    
    [TestMethod]
    public void ExportarProyectosDelegaCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        ControllerGestorProyectos gestorProyectoContoller = new ControllerGestorProyectos(mockGestor.Object);
        
        var lider = new UsuarioDTO();

        gestorProyectoContoller.ExportarProyectosLideradosPor(lider, "CSV");
        
        mockGestor.Verify(g => g.ExportarProyectosLideradosPor(lider, "CSV"), Times.Once);
    }

    [TestMethod]
    public void RecursosUsadosPorProyectoDelegaCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        var controllerGp = new ControllerGestorProyectos(mockGestor.Object);
        var proyecto = new ProyectoDTO();

        controllerGp.RecursosUsadosPorProyecto(proyecto);
        
        mockGestor.Verify(g => g.RecursosUsadosPorProyecto(proyecto), Times.Once);
    }

    [TestMethod]
    public void DisponibilidadRecursoPorFechasDelegaCorrectamente()
    {
        var mockGestor = new Mock<IGestorProyectos>();
        var controllerGp = new ControllerGestorProyectos(mockGestor.Object);

        var recurso = new RecursoCantidadDisponibleDTO();
        var fechaInicio = DateTime.Today;
        var fechaFin = DateTime.Today.AddDays(3);

        controllerGp.DisponibilidadRecursoPorFechas(recurso, fechaInicio, fechaFin);
        
        mockGestor.Verify(g => g.DisponibilidadRecursoPorFechas(recurso, fechaInicio, fechaFin), Times.Once);
    }
}