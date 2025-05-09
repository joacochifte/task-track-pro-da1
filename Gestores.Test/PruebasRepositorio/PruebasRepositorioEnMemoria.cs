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
}