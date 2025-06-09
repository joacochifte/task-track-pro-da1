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


}