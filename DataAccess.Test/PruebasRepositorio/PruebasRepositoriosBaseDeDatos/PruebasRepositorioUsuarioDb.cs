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
        var sqlContext = HelperBdEnMemoria.ObtenerContexto("PruebasUsuarios");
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
        _repositorio.Insertar(usuario);
        _repositorio.Guardar();

        var id = usuario.Id;
        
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

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void IdNoExistenteTiraExcepcion()
    {
        _repositorio.ObtenerPorId(10000);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void BorrarPorIdNoExistenteTiraExcepcion()
    {
        _repositorio.Borrar(10000);
    }

    [TestMethod]
    public void ElUsuarioIncluyeSuListaDeProyectos()
    {
        var usuario = new Usuario
        {
            Email = "prueba@mail.com"
        };
        var proyecto = new Proyecto
        {
            Nombre = "Nombre del proyecto"
        };
        usuario.AsignarAProyecto(proyecto);
        
        _repositorio.Insertar(usuario);

        var usuarioObtenido = _repositorio.ObtenerPorId(usuario.Id);
        Assert.IsTrue(usuarioObtenido.ProyectosEnLosQueEsMiembro.Contains(proyecto));
    }

    [TestMethod]
    public void ElUsuarioIncluyeSuListaDeTareasAsignadas()
    {
        var usuario = new Usuario
        {
            Email = "mail@prueba.com"
        };

        const string tituloTarea = "Título";
        
        var tarea = new Tarea
        {
            Titulo = tituloTarea
        };
        
        usuario.TareasAsignadas.Add(tarea);

        _repositorio.Insertar(usuario);
        
        var usuarioObtenido = _repositorio.ObtenerPorId(usuario.Id);
        Assert.IsTrue(usuarioObtenido.TareasAsignadas.Any(t => t.Titulo == tituloTarea));
    }

    [TestMethod]
    public void ElUsuarioIncluyeSuListaDeAlertas()
    {
        var usuario = new Usuario
        {
            Email = "mail@prueba.com"
        };

        const string tituloAlerta = "Título";

        var alerta = new Alerta
        {
            Titulo = tituloAlerta,
            Mensaje = ""
        };
        
        usuario.AgregarAlerta(alerta);
        
        _repositorio.Insertar(usuario);

        var usuarioObtenido = _repositorio.ObtenerPorId(usuario.Id);
        
        Assert.IsTrue(usuarioObtenido.Alertas.Any(a => a.Titulo == tituloAlerta));
    }

    [TestMethod]
    public void UsuarioIncluyeSuHashYSal()
    {
        const string contrasena = "Pass_User1";
        
        var usuario = new Usuario(contrasena);
        
        _repositorio.Insertar(usuario);

        var usuarioObtenido = _repositorio.ObtenerPorId(usuario.Id);
        
        Assert.IsTrue(usuarioObtenido.ComprobarContrasena(contrasena));
    }
}