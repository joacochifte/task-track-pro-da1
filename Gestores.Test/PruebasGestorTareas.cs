using AutoMapper;
using DataAccess;
using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Dominio;
using Dominio.Enums;
using DTO;

namespace Gestores.Test;

[TestClass]
public class PruebasGestorTareas
{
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
    public void CrearGestorTareas()
    {
        GestorTareas gestorTareas = new GestorTareas();
        Assert.IsInstanceOfType<GestorTareas>(gestorTareas);
    }
    
    [TestMethod]
    public void RecursosSinCantidadesDelegaEnLaTareaCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        
        var recurso1 = new Recurso {Nombre = "nombre", Tipo = "tipo", Descripcion = "descripcion"};
        _gr.AgregarRecurso(admin, recurso1);
        var recurso2 = new Recurso {Nombre = "nombre2", Tipo = "tipo2", Descripcion = "descripcion2"};
        _gr.AgregarRecurso(admin, recurso2);
        
        _gp.AsignarRecursoATarea(admin, tarea, recurso1, 3, proyecto);
        _gp.AsignarRecursoATarea(admin, tarea, recurso2, 3, proyecto);

        var tareaDTO = new TareaAsignadosDTO { Id = tarea.Id };
        
        var res = _gt.RecursosSinCantidades(tareaDTO);
        
        Assert.IsTrue(res.Count() == 2);
    }
    
    [TestMethod]
    public void BloquearTareaDelegaEnLaTareaCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);

        var tareaDTO = new TareaDTO { Id = tarea.Id };
        
        _gt.BloquearTarea(tareaDTO);
        
        Assert.IsTrue(tarea.Estado == EstadoTarea.Bloqueado);
    }
    
    [TestMethod]
    public void EstablecerTareaPendienteDelegaEnLaTareaCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);

        var tareaDTO = new TareaDTO { Id = tarea.Id };
        
        _gt.EstablecerTareaPendiente(tareaDTO);
        
        Assert.IsTrue(tarea.Estado == EstadoTarea.Pendiente);
    }
    
    [TestMethod]
    public void CompletarTareaDelegaEnLaTareaCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);

        var tareaDTO = new TareaDTO { Id = tarea.Id };
        
        _gt.CompletarTarea(tareaDTO);
        
        Assert.IsTrue(tarea.Estado == EstadoTarea.Completado);
    }
    
    [TestMethod]
    public void AgregarDependenciaDelegaEnLaTareaCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        
        var tareaDependencia = new Tarea("Limpiar2", "Cocina", DateTime.Today, 2);
        _gp.AgregarTareaAProyecto(proyecto, tareaDependencia, admin);
        var dependencia = new Dependencia() {Tarea = tareaDependencia};

        var tareaDTO = new TareaDTO { Id = tarea.Id };
        var tareaDependenciaDTO = new TareaDTO { Id = tareaDependencia.Id };
        var dependenciaDTO = new DependenciaDTO { Tarea = tareaDependenciaDTO, Tipo = dependencia.Tipo };

        _gt.AgregarDependencia(tareaDTO, dependenciaDTO);
        
        Assert.IsTrue(tarea.Dependencias.First().Tipo == dependencia.Tipo && tarea.Dependencias.First().Tarea.Equals(dependencia.Tarea));
    }
    
    [TestMethod]
    public void EliminarDependencia()
    {
        var admin = new Usuario { EsAdminSistema = true };
        var proyecto = new Proyecto { Administrador = admin };
        _gp.AgregarProyecto(proyecto, admin);
        
        var t1 = new Tarea() { Titulo = "T1" };
        var t2 = new Tarea() { Titulo = "T2" };
        _gp.AgregarTareaAProyecto(proyecto, t1, admin);
        _gp.AgregarTareaAProyecto(proyecto, t2, admin);
        var dep = new Dependencia()
        {
            Tarea = t1
        }; 
        _gt.AgregarDependencia(t2, dep);

        var t2Dto = new TareaDTO { Id = t2.Id };
        _gt.EliminarDependencia(t2Dto, t1.Id);
        
        CollectionAssert.DoesNotContain(t2.Dependencias, dep);
    }

    [TestMethod]
    public void EliminarDependenciaTambienEliminaSucesorDeLaOtraTarea()
    {
        var admin = new Usuario { EsAdminSistema = true };
        var proyecto = new Proyecto { Administrador = admin };
        _gp.AgregarProyecto(proyecto, admin);
        
        var t1 = new Tarea() { Titulo = "T1" };
        var t2 = new Tarea() { Titulo = "T2" };
        var dep = new Dependencia
        {
            Tarea = t1
        };
        
        _gp.AgregarTareaAProyecto(proyecto, t1, admin);
        _gp.AgregarTareaAProyecto(proyecto, t2, admin);
        
        _gt.AgregarDependencia(t2, dep);
        
        var t2Dto = new TareaDTO { Id = t2.Id };
        _gt.EliminarDependencia(t2Dto, t1.Id);
        
        Assert.IsFalse(t1.Sucesores.Any(s => s.Tarea.Equals(t2)));
    }
    
    [TestMethod]
    public void EliminarDependenciaEjecutaCaminoCritico()
    {
        var administrador = new Usuario() { EsAdminSistema = true };
        var proyecto = new Proyecto { Administrador = administrador };
        _gp.AgregarProyecto(proyecto, administrador);
        var tarea1 = new Tarea("Tarea 1", "desc", 2) { Proyecto = proyecto, ComienzoMasTemprano = 1};
        var tarea2 = new Tarea("Tarea 2", "desc", 7) { Proyecto = proyecto, ComienzoMasTemprano = 9};
        _gp.AgregarTareaAProyecto(proyecto, tarea1, administrador);
        _gp.AgregarTareaAProyecto(proyecto, tarea2, administrador);
        
        var dependencia = new Dependencia { Tarea = tarea2 };
        _gt.AgregarDependencia(tarea1, dependencia);

        var comienzoMasTempranoAntes = tarea1.ComienzoMasTemprano;
        
        var tarea1Dto = new TareaDTO { Id = tarea1.Id };
        _gt.EliminarDependencia(tarea1Dto, tarea2.Id);
        
        Assert.AreNotEqual(comienzoMasTempranoAntes, tarea1.ComienzoMasTemprano);
    }
    
    [TestMethod]
    public void EliminarTareaEliminaCorrectamente()
    {
        var tarea = new Tarea();
        
        _gu.AgregarAdministrador("Admin", "Admin", "admin@mail.com", DateTime.Today.AddYears(-20), "Pass_Admin1", (Usuario?) null);
        var admin = _gu.Usuarios.Single(u => u.Email == "admin@mail.com");

        var proyecto = new Proyecto { Administrador = admin };
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);

        var proyectoDto = new ProyectoDTO { Id = proyecto.Id };
        var adminDto = new UsuarioVerificarPermisosDTO { Id = admin.Id };
        
        _gt.EliminarTarea(tarea.Id, proyectoDto, adminDto);

        var proyectoObtenido = _gp.ObtenerProyectoPorId(proyecto.Id);
        
        Assert.IsFalse(proyectoObtenido.Tareas.Contains(tarea));
    }
    
    [TestMethod]
    public void EliminarTareaEliminaAsignacionesMiembrosATarea()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);

        var administrador = _gu.Usuarios.First();
        _gu.AgregarUsuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", administrador);
        var usuarioAsignado1 = _gu.Usuarios.First(u => u.Email == "marcos@mail.com");
        _gu.AgregarUsuario("Felipe", "Rodríguez", "felipe@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", administrador);
        var usuarioAsignado2 = _gu.Usuarios.First(u => u.Email == "felipe@mail.com");
        _gu.AgregarUsuario("Germán", "López", "german@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", administrador);
        var usuarioAsignado3 = _gu.Usuarios.First(u => u.Email == "german@mail.com");
        
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administrador);
        _gp.AgregarProyecto(proyecto, administrador);
        
        var tarea = new Tarea();

        proyecto.AgregarMiembro(usuarioAsignado1);
        proyecto.AgregarMiembro(usuarioAsignado2);
        proyecto.AgregarMiembro(usuarioAsignado3);
        _gp.AgregarTareaAProyecto(proyecto, tarea, administrador);
        
        _gp.AsignarMiembroATarea(usuarioAsignado1, tarea, administrador, proyecto);
        _gp.AsignarMiembroATarea(usuarioAsignado2, tarea, administrador, proyecto);
        _gp.AsignarMiembroATarea(usuarioAsignado3, tarea, administrador, proyecto);
        
        var proyectoDto = new ProyectoDTO { Id = proyecto.Id };
        var adminDto = new UsuarioVerificarPermisosDTO { Id = administrador.Id };
        
        _gt.EliminarTarea(tarea.Id, proyectoDto, adminDto);

        var usuarioAsignado1Obtenido = _gu.ObtenerUsuarioPorId(usuarioAsignado1.Id);
        var usuarioAsignado2Obtenido = _gu.ObtenerUsuarioPorId(usuarioAsignado2.Id);
        var usuarioAsignado3Obtenido = _gu.ObtenerUsuarioPorId(usuarioAsignado3.Id);
        
        Assert.IsFalse(usuarioAsignado1Obtenido.TareasAsignadas.Contains(tarea) || usuarioAsignado2Obtenido.TareasAsignadas.Contains(tarea) || usuarioAsignado3Obtenido.TareasAsignadas.Contains(tarea));
    }
    
    [TestMethod]
    public void ModificarDuracion()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        
        var tareaDTO = new TareaDTO { Id = tarea.Id };
        
        _gt.ModificarDuracion(tareaDTO, 4);
        
        Assert.IsTrue(tarea.DuracionEnHoras == 4);
    }
    
    [TestMethod]
    public void MarcarTareaComoAtrasada()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        
        var tareaDTO = new TareaDTO { Id = tarea.Id };
        
        _gt.MarcarTareaComoAtrasada(tareaDTO);
        
        Assert.IsTrue(tarea.Atrasada);
    }
    
    [TestMethod]
    public void MarcarTareaComoNoAtrasada()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2) {Atrasada = true};
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        
        var tareaDTO = new TareaDTO { Id = tarea.Id };
        
        _gt.MarcarTareaComoNoAtrasada(tareaDTO);
        
        Assert.IsFalse(tarea.Atrasada);
    }
    
    [TestMethod]
    public void UsoTotalDeRecursoDelegaCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2) {Atrasada = true};
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        
        var recurso = new Recurso {Nombre = "nombre", Tipo = "tipo", Descripcion = "descripcion"};
        _gr.AgregarRecurso(admin, recurso);
        
        _gp.AsignarRecursoATarea(admin, tarea, recurso, 3, proyecto);
        
        var tareaDTO = new TareaDTO { Id = tarea.Id };
        var recursoDTO = new RecursoDTO { Id = recurso.Id };
        
        var usoTotal = _gt.UsoTotalDeRecurso(tareaDTO, recursoDTO);
        
        Assert.IsTrue(usoTotal == 3);
    }
    
    [TestMethod]
    public void RecursosUsadosPorTareaDelegaCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2) {Atrasada = true};
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        
        var recurso = new Recurso {Nombre = "nombre", Tipo = "tipo", Descripcion = "descripcion"};
        _gr.AgregarRecurso(admin, recurso);
        
        _gp.AsignarRecursoATarea(admin, tarea, recurso, 3, proyecto);
        
        var tareaDTO = new TareaDTO { Id = tarea.Id };
        
        var res = _gt.RecursosUsadosPorTarea(tareaDTO);
        
        Assert.IsTrue(res.Count == 1);
    }

    [TestMethod]
    public void ModificarFechaInicioDeTarea()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        
        var tareaDTO = new TareaDTO { Id = tarea.Id };
        DateTime fechaNueva = new DateTime(10 / 07 / 2026);
        _gt.ModificarFechaInicio(tareaDTO, fechaNueva);
        
        Assert.IsTrue(tarea.FechaInicio.Equals(fechaNueva));
    }
        
}