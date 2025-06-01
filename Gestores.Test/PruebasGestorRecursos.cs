using System.Reflection;
using DataAccess.Repositorios;
using Dominio;
using Dominio.Excepciones;

namespace Gestores.Test;

[TestClass]
public class PruebasGestorRecursos
{
    private GestorRecursos _gr;
    
    [TestInitialize]
    public void Setup()
    {
        _gr = new GestorRecursos();
    }
    
    [TestMethod]
    public void CrearGestorRecursos()
    {
        Assert.IsInstanceOfType<GestorRecursos>(_gr);
    }

    [TestMethod]
    public void ObtenerListaRecursos()
    {
        CollectionAssert.AreEqual(new List<Recurso>(), _gr.Recursos);
    }

    [TestMethod]
    public void AgregarRecursoComoObjeto()
    {
        var usuario = new Usuario();
        usuario.EsAdminSistema = true;
        var recurso = new Recurso();
        _gr.AgregarRecurso(usuario, recurso);
        CollectionAssert.Contains(_gr.Recursos, recurso);
    }

    [TestMethod]
    [ExpectedException(typeof(RecursoYaExisteException))]
    public void AgregarRecursoYaExistenteComoObjeto()
    {
        var usuario = new Usuario();
        usuario.EsAdminSistema = true;
        var recurso = new Recurso();
        recurso.Nombre = "Nombre";
        _gr.AgregarRecurso(usuario, recurso);
        _gr.AgregarRecurso(usuario, recurso);
    }

    [TestMethod]
    public void AgregarRecursoPorAtributos()
    {
        var usuario = new Usuario();
        usuario.EsAdminSistema = true;
        _gr.AgregarRecurso(usuario, "Nombre", "Tipo");
        Assert.IsTrue(_gr.Recursos.Any(r => r.Nombre == "Nombre" && r.Tipo == "Tipo"));
    }

    [TestMethod]
    public void AgregarRecursoPorAtributosSinDescripcion()
    {
        var usuario = new Usuario();
        usuario.EsAdminSistema = true;
        _gr.AgregarRecurso(usuario, "Nombre", "Tipo");
        Assert.AreEqual("", _gr.Recursos.First().Descripcion);
    }

    [TestMethod]
    [ExpectedException(typeof(RecursoYaExisteException))]
    public void AgregarRecursoPorAtributosQueYaExiste()
    {
        var usuario = new Usuario();
        usuario.EsAdminSistema = true;
        _gr.AgregarRecurso(usuario, "Nombre", "Tipo");
        _gr.AgregarRecurso(usuario, "Nombre", "Tipo");
    }
    
    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuariosNormalesNoPuedenAgregarRecursos()
    {
        var usuario = new Usuario();
        _gr.AgregarRecurso(usuario, "Nombre", "Tipo");
    }
    
    [TestMethod]
    public void UsuarioAdminDeProyectoPuedeAgregarRecurso()
    {
        var usuario = new Usuario();
        var proyecto = new Proyecto();
        proyecto.Administrador = usuario;
    
        _gr.AgregarRecurso(usuario, "Nombre", "Tipo", proyecto: proyecto);
    
        Assert.IsTrue(_gr.Recursos.Any(r => r.Nombre == "Nombre"));
    }

    [TestMethod]
    public void EliminarRecurso()
    {
        var usuario = new Usuario()
        {
            EsAdminSistema = true,
        };

        var r = new Recurso()
        {
            Nombre = "Nombre",
            Tipo = "Tipo"
        };
        _gr.AgregarRecurso(usuario, r);
        _gr.EliminarRecurso(usuario, "Nombre");
        CollectionAssert.DoesNotContain(_gr.Recursos, r);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuariosNormalesNoPuedenEliminarRecursos()
    {
        var admin = new Usuario() { EsAdminSistema = true };
        var usuario = new Usuario();
        
        var r = new Recurso() { Nombre = "Nombre", Tipo = "Tipo" };
        _gr.AgregarRecurso(admin, r);
        _gr.EliminarRecurso(usuario, "Nombre");
    }

    [TestMethod]
    [ExpectedException(typeof(RecursoEnUsoException))]
    public void NoSePuedeEliminarUnRecursoEnUso()
    {
        var admin = new Usuario() { EsAdminSistema = true };
        var r = new Recurso() { Nombre = "Nombre", Tipo = "Tipo" };
        
        _gr.AgregarRecurso(admin, r);
        var p = new Proyecto("Nombre", "Tipo", DateTime.Now);
        var t = new Tarea();
        p.Tareas.Add(t);
        p.AsignarRecursoATarea(admin, t, r, 1);
        
        _gr.EliminarRecurso(admin, "Nombre");
    }

    [TestMethod]
    public void MarcarTareasCompletadasLiberaRecursoYPermiteEliminar()
    {
        var admin = new Usuario() { EsAdminSistema = true };
        var r = new Recurso() { Nombre = "Nombre", Tipo = "Tipo" };
        
        _gr.AgregarRecurso(admin, r);
        var p = new Proyecto("Nombre", "Tipo", DateTime.Now);
        var t = new Tarea();
        p.Tareas.Add(t);
        p.AsignarRecursoATarea(admin, t, r, 1);
        
        t.CompletarTarea();
        
        _gr.EliminarRecurso(admin, "Nombre");
    }

    [TestMethod]
    public void AdminDeProyectoPuedeEliminarRecursosExclusivos()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        var r = new Recurso() { Nombre = "NombreRecurso", Tipo = "Tipo" };
        _gr.AgregarRecurso(adminSistema, r);
        
        var p = new Proyecto("Nombre", "Tipo", DateTime.Now);
        var adminProy = new Usuario();
        p.Administrador = adminProy;
        var t = new Tarea();
        p.Tareas.Add(t);
        p.AsignarRecursoATarea(adminSistema, t, r, 1);
        
        t.CompletarTarea();
        
        _gr.EliminarRecurso(adminProy, "NombreRecurso");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void EliminarRecursoNoExistenteTiraExcepcion()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        _gr.EliminarRecurso(adminSistema, "Nombre");
    }

    [TestMethod]
    public void ModificarNombreRecurso()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        var rec = new Recurso() { Nombre = "Nombre", Tipo = "Tipo" };
        _gr.AgregarRecurso(adminSistema, rec);
        _gr.ModificarNombre(adminSistema, "Nombre", "NuevoNombre");
        
        Assert.IsTrue(_gr.Recursos.Any(r => r.Nombre == "NuevoNombre"));
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuariosNormalesNoPuedeModificarNombreRecursos()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        var usuario = new Usuario();
        var rec = new Recurso() { Nombre = "Nombre", Tipo = "Tipo" };
        _gr.AgregarRecurso(adminSistema, rec);
        _gr.ModificarNombre(usuario, "Nombre", "NuevoNombre");
        
        Assert.IsTrue(_gr.Recursos.Any(r => r.Nombre == "NuevoNombre"));
    }

    [TestMethod]
    public void AdminsProyectoPuedenModificarNombreRecursosExclusivos()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        var rec = new Recurso() { Nombre = "NombreRecurso", Tipo = "Tipo" };
        _gr.AgregarRecurso(adminSistema, rec);
        var adminProy = new Usuario();
        var p = new Proyecto("Nombre", "Tipo", DateTime.Now)
        {
            Administrador = adminProy,
        };
        var t = new Tarea();
        p.Tareas.Add(t);
        p.AsignarRecursoATarea(adminSistema, t, rec, 1);
        _gr.ModificarNombre(adminProy, "NombreRecurso", "NuevoNombre");
        Assert.IsTrue(_gr.Recursos.Any(r => r.Nombre == "NuevoNombre"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarNombreDeRecursoNoExistenteTiraExcepcion()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        _gr.ModificarNombre(adminSistema, "Nombre", "NuevoNombre");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarNombreDeRecursoANombreYaUsadoTiraExcepcion()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        var rec1 = new Recurso() { Nombre = "NombreRecurso1", Tipo = "Tipo" };
        var rec2 = new Recurso() { Nombre = "NombreRecurso2", Tipo = "Tipo" };
        
        _gr.AgregarRecurso(adminSistema, rec1);
        _gr.AgregarRecurso(adminSistema, rec2);
        
        _gr.ModificarNombre(adminSistema, "NombreRecurso1", "NombreRecurso2");
    }
    
    [TestMethod]
    public void ModificarTipoRecurso()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        var rec = new Recurso() { Nombre = "Nombre", Tipo = "Tipo" };
        _gr.AgregarRecurso(adminSistema, rec);
        _gr.ModificarTipo(adminSistema, "Nombre", "NuevoTipo");
        
        Assert.IsTrue(_gr.Recursos.Any(r => r.Tipo == "NuevoTipo"));
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuariosNormalesNoPuedeModificarTipoRecursos()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        var usuario = new Usuario();
        var rec = new Recurso() { Nombre = "Nombre", Tipo = "Tipo" };
        _gr.AgregarRecurso(adminSistema, rec);
        _gr.ModificarTipo(usuario, "Nombre", "NuevoTipo");
    }
    
    [TestMethod]
    public void AdminsProyectoPuedenModificarTipoRecursosExclusivos()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        var rec = new Recurso() { Nombre = "NombreRecurso", Tipo = "Tipo" };
        _gr.AgregarRecurso(adminSistema, rec);
        var adminProy = new Usuario();
        var p = new Proyecto("Nombre", "Tipo", DateTime.Now)
        {
            Administrador = adminProy,
        };
        var t = new Tarea();
        p.Tareas.Add(t);
        p.AsignarRecursoATarea(adminSistema, t, rec, 1);
        _gr.ModificarTipo(adminProy, "NombreRecurso", "NuevoTipo");
        Assert.IsTrue(_gr.Recursos.Any(r => r.Tipo == "NuevoTipo"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarTipoRecursoNoExistenteTiraExcepcion()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        _gr.ModificarTipo(adminSistema, "Nombre", "NuevoTipo");
    }

    [TestMethod]
    public void ModificarDescripcionRecurso()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        var rec = new Recurso() { Nombre = "Nombre", Tipo = "Tipo" };
        _gr.AgregarRecurso(adminSistema, rec);
        _gr.ModificarDescripcion(adminSistema, "Nombre", "NuevaDescripcion");
        Assert.IsTrue(_gr.Recursos.Any(r => r.Descripcion == "NuevaDescripcion"));
    }
    
    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuariosNormalesNoPuedeModificarDescripcionRecursos()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        var usuario = new Usuario();
        var rec = new Recurso() { Nombre = "Nombre", Tipo = "Tipo" };
        _gr.AgregarRecurso(adminSistema, rec);
        _gr.ModificarDescripcion(usuario, "Nombre", "NuevaDescripcion");
    }
    
    [TestMethod]
    public void AdminsProyectoPuedenModificarDescripcionRecursosExclusivos()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        var rec = new Recurso() { Nombre = "NombreRecurso", Tipo = "Tipo" };
        _gr.AgregarRecurso(adminSistema, rec);
        var adminProy = new Usuario();
        var p = new Proyecto("Nombre", "Tipo", DateTime.Now)
        {
            Administrador = adminProy,
        };
        var t = new Tarea();
        p.Tareas.Add(t);
        p.AsignarRecursoATarea(adminSistema, t, rec, 1);
        _gr.ModificarDescripcion(adminProy, "NombreRecurso", "NuevaDescripcion");
        Assert.IsTrue(_gr.Recursos.Any(r => r.Descripcion == "NuevaDescripcion"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ModificarDescripcionRecursoNoExistenteTiraExcepcion()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        _gr.ModificarDescripcion(adminSistema, "nombre", "NuevaDescripcion");
    }
    
    [TestMethod]
    public void ObtenerRecursoPorId()
    {
        typeof(Recurso).GetField("_contadorIds", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, 1);
        
        _gr.AgregarRecurso(new Usuario() { EsAdminSistema = true }, new Recurso() { Nombre = "NombreRecurso", Tipo = "Tipo" });

        var recurso = _gr.ObtenerRecursoPorId(1);
        Assert.AreEqual(1, recurso.Id);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ObtenerRecursoPorIdNoExistenteTiraExcepcion()
    {
        var recurso = _gr.ObtenerRecursoPorId(0);
    }
    
    [TestMethod]
    public void RecursosNoAsignadosATarea()
    {
        var adminSistema = new Usuario() { EsAdminSistema = true };
        var recurso1 = new Recurso() { Nombre = "NombreRecurso1", Tipo = "Tipo" };
        var recurso2 = new Recurso() { Nombre = "NombreRecurso2", Tipo = "Tipo" };
        var recurso3 = new Recurso() { Nombre = "NombreRecurso3", Tipo = "Tipo" };
        var recurso4 = new Recurso() { Nombre = "NombreRecurso4", Tipo = "Tipo" };
        _gr.AgregarRecurso(adminSistema, recurso1);
        _gr.AgregarRecurso(adminSistema, recurso2);
        _gr.AgregarRecurso(adminSistema, recurso3);
        _gr.AgregarRecurso(adminSistema, recurso4);
        var tarea = new Tarea();
        tarea.AgregarRecurso(recurso1, 1);
        tarea.AgregarRecurso(recurso3, 1);

        List<Recurso> listaEsperada = new List<Recurso>();
        listaEsperada.Add(recurso2);
        listaEsperada.Add(recurso4);

        List<Recurso> listaObtenida = _gr.RecursosNoAsignadosATarea(tarea);
        
        CollectionAssert.AreEquivalent(listaEsperada, listaObtenida);
    }
    
    [TestMethod]
    public void GestoresConMismoRepositorioCompartenLista()
    {
        var repo = new RepositorioEnMemoria<Recurso>();
        var gestor1 =  new GestorRecursos(repo);
        var gestor2 =  new GestorRecursos(repo);

        var admin = new Usuario { EsAdminSistema = true };
        var r = new Recurso();
        gestor1.AgregarRecurso(admin, r);
        
        CollectionAssert.Contains(gestor2.Recursos, r);
    }

    [TestMethod]
    public void AdminsSistemaPuedenModificarCantidad()
    {
        var gr = new GestorRecursos();
        var admin = new Usuario { EsAdminSistema = true };
        var r = new Recurso();
        gr.AgregarRecurso(admin, r);
        gr.ModificarCantidad(admin, r.Nombre, 10);
        
        Assert.AreEqual(10, r.CantidadDisponible);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NoSePuedeModificarCantidadDeRecursoConNombreInexistente()
    {
        var gr = new GestorRecursos();
        var admin = new Usuario { EsAdminSistema = true };
        var r = new Recurso();
        gr.AgregarRecurso(admin, r);
        gr.ModificarCantidad(admin, "Nombre inválido", 10);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuarioNormalNoPuedeModificarCantidadDeRecurso()
    {
        var gr = new GestorRecursos();
        var usuario = new Usuario();
        var admin = new Usuario { EsAdminSistema = true };
        var r = new Recurso();
        gr.AgregarRecurso(admin, r);
        gr.ModificarCantidad(usuario, r.Nombre, 10);
    }

    [TestMethod]
    public void AdminProyectoPuedeModificarCantidadRecursoExclusivoDeProyecto()
    {
        var admin = new Usuario { EsAdminSistema = true };
        var adminProy = new Usuario();
        var r = new Recurso();
        _gr.AgregarRecurso(admin, r);
        var p = new Proyecto { Administrador = adminProy };
        var t = new Tarea();
        p.AgregarTarea(t, admin);
        p.AsignarRecursoATarea(admin, t, r, 3);
        _gr.ModificarCantidad(adminProy, r.Nombre, 10);
        Assert.AreEqual(10, r.CantidadDisponible);
    }
}