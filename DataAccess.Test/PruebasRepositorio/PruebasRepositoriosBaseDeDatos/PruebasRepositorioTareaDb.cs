using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Dominio;
using Dominio.Enums;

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
    public void ObtenerTareaPorIdQueNoExisteTiraExcepcion()
    {
        _repositorio.ObtenerPorId(9939339);
    }
    
    [TestMethod]
    public void ActualizarTarea()
    {
        var tarea = new Tarea("Original", "Desc", DateTime.Today, 2);
        _repositorio.Insertar(tarea);
        _repositorio.Guardar();

        var id = tarea.Id;
        const string nuevoTitulo = "Modificada";
        tarea.Titulo = nuevoTitulo;

        _repositorio.Actualizar(tarea);
        _repositorio.Guardar();

        Assert.AreEqual(nuevoTitulo, _repositorio.ObtenerPorId(id).Titulo);
    }
    
    [TestMethod]
    public void BorrarTarea()
    {
        var tarea = new Tarea("Eliminar", "Desc", DateTime.Today, 1);
        _repositorio.Insertar(tarea);
        _repositorio.Guardar();
        _repositorio.Borrar(tarea.Id);
        _repositorio.Guardar();

        Assert.IsFalse(_repositorio.ObtenerTodos().Contains(tarea));
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void BorrarPorIdNoExistenteTiraExcepcion()
    {
        _repositorio.Borrar(992399);
    }

    [TestMethod]
    public void TareaIncluyeSusRecursos()
    {
        var recurso = new Recurso(){Nombre = "Recurso 1"};
        var tarea = new Tarea("T1", "desc", DateTime.Today, 2);
        tarea.AgregarRecurso(recurso, 1);

        _repositorio.Insertar(tarea);
        _repositorio.Guardar();

        var recuperada = _repositorio.ObtenerPorId(tarea.Id);
        Assert.IsTrue(recuperada.Recursos.Any(rt => rt.Recurso.Nombre.Equals("Recurso 1")));
    }
    
    [TestMethod]
    public void TareaIncluyeUsuariosAsignados()
    {
        var usuario = new Usuario { Email = "prueba@gmail.com" };
        var tarea = new Tarea("Tarea", "desc", DateTime.Today, 1);
        tarea.UsuariosAsignados.Add(usuario);

        _repositorio.Insertar(tarea);
        _repositorio.Guardar();

        var recuperada = _repositorio.ObtenerPorId(tarea.Id);
        Assert.IsTrue(recuperada.UsuariosAsignados.Any(u => u.Email == "prueba@gmail.com"));
    }
    
    [TestMethod]
    public void TareaIncluyeDependenciasYSucesores()
    {
        var t1 = new Tarea("T1", "desc", DateTime.Today, 1);
        var t2 = new Tarea("T2", "desc", DateTime.Today, 2);
        
        _repositorio.Insertar(t1);
        _repositorio.Insertar(t2);

        var dependencia = new Dependencia { Tarea = t1, Tipo = TipoDependencia.FinalAInicio };
        t2.AgregarDependencia(dependencia);

        _repositorio.Guardar();

        var t2Recuperada = _repositorio.ObtenerPorId(t2.Id);
        Assert.IsTrue(t2Recuperada.Dependencias.Any(d => d.Tarea.Titulo == "T1"));

        var t1Recuperada = _repositorio.ObtenerPorId(t1.Id);
        Assert.IsTrue(t1Recuperada.Sucesores.Any(s => s.Tarea.Titulo == "T2"));
    }


}   