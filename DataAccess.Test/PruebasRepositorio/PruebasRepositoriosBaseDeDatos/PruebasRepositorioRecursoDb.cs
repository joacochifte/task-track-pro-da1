using DataAccess.Repositorios.RepositoriosBaseDeDatos;

namespace DataAccess.Test.PruebasRepositorio.PruebasRepositoriosBaseDeDatos;

[TestClass]
public class PruebasRepositorioRecursoDb
{
    private RepositorioRecursoDb _repositorio;

    [TestInitialize]
    public void Setup()
    {
        var sqlContext = HelperBdEnMemoria.ObtenerContexto("PruebasRecursos");
        _repositorio = new RepositorioRecursoDb(sqlContext);
    }

    [TestMethod]
    public void InstanciarRepositorioRecursoDbEnMemoria()
    {
        Assert.IsInstanceOfType<RepositorioRecursoDb>(_repositorio);
    }
}
