using AutoMapper;
using DataAccess;
using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Dominio;
using DTO;

namespace Gestores.Test;

[TestClass]
public class PruebasGestorTareas
{
    private GestorProyectos _gp;
    private GestorTareas _gt;

    [TestInitialize]
    public void Setup()
    {
        var nombreBd = Guid.NewGuid().ToString("N");
        var context = HelperBdEnMemoria.ObtenerContexto(nombreBd);
        var repositorioProyecto = new RepositorioProyectoDb(context);
        var repositorioTarea = new RepositorioTareaDb(context);
        var repositorioRecurso = new RepositorioRecursoDb(context);
        var repositorioUsuario = new RepositorioUsuarioDb(context);
        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<Mapper>();
        });
        var mapperSinRepos = mapperConfig.CreateMapper();
        var mapper = new Mapper(repositorioProyecto, repositorioUsuario, repositorioRecurso, repositorioTarea, mapperSinRepos);
        _gp = new GestorProyectos(repositorioProyecto, mapper);
        _gt = new GestorTareas(repositorioTarea, mapper);
    }
    
    
    [TestMethod]
    public void CrearGestorTareas()
    {
        Assert.IsInstanceOfType<GestorTareas>(_gt);
    }
    
    [TestMethod]
    public void RecursosSinCantidadesDelegaEnLaTareaCorrectamente()
    {
        var tarea = new Tarea();
        var recurso1 =  new Recurso() {Nombre = "Recurso1"};
        var recurso2 =  new Recurso() {Nombre = "Recurso2"};
        
        tarea.AgregarRecurso(recurso1, 3);
        tarea.AgregarRecurso(recurso2, 2);
        
        var res = _gt.RecursosSinCantidades(tarea);
        
        CollectionAssert.AreEqual(new List<Recurso> { recurso1, recurso2 }, res);
    }
    
    [TestMethod]
    public void BloquearTareaDelegaEnLaTareaCorrectamente()
    {
        var tarea = new Tarea();
        
        _gt.BloquearTarea(tarea);
        
        Assert.IsTrue(tarea.Estado == EstadoTarea.Bloqueado);
    }
    
    [TestMethod]
    public void EstablecerTareaPendienteDelegaEnLaTareaCorrectamente()
    {
        var tarea = new Tarea();
        
        _gt.EstablecerTareaPendiente(tarea);
        
        Assert.IsTrue(tarea.Estado == EstadoTarea.Pendiente);
    }
    
    [TestMethod]
    public void CompletarTareaDelegaEnLaTareaCorrectamente()
    {
        var tarea = new Tarea();
        
        _gt.CompletarTarea(tarea);
        
        Assert.IsTrue(tarea.Estado == EstadoTarea.Completado);
    }
    
    [TestMethod]
    public void AgregarDependenciaDelegaEnLaTareaCorrectamente()
    {
        var tarea = new Tarea();
        var tareaDependencia = new Tarea();
        var dependencia = new Dependencia() {Tarea = tareaDependencia};
        
        _gt.AgregarDependencia(tarea, dependencia);
        
        CollectionAssert.AreEqual(new List<Dependencia> { dependencia }, tarea.Dependencias);
    }
    
    [TestMethod]
    public void EliminarDependencia()
    {
        var proyecto = new Proyecto();
        var admin = new Usuario { EsAdminSistema = true };
        _gp.AgregarProyecto(proyecto, admin);
        
        var t1 = new Tarea() { Titulo = "T1" };
        var t2 = new Tarea() { Titulo = "T2" };
        _gp.AgregarTareaAProyecto(proyecto, t1, admin);
        _gp.AgregarTareaAProyecto(proyecto, t2, admin);
        var dep = new Dependencia()
        {
            Tarea = t1
        }; 
        _gt.AgregarDependencia(t2, dep);

        var t2Dto = new TareaDTO { Id = t2.Id };
        _gt.EliminarDependencia(t2Dto, t1.Id);
        
        CollectionAssert.DoesNotContain(t2.Dependencias, dep);
    }

    [TestMethod]
    public void EliminarDependenciaTambienEliminaSucesorDeLaOtraTarea()
    {
        var admin = new Usuario { EsAdminSistema = true };
        var proyecto = new Proyecto();
        _gp.AgregarProyecto(proyecto, admin);
        
        var t1 = new Tarea() { Titulo = "T1" };
        var t2 = new Tarea() { Titulo = "T2" };
        var dep = new Dependencia
        {
            Tarea = t1
        };
        
        _gp.AgregarTareaAProyecto(proyecto, t1, admin);
        _gp.AgregarTareaAProyecto(proyecto, t2, admin);
        
        _gt.AgregarDependencia(t2, dep);
        
        var t2Dto = new TareaDTO { Id = t2.Id };
        _gt.EliminarDependencia(t2Dto, t1.Id);
        
        Assert.IsFalse(t1.Sucesores.Any(s => s.Tarea.Equals(t2)));
    }
    
    [TestMethod]
    public void EliminarDependenciaEjecutaCaminoCritico()
    {
        var administrador = new Usuario() { EsAdminSistema = true };
        var proyecto = new Proyecto();
        _gp.AgregarProyecto(proyecto, administrador);
        var tarea1 = new Tarea("Tarea 1", "desc", 2) { Proyecto = proyecto, ComienzoMasTemprano = 1};
        var tarea2 = new Tarea("Tarea 2", "desc", 7) { Proyecto = proyecto, ComienzoMasTemprano = 9};
        _gp.AgregarTareaAProyecto(proyecto, tarea1, administrador);
        _gp.AgregarTareaAProyecto(proyecto, tarea2, administrador);
        
        var dependencia = new Dependencia { Tarea = tarea2 };
        _gt.AgregarDependencia(tarea1, dependencia);

        var comienzoMasTempranoAntes = tarea1.ComienzoMasTemprano;
        
        var tarea1Dto = new TareaDTO { Id = tarea1.Id };
        _gt.EliminarDependencia(tarea1Dto, tarea2.Id);
        
        Assert.AreNotEqual(comienzoMasTempranoAntes, tarea1.ComienzoMasTemprano);
    }
    
}