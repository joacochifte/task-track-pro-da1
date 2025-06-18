using DTO;
using Gestores.Interfaces;
using Moq;

namespace Controllers.Test;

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
    
    [TestMethod]
    public void AgregarDependenciaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorTareas>();
        var controlador = new ControllerGestorTareas(mockGestor.Object);

        var tareaDTO = new TareaDTO();
        var dependenciaDTO = new DependenciaDTO();
        
        controlador.AgregarDependencia(tareaDTO, dependenciaDTO);
        
        mockGestor.Verify(g => g.AgregarDependencia(tareaDTO, dependenciaDTO), Times.Once);
    }
    
    [TestMethod]
    public void EliminarDependenciaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorTareas>();
        var controlador = new ControllerGestorTareas(mockGestor.Object);

        var tareaDTO = new TareaDTO();
        var dependenciaDTO = new TareaDTO();
        
        controlador.EliminarDependencia(tareaDTO, dependenciaDTO.Id);
        
        mockGestor.Verify(g => g.EliminarDependencia(tareaDTO, dependenciaDTO.Id), Times.Once);
    }

    [TestMethod]
    public void ModificarDuracionDeTareaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorTareas>();
        var controlador = new ControllerGestorTareas(mockGestor.Object);

        var tareaDTO = new TareaDTO();


        controlador.ModificarDuracionDeTarea(tareaDTO, 3);
        
        mockGestor.Verify(g => g.ModificarDuracion(tareaDTO, 3), Times.Once);
    }
    
    [TestMethod]
    public void MarcarTareaComoAtrasadaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorTareas>();
        var controlador = new ControllerGestorTareas(mockGestor.Object);
        var tareaDto = new TareaDTO();

        controlador.MarcarTareaComoAtrasada(tareaDto);

        mockGestor.Verify(g => g.MarcarTareaComoAtrasada(tareaDto), Times.Once);
    }
    
    [TestMethod]
    public void MarcarTareaComoNoAtrasadaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorTareas>();
        var controlador = new ControllerGestorTareas(mockGestor.Object);
        var tareaDto = new TareaDTO();

        controlador.MarcarTareaComoNoAtrasada(tareaDto);

        mockGestor.Verify(g => g.MarcarTareaComoNoAtrasada(tareaDto), Times.Once);
    }

    [TestMethod]
    public void UsoTotalDeRecursoDelegaCorrectamente()
    {
        var mockGestor = new Mock<IGestorTareas>();
        var controllerGt = new ControllerGestorTareas(mockGestor.Object);

        var tareaDto = new TareaDTO();
        var recursoDto = new RecursoDTO();
        
        controllerGt.UsoTotalDeRecurso(tareaDto, recursoDto);
        
        mockGestor.Verify(g => g.UsoTotalDeRecurso(tareaDto, recursoDto), Times.Once);
    }

    [TestMethod]
    public void RecursosUsadosPorTareaDelegaCorrectamente()
    {
        var mockGestor = new Mock<IGestorTareas>();
        var controllerGt = new ControllerGestorTareas(mockGestor.Object);

        var tareaDto = new TareaDTO();

        controllerGt.RecursosUsadosPorTarea(tareaDto);
        
        mockGestor.Verify(g => g.RecursosUsadosPorTarea(tareaDto), Times.Once);
    }
    
    [TestMethod]
    public void EliminarTareaDelegaEnElGestorCorrectamente()
    {
        var mockGestor = new Mock<IGestorTareas>();
        ControllerGestorTareas gestorProyectoContoller = new ControllerGestorTareas(mockGestor.Object);

        var proyecto = new ProyectoDTO();
        var tareaDto = new TareaDTO();
        var recurso = new RecursoDTO();
        var usuarioQueIntentaAsignar =  new UsuarioVerificarPermisosDTO();
        
        gestorProyectoContoller.EliminarTarea(tareaDto.Id, proyecto, usuarioQueIntentaAsignar);
        
        mockGestor.Verify(g => g.EliminarTarea(tareaDto.Id, proyecto, usuarioQueIntentaAsignar), Times.Once);
    }
    
        
    [TestMethod]
    public void ModificarFechaInicioDeTareaDelegaCorrectamenteEnGestor()
    {
        var mockGestor = new Mock<IGestorTareas>();
        var controllerGp = new ControllerGestorTareas(mockGestor.Object);

        var tareaDto = new TareaDTO();
        var nuevaFecha = DateTime.Today;
        
        controllerGp.ModificarFechaInicioDeTarea(tareaDto, nuevaFecha);

        mockGestor.Verify(g => g.ModificarFechaInicio(tareaDto, nuevaFecha), Times.Once);
    }

}