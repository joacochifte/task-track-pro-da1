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
        var contexto = HelperBdEnMemoria.ObtenerContexto("PruebasProyecto");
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
        var admin = new Usuario { EsAdminSistema = true };
        var proyecto = new Proyecto("A", "", DateTime.Today, admin);
    
        _repositorio.Insertar(proyecto);
        _repositorio.Guardar();

        Assert.IsTrue(_repositorio.ObtenerTodos().Contains(proyecto));
    }
    
    [TestMethod]
    public void ObtenerProyectoPorId()
    {
        var proyecto = new Proyecto("Proyecto 1", "Desc", DateTime.Today, new Usuario());
        _repositorio.Insertar(proyecto);
        _repositorio.Guardar();

        var proyectoObtenido = _repositorio.ObtenerPorId(proyecto.Id);

        Assert.AreEqual(proyecto, proyectoObtenido);
    }
    
    [TestMethod]
    public void ActualizarProyecto()
    {
        var proyecto = new Proyecto("Nombre original", "Desc", DateTime.Today, new Usuario());
        _repositorio.Insertar(proyecto);
        _repositorio.Guardar();

        var nuevoNombre = "Nombre actualizado";
        var nuevaDesc = "Desc actualizado";
        proyecto.Nombre = nuevoNombre;
        proyecto.Descripcion = nuevaDesc;

        _repositorio.Actualizar(proyecto);
        _repositorio.Guardar();

        var actualizado = _repositorio.ObtenerPorId(proyecto.Id);
        Assert.AreEqual(nuevoNombre, actualizado.Nombre);
        Assert.AreEqual(nuevaDesc, actualizado.Descripcion);
    }
    
    [TestMethod]
    public void BorrarProyecto()
    {
        var proyecto = new Proyecto("P1", "desc", DateTime.Today, new Usuario());
        _repositorio.Insertar(proyecto);
        _repositorio.Guardar();

        _repositorio.Borrar(proyecto.Id);
        _repositorio.Guardar();

        Assert.IsFalse(_repositorio.ObtenerTodos().Contains(proyecto));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void BuscarIdDeProyectoNoExistenteTiraExcepcion()
    {
        _repositorio.ObtenerPorId(1000);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void BorrarProyectoNoExistenteTiraExcepcion()
    {
        _repositorio.Borrar(1000);
    }

    [TestMethod]
    public void ObtenerProyectoIncluyeMiembrosDelProyecto()
    {
        var proyecto = new Proyecto
        {
            Nombre = "Nombre proyecto",
            Administrador = new Usuario()
        };

        var usuario = new Usuario
        {
            Email = "mail@prueba.com"
        };
        
        proyecto.AgregarMiembro(usuario);

        _repositorio.Insertar(proyecto);

        var proyectoObtenido = _repositorio.ObtenerPorId(proyecto.Id);
        
        Assert.IsTrue(proyectoObtenido.MiembrosDelProyecto.Contains(usuario));
    }

    [TestMethod]
    public void ObtenerProyectoIncluyeTareasDelProyecto()
    {
        var proyecto = new Proyecto
        {
            Nombre = "Nombre",
            Administrador = new Usuario()
        };

        const string tituloTarea = "Título";
        
        var tarea = new Tarea
        {
            Titulo = tituloTarea
        };

        var admin = new Usuario
        {
            EsAdminSistema = true
        };
        
        proyecto.AgregarTarea(tarea, admin);

        _repositorio.Insertar(proyecto);

        var proyectoObtenido = _repositorio.ObtenerPorId(proyecto.Id);
        
        Assert.IsTrue(proyectoObtenido.Tareas.Any(t => t.Titulo == tituloTarea));

    }

    [TestMethod]
    public void AgregarUnaTareaAgregarCorrectamenteEnDb()
    {
        var proyecto = new Proyecto
        {
            Nombre = "Nombre_1",
            Administrador = new Usuario()
        };
        
        _repositorio.Insertar(proyecto);

        const string tituloTarea = "Título_1";

        var tarea = new Tarea
        {
            Titulo = tituloTarea
        };

        var admin = new Usuario { EsAdminSistema = true };
        
        proyecto.AgregarTarea(tarea, admin);

        _repositorio.Actualizar(proyecto);

        var proyectoObtenido = _repositorio.ObtenerPorId(proyecto.Id);
        
        Assert.IsTrue(proyectoObtenido.Tareas.Any(t => t.Titulo == tituloTarea));
    }

    [TestMethod]
    public void ObtenerProyectoObtieneSucesoresYDependenciasDeTarea()
    {
        var proyecto = new Proyecto { Administrador = new Usuario() };
        _repositorio.Insertar(proyecto);
        var t1 = new Tarea
        {
            Titulo = "A"
        };
        var t2 = new Tarea
        {
            Titulo = "B"
        };
        var admin = new Usuario { EsAdminSistema = true };
        proyecto.AgregarTarea(t1, admin);
        proyecto.AgregarTarea(t2, admin);

        var a_b = new Dependencia
        {
            Tarea = t1,
        };
        t2.AgregarDependencia(a_b);
        
        _repositorio.Actualizar(proyecto);

        var proyectoObtenido = _repositorio.ObtenerPorId(proyecto.Id);
        
        Assert.IsTrue(proyectoObtenido.Tareas.Any(t => t.Dependencias.Any(d => d.Tarea.Titulo == t1.Titulo)));
    }

    [TestMethod]
    public void ObtenerProyectoObtieneRecursosDeTarea()
    {
        var proyecto = new Proyecto { Administrador = new Usuario() };
        _repositorio.Insertar(proyecto);
        var t = new Tarea();
        var admin = new Usuario { EsAdminSistema = true };
        proyecto.AgregarTarea(t, admin);

        var nombreRecurso =  Guid.NewGuid().ToString("N");
        var recurso = new Recurso
        {
            Nombre = nombreRecurso
        };
        proyecto.AsignarRecursoATarea(admin, t, recurso, 5);
        
        _repositorio.Actualizar(proyecto);
        var proyectoObtenido = _repositorio.ObtenerPorId(proyecto.Id);
        var recursosUsados = proyectoObtenido.RecursosUsadosPorProyecto();
        Assert.IsTrue(recursosUsados.Any(r => r.Nombre == nombreRecurso));
    }
    
}
