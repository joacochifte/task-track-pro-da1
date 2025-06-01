using DataAccess.Repositorios.RepositoriosBaseDeDatos;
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

}
