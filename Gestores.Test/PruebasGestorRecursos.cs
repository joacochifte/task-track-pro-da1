using System.Reflection;
using AutoMapper;
using DataAccess;
using DataAccess.Repositorios;
using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Dominio;
using Dominio.Excepciones;
using DTO;

namespace Gestores.Test;

[TestClass]
public class PruebasGestorRecursos
{
    private readonly DateTime _fechaEjemplo = new DateTime(2000, 1, 1);
    private GestorProyectos _gp;
    private GestorTareas _gt;
    private GestorUsuarios _gu;
    private GestorRecursos _gr;

    [TestInitialize]
    public void Setup()
    {
        var nombreBd = Guid.NewGuid().ToString("N");
        var context = HelperBdEnMemoria.ObtenerContexto(nombreBd);
        var repositorioProyecto = new RepositorioProyectoDb(context);
        var repositorioTarea = new RepositorioTareaDb(context);
        var repositorioRecurso = new RepositorioRecursoDb(context);
        var repositorioUsuario = new RepositorioUsuarioDb(context);
        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<Mapper>();
        });
        var mapperSinRepos = mapperConfig.CreateMapper();
        var mapper = new Mapper(repositorioProyecto, repositorioUsuario, repositorioRecurso, repositorioTarea, mapperSinRepos);
        _gp = new GestorProyectos(repositorioProyecto, mapper);
        _gt = new GestorTareas(repositorioTarea, mapper);
        _gu = new GestorUsuarios(repositorioUsuario, mapper);
        _gr = new GestorRecursos(repositorioRecurso, mapper);
    }
    
    [TestMethod]
    public void CrearGestorRecursos()
    {
        GestorRecursos gestorRecursos = new GestorRecursos();
        Assert.IsInstanceOfType<GestorRecursos>(gestorRecursos);
    }

    [TestMethod]
    public void ObtenerListaRecursos()
    {
        CollectionAssert.AreEqual(new List<Recurso>(), _gr.Recursos);
    }
    
    [TestMethod]
    public void ObtenerListaRecursosDTO()
    {
        CollectionAssert.AreEqual(new List<RecursoDTO>(), _gr.ObtenerRecursos());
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
    public void AgregarRecursoDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("1", "desc", DateTime.Today, admin);
        _gp.AgregarProyecto(proyecto, admin);
        var recurso = new Recurso {Nombre = "nombre", Tipo = "tipo", Descripcion = "descripcion"};

        var adminDTO = new UsuarioVerificarPermisosDTO { Id = admin.Id };
        var recursoDTO = new RecursoDTO { Id = recurso.Id, Nombre = recurso.Nombre, Tipo = recurso.Tipo, Descripcion = recurso.Descripcion};
        
        _gr.AgregarRecurso(adminDTO, recursoDTO);
    
        Assert.IsTrue(_gr.Recursos.Any(r => r.Nombre == "nombre"));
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
    public void AgregarRecursoConParamDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("1", "desc", DateTime.Today, admin);
        _gp.AgregarProyecto(proyecto, admin);

        var adminDTO = new UsuarioVerificarPermisosDTO { Id = admin.Id };
        var proyectoDTO = new ProyectoParticipantesDTO { Id = proyecto.Id };
        
        _gr.AgregarRecurso(adminDTO, "Nombre", "Tipo", 1, "desc", proyectoDTO);
    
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
    public void EliminarRecursoDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("1", "desc", DateTime.Today, admin);
        _gp.AgregarProyecto(proyecto, admin);
        var recurso = new Recurso {Nombre = "nombre", Tipo = "tipo", Descripcion = "descripcion"};
        _gr.AgregarRecurso(admin, recurso);
        
        var adminDTO = new UsuarioVerificarPermisosDTO { Id = admin.Id };
        var recursoDTO = new RecursoDTO { Id = recurso.Id, Nombre = recurso.Nombre, Tipo = recurso.Tipo, Descripcion = recurso.Descripcion};
        
        _gr.EliminarRecurso(adminDTO, "nombre");
    
        CollectionAssert.DoesNotContain(_gr.Recursos, recursoDTO);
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
    public void ModificarNombreDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("1", "desc", DateTime.Today, admin);
        _gp.AgregarProyecto(proyecto, admin);
        var recurso = new Recurso {Nombre = "nombre", Tipo = "tipo", Descripcion = "descripcion"};
        _gr.AgregarRecurso(admin, recurso);
        
        var adminDTO = new UsuarioVerificarPermisosDTO { Id = admin.Id };
    
        _gr.ModificarNombre(adminDTO, "nombre", "NuevoNombre");
        Assert.IsTrue(_gr.Recursos.Any(r => r.Nombre == "NuevoNombre"));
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
    public void ModificarTipoDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("1", "desc", DateTime.Today, admin);
        _gp.AgregarProyecto(proyecto, admin);
        var recurso = new Recurso {Nombre = "nombre", Tipo = "tipo", Descripcion = "descripcion"};
        _gr.AgregarRecurso(admin, recurso);
        
        var adminDTO = new UsuarioVerificarPermisosDTO { Id = admin.Id };
    
        _gr.ModificarTipo(adminDTO, "nombre", "NuevoTipo");
        Assert.IsTrue(_gr.Recursos.Any(r => r.Tipo == "NuevoTipo"));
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
    public void ObtenerRecursoDTOPorIdDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var recurso = new Recurso {Nombre = "nombre", Tipo = "tipo", Descripcion = "descripcion"};
        _gr.AgregarRecurso(admin, recurso);

        var recursoDTO = _gr.ObtenerRecursoDTOPorId(recurso.Id);
        Assert.IsTrue(recursoDTO.Nombre == recurso.Nombre);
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
    public void RecursosNoAsignadosATareaDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("1", "desc", DateTime.Today, admin);
        _gp.AgregarProyecto(proyecto, admin);
        var tarea = new Tarea("titulo", "desc", DateTime.Today, 3);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        
        var recurso1 = new Recurso {Nombre = "nombre", Tipo = "tipo", Descripcion = "descripcion"};
        _gr.AgregarRecurso(admin, recurso1);
        var recurso2 = new Recurso {Nombre = "nombre2", Tipo = "tipo2", Descripcion = "descripcion2"};
        _gr.AgregarRecurso(admin, recurso2);
        _gp.AsignarRecursoATarea(admin, tarea, recurso1, 3, proyecto);

        var tareaDTO = new TareaAsignadosDTO { Id = tarea.Id };
    
        var res = _gr.RecursosNoAsignadosATarea(tareaDTO);
        Assert.IsTrue(res.Count() == 1);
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
    
    [TestMethod]
    public void ModificarCantidadDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("1", "desc", DateTime.Today, admin);
        _gp.AgregarProyecto(proyecto, admin);
        var recurso = new Recurso {Nombre = "nombre", Tipo = "tipo", Descripcion = "descripcion"};
        _gr.AgregarRecurso(admin, recurso);
        var tarea = new Tarea("titulo", "desc", DateTime.Today, 3);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        _gp.AsignarRecursoATarea(admin, tarea, recurso, 3, proyecto);
        
        var adminDTO = new UsuarioVerificarPermisosDTO { Id = admin.Id };
    
        _gr.ModificarCantidad(adminDTO, "nombre", 10);
        Assert.AreEqual(10, recurso.CantidadDisponible);
    }
}