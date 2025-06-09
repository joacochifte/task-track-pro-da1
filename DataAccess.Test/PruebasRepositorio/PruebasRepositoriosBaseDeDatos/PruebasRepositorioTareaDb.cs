using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Dominio;

namespace DataAccess.Test.PruebasRepositorio.PruebasRepositoriosBaseDeDatos;

[TestClass]
public class PruebasRepositorioTareaDb
{
    private RepositorioTareaDb _repositorio;

    [TestInitialize]
    public void Setup()
    {
        var sqlContext = HelperBdEnMemoria.ObtenerContexto("TareasTestDb");
        _repositorio = new RepositorioTareaDb(sqlContext);
    }

    [TestMethod]
    public void InstanciarRepositorioTareaDbEnMemoria()
    {
        Assert.IsInstanceOfType<RepositorioTareaDb>(_repositorio);
    }
    
    [TestMethod]
    public void ObtenerTodosPorDefectoEsVacio()
    {
        Assert.AreEqual(0, _repositorio.ObtenerTodos().Count());
    }
    
    [TestMethod]
    public void InsertarTarea()
    {
        var tarea = new Tarea("Tarea 1", "Descripcion", DateTime.Today, 4);
        _repositorio.Insertar(tarea);
        _repositorio.Guardar();
        Assert.IsTrue(_repositorio.ObtenerTodos().Contains(tarea));
    }
    
    [TestMethod]
    public void ObtenerTareaPorId()
    {
        var tarea = new Tarea("Tarea 2", "Otra", DateTime.Today, 2);
        _repositorio.Insertar(tarea);
        _repositorio.Guardar();
        Assert.AreEqual(tarea, _repositorio.ObtenerPorId(tarea.Id));
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ObtenerTareaPorIdQueNoExiste()
    {
        _repositorio.ObtenerPorId(9939339);
    }


}