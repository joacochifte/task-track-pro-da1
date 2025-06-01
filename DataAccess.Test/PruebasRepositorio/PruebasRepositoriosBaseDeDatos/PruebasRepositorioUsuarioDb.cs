using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Dominio;

namespace DataAccess.Test.PruebasRepositorio.PruebasRepositoriosBaseDeDatos;

[TestClass]
public class PruebasRepositorioUsuarioDb
{
    private RepositorioUsuarioDb _repositorio;
    
    [TestInitialize]
    public void Setup()
    {
        var sqlContext = HelperBdEnMemoria.ObtenerContexto();
        _repositorio = new RepositorioUsuarioDb(sqlContext);
    }
    
    [TestMethod]
    public void InstanciarRepositorioUsuarioDbEnMemoria()
    {
        Assert.IsInstanceOfType<RepositorioUsuarioDb>(_repositorio);
    }

    [TestMethod]
    public void ObtenerTodosPorDefectoEsVacia()
    {
        Assert.AreEqual(0, _repositorio.ObtenerTodos().Count());
    }

    [TestMethod]
    public void InsertarUsuario()
    {
        var usuario = new Usuario();
        _repositorio.Insertar(usuario);
        _repositorio.Guardar();
        Assert.IsTrue(_repositorio.ObtenerTodos().Contains(usuario));
    }

    [TestMethod]
    public void ObtenerUsuarioPorId()
    {
        var usuario = new Usuario();
        _repositorio.Insertar(usuario);
        _repositorio.Guardar();
        Assert.AreEqual(usuario, _repositorio.ObtenerPorId(usuario.Id));
    }

    [TestMethod]
    public void ActualizarUsuario()
    {
        var usuario = new Usuario();
        var id = usuario.Id;
        _repositorio.Insertar(usuario);
        _repositorio.Guardar();

        const string nuevoNombre = "Nuevo nombre";
        usuario.Nombre = nuevoNombre;
        _repositorio.Actualizar(usuario);
        _repositorio.Guardar();
        
        Assert.AreEqual(nuevoNombre, _repositorio.ObtenerPorId(id).Nombre);
    }

    [TestMethod]
    public void BorrarUsuario()
    {
        var usuario = new Usuario
        {
            Email = "mail@prueba.com"
        };
        _repositorio.Insertar(usuario);
        _repositorio.Guardar();
        _repositorio.Borrar(usuario.Id);
        _repositorio.Guardar();
        
        
        
        Assert.IsFalse(_repositorio.ObtenerTodos().Contains(usuario));
    }
}