using Dominio;
using Gestores.Repositorios;

namespace Gestores.Test.PruebasRepositorio;

// Se usa la clase concreta Usuario para testear el repositorio genérico.
[TestClass]
public class PruebasRepositorioEnMemoria
{
    [TestMethod]
    public void Instanciacion()
    {
        var repo = new RepositorioEnMemoria<Usuario>();
        Assert.IsInstanceOfType<RepositorioEnMemoria<Usuario>>(repo);
    }

    [TestMethod]
    public void ObtenerTodosPorDefectoListaVacia()
    {
        var repo = new RepositorioEnMemoria<Usuario>();
        CollectionAssert.AreEqual(new List<Usuario>(), repo.ObtenerTodos().ToList());
    }

    [TestMethod]
    public void InsertarElemento()
    {
        var repo = new RepositorioEnMemoria<Usuario>();
        var usuario = new Usuario();
        repo.Insertar(usuario);
        CollectionAssert.Contains(repo.ObtenerTodos().ToList(), usuario);
    }
    
    [TestMethod]
    public void BuscarPorId()
    {
        var repo = new RepositorioEnMemoria<Usuario>();
        var usuario = new Usuario();
        repo.Insertar(usuario);
        Assert.AreEqual(usuario, repo.ObtenerPorId(usuario.Id));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void BuscarPorIdTiraArgumentExceptionCuandoNoExisteEntidadConId()
    {
        var repo = new RepositorioEnMemoria<Usuario>();
        repo.ObtenerPorId(0);
    }

    [TestMethod]
    public void BorrarElemento()
    {
        var repo = new RepositorioEnMemoria<Usuario>();
        var usuario = new Usuario();
        repo.Insertar(usuario);
        repo.Borrar(usuario.Id);
        CollectionAssert.AreEqual(new List<Usuario>(), repo.ObtenerTodos().ToList());
    }
}