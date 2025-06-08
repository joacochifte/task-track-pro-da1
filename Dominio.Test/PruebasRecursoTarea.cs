namespace Dominio.Test;

[TestClass]
public class PruebasRecursoTarea
{
    private RecursoTarea _recursoTarea;
    
    [TestInitialize]
    public void Setup()
    {
        _recursoTarea = new RecursoTarea();
    }
    
    [TestMethod]
    public void ConstruirRecursoTarea()
    {
        Assert.IsInstanceOfType<RecursoTarea>(_recursoTarea);
    }

    [TestMethod]
    public void ObtenerCantidadPorDefectoEn1()
    {
        Assert.AreEqual(1, _recursoTarea.Cantidad);
    }

    [TestMethod]
    public void EstablecerCantidad()
    {
        const int NuevoValor = 3;   
        _recursoTarea.Cantidad = NuevoValor;
        Assert.AreEqual(NuevoValor, _recursoTarea.Cantidad);
    }

    [TestMethod]
    public void EstablecerRecurso()
    {
        var recurso = new Recurso();
        _recursoTarea.Recurso = recurso;
        Assert.AreEqual(recurso, _recursoTarea.Recurso);
    }

    [TestMethod]
    public void EstablecerTarea()
    {
        var tarea = new Tarea();
        _recursoTarea.Tarea = tarea;
        Assert.AreEqual(tarea, _recursoTarea.Tarea);
    }

}