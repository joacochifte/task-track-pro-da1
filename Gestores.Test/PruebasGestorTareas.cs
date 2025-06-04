using Dominio;

namespace Gestores.Test;

[TestClass]
public class PruebasGestorTareas
{
    [TestMethod]
    public void CrearGestorTareas()
    {
        GestorTareas gestorTareas = new GestorTareas();
        Assert.IsInstanceOfType<GestorTareas>(gestorTareas);
    }
    
    [TestMethod]
    public void RecursosSinCantidadesDelegaEnLaTareaCorrectamente()
    {
        var gestorTareas = new GestorTareas();
        var tarea = new Tarea();
        var recurso1 =  new Recurso() {Nombre = "Recurso1"};
        var recurso2 =  new Recurso() {Nombre = "Recurso2"};
        
        tarea.Recursos.Add(recurso1, 3);
        tarea.Recursos.Add(recurso2, 2);
        
        var res = gestorTareas.RecursosSinCantidades(tarea);
        
        CollectionAssert.AreEqual(new List<Recurso> { recurso1, recurso2 }, res);
    }
    
    [TestMethod]
    public void BloquearTareaDelegaEnLaTareaCorrectamente()
    {
        var gestorTareas = new GestorTareas();
        var tarea = new Tarea();
        
        gestorTareas.BloquearTarea(tarea);
        
        Assert.IsTrue(tarea.Estado == EstadoTarea.Bloqueado);
    }
    
    [TestMethod]
    public void EstablecerTareaPendienteDelegaEnLaTareaCorrectamente()
    {
        var gestorTareas = new GestorTareas();
        var tarea = new Tarea();
        
        gestorTareas.EstablecerTareaPendiente(tarea);
        
        Assert.IsTrue(tarea.Estado == EstadoTarea.Pendiente);
    }
    
    [TestMethod]
    public void CompletarTareaDelegaEnLaTareaCorrectamente()
    {
        var gestorTareas = new GestorTareas();
        var tarea = new Tarea();
        
        gestorTareas.CompletarTarea(tarea);
        
        Assert.IsTrue(tarea.Estado == EstadoTarea.Completado);
    }
    
    [TestMethod]
    public void AgregarDependenciaDelegaEnLaTareaCorrectamente()
    {
        var gestorTareas = new GestorTareas();
        var tarea = new Tarea();
        var tareaDependencia = new Tarea();
        var dependencia = new Dependencia() {Tarea = tareaDependencia};
        
        gestorTareas.AgregarDependencia(tarea, dependencia);
        
        CollectionAssert.AreEqual(new List<Dependencia> { dependencia }, tarea.Dependencias);
    }
    
    [TestMethod]
    public void EliminarDependenciaDelegaEnLaTareaCorrectamente()
    {
        var gestorTareas = new GestorTareas();
        var tarea = new Tarea();
        var tareaDependencia1 = new Tarea();
        var tareaDependencia2 = new Tarea();
        var dependencia1 = new Dependencia() {Tarea = tareaDependencia1};
        var dependencia2 = new Dependencia() {Tarea = tareaDependencia2};
        
        tarea.Dependencias.Add(dependencia1);
        tarea.Dependencias.Add(dependencia2);
        
        gestorTareas.EliminarDependencia(tarea, tareaDependencia1.Id);
        
        CollectionAssert.AreEqual(new List<Dependencia> {dependencia2}, tarea.Dependencias);
    }
}