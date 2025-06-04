using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Dominio;
using Microsoft.EntityFrameworkCore;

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
    public void ObtenerTodosPorDefectoEsVacia()
    {
        Assert.AreEqual(0, _repositorio.ObtenerTodos().Count());
    }
    
    [TestMethod]
    public void InstanciarRepositorioRecursoDbEnMemoria()
    {
        Assert.IsInstanceOfType<RepositorioRecursoDb>(_repositorio);
    }
    
    [TestMethod]
    public void ObtenerRecursoPorId()
    {
        var recurso = new Recurso();
        recurso.Nombre = "Recurso 12";
        _repositorio.Insertar(recurso);
        _repositorio.Guardar();

        var recursoObtenido = _repositorio.ObtenerPorId(recurso.Id);

        Assert.AreEqual(recurso, recursoObtenido);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void IdNoExistenteTiraExcepcion()
    {
        _repositorio.ObtenerPorId(10000);
    }
    
    [TestMethod]
    public void ActualizarRecurso()
    {
        var recurso = new Recurso();
        _repositorio.Insertar(recurso);

        var id = recurso.Id;
        
        const string nuevoNombre = "Nuevo nombre";
        recurso.Nombre = nuevoNombre;
        _repositorio.Actualizar(recurso);

        
        Assert.AreEqual(nuevoNombre, _repositorio.ObtenerPorId(id).Nombre);
    }
    
    [TestMethod]
    public void BorrarRecurso()
    {
        var recurso = new Recurso()
        {
            Nombre = "Recurso 1"
        };
        _repositorio.Insertar(recurso);
        _repositorio.Borrar(recurso.Id);
        
        Assert.IsFalse(_repositorio.ObtenerTodos().Contains(recurso));
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void BorrarRecursoPorIdNoExistenteTiraExcepcion()
    {
        _repositorio.Borrar(10000);
    }
    
    
    [TestMethod]
    public void InsertarRecurso()
    {
        var recurso = new Recurso() { Nombre = "Recurso insertar" };
        _repositorio.Insertar(recurso);
        _repositorio.Guardar();
        Assert.IsTrue(_repositorio.ObtenerTodos().Contains(recurso));
    }
    
    [TestMethod]
    public void InsertarDosRecursos()
    {
        var r1 = new Recurso { Nombre = "R1" };
        var r2 = new Recurso { Nombre = "R2" };

        _repositorio.Insertar(r1);
        _repositorio.Insertar(r2);
        _repositorio.Guardar();

        var todos = _repositorio.ObtenerTodos();
        Assert.IsTrue(todos.Any(r => r.Nombre == "R1"));
        Assert.IsTrue(todos.Any(r => r.Nombre == "R2"));
    }
    
    [TestMethod]
    public void ActualizarDatosDelRecurso()
    {
        var recurso = new Recurso { Nombre = "Recurso", Tipo = "Viejo", Descripcion = "Desc", CantidadDisponible = 1 };
        _repositorio.Insertar(recurso);
        _repositorio.Guardar();

        recurso.Tipo = "Nuevo";
        recurso.Descripcion = "Nueva descripcion";
        recurso.CantidadDisponible = 5;
        _repositorio.Actualizar(recurso);
        _repositorio.Guardar();

        var actualizado = _repositorio.ObtenerPorId(recurso.Id);
        Assert.AreEqual("Nuevo", actualizado.Tipo);
        Assert.AreEqual("Nueva descripcion", actualizado.Descripcion);
        Assert.AreEqual(5, actualizado.CantidadDisponible);
    }
    
    [TestMethod]
    public void InsertarRecursoConProyecto()
    {
        var proyecto = new Proyecto { Nombre = "Proyecto A" };

        var recurso = new Recurso { Nombre = "RecursoConProyecto", Tipo = "Tipo", CantidadDisponible = 5 };
        recurso.IncrementarProyectos(proyecto);

        _repositorio.Insertar(recurso);
        _repositorio.Guardar();

        var obtenido = _repositorio.ObtenerPorId(recurso.Id);
        Assert.IsNotNull(obtenido.ObtenerProyectoExclusivo());
    }
    
    [TestMethod]
    public void InsertarRecursoConCantidadDisponibleCorrecta()
    {
        var recurso = new Recurso
        {
            Nombre = "Recurso Con Cantidad Disponible ",
            Tipo = "Software",
            CantidadDisponible = 10
        };
        _repositorio.Insertar(recurso);
        _repositorio.Guardar();

        var recursoObtenido = _repositorio.ObtenerPorId(recurso.Id);
        Assert.AreEqual(10, recursoObtenido.CantidadDisponible);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void InsertarRecursoConNombreVacioTiraExcepcion()
    {
        var recurso = new Recurso { Nombre = "" };
        _repositorio.Insertar(recurso);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void InsertarRecursoConTipoVacioTiraExcepcion()
    {
        var recurso = new Recurso { Nombre = "RecursoConTipoVacio", Tipo = "" };
        _repositorio.Insertar(recurso);
    }

    
}
