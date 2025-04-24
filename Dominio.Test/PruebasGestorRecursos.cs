using Dominio.Excepciones;

namespace Dominio.Test;

[TestClass]
public class PruebasGestorRecursos
{
    private GestorRecursos _gr;
    
    [TestInitialize]
    public void Setup()
    {
        _gr = new GestorRecursos();
    }
    
    [TestMethod]
    public void CrearGestorRecursos()
    {
        Assert.IsInstanceOfType<GestorRecursos>(_gr);
    }

    [TestMethod]
    public void ObtenerListaRecursos()
    {
        CollectionAssert.AreEqual(new List<Recurso>(), _gr.Recursos);
    }

    [TestMethod]
    public void AgregarRecursoComoObjeto()
    {
        var recurso = new Recurso();
        _gr.AgregarRecurso(recurso);
        CollectionAssert.Contains(_gr.Recursos, recurso);
    }

    [TestMethod]
    [ExpectedException(typeof(RecursoYaExisteException))]
    public void AgregarRecursoYaExistenteComoObjeto()
    {
        var recurso = new Recurso();
        recurso.Nombre = "Nombre";
        _gr.AgregarRecurso(recurso);
        _gr.AgregarRecurso(recurso);
    }

    [TestMethod]
    public void AgregarRecursoPorAtributos()
    {
        _gr.AgregarRecurso("Nombre", "Tipo", "");
        Assert.IsTrue(_gr.Recursos.Any(r => r.Nombre == "Nombre" && r.Tipo == "Tipo"));
    }

    [TestMethod]
    public void AgregarRecursoPorAtributosSinDescripcion()
    {
        _gr.AgregarRecurso("Nombre", "Tipo");
        Assert.AreEqual("", _gr.Recursos.First().Descripcion);
    }

    [TestMethod]
    [ExpectedException(typeof(RecursoYaExisteException))]
    public void AgregarRecursoPorAtributosQueYaExiste()
    {
        _gr.AgregarRecurso("Nombre", "Tipo");
        _gr.AgregarRecurso("Nombre", "Tipo");
    }
}