using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Dominio;

namespace DataAccess.Test.PruebasRepositorio.PruebasRepositoriosBaseDeDatos;

[TestClass]
public class PruebasRepositorioProyectoDb
{
    private RepositorioProyectoDb _repositorio;

    [TestInitialize]
    public void Setup()
    {
        var contexto = HelperBdEnMemoria.ObtenerContexto();
        _repositorio = new RepositorioProyectoDb(contexto);
    }

    [TestMethod]
    public void InstanciarRepositorioProyectoDbEnMemoria()
    {
        Assert.IsInstanceOfType(_repositorio, typeof(RepositorioProyectoDb));
    }
    
    [TestMethod]
    public void ObtenerTodosPorDefectoEsVacia()
    {
        Assert.AreEqual(0, _repositorio.ObtenerTodos().Count());
    }
    
    [TestMethod]
    public void InsertarProyecto()
    {
        var proyecto = new Proyecto();
    
        _repositorio.Insertar(proyecto);
        _repositorio.Guardar();

        Assert.IsTrue(_repositorio.ObtenerTodos().Contains(proyecto));
    }

}
