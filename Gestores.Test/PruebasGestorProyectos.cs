using DataAccess.Repositorios;
using AutoMapper;
using DataAccess;
using DataAccess.Repositorios.RepositoriosBaseDeDatos;
using Dominio;
using DTO;
using Dominio.Excepciones;
using Gestores.Exportadores;

namespace Gestores.Test;

[TestClass]
public class PruebasGestorProyectos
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
    public void CrearGestorProyectos()
    {
        GestorProyectos gestorProyecto = new GestorProyectos();
        Assert.IsInstanceOfType<GestorProyectos>(gestorProyecto);
    }

    [TestMethod]
    public void ObtenerListaProyectos()
    {
        GestorProyectos gestorProyecto = new GestorProyectos();
        CollectionAssert.AreEqual(new List<Proyecto>(), gestorProyecto.Proyectos);
    }

    [TestMethod]
    public void AgregarProyecto()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        var adminProyecto = new Usuario();
        var usuarioQueIntentaAgregar = new Usuario();
        usuarioQueIntentaAgregar.EsAdminSistema = true;
        GestorProyectos gestorProyecto = new GestorProyectos();
        gestorProyecto.AgregarProyecto(nombre, descripcion, fechaInicio, adminProyecto, usuarioQueIntentaAgregar);

        Assert.IsTrue(gestorProyecto.Proyectos.Any(proyecto =>
            proyecto.Nombre == nombre && proyecto.Descripcion == descripcion && proyecto.FechaInicio == fechaInicio));
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AgregarProyectoConMismoNombreTiraError()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        var adminProyecto = new Usuario();
        var usuarioQueIntentaAgregar = new Usuario();
        usuarioQueIntentaAgregar.EsAdminSistema = true;
        GestorProyectos gestorProyecto = new GestorProyectos();
        gestorProyecto.AgregarProyecto(nombre, descripcion, fechaInicio, adminProyecto, usuarioQueIntentaAgregar);
        gestorProyecto.AgregarProyecto(nombre, "descripcion2", fechaInicio, adminProyecto, usuarioQueIntentaAgregar);

        Assert.IsTrue(gestorProyecto.Proyectos.Any(proyecto =>
            proyecto.Nombre == nombre && proyecto.Descripcion == descripcion && proyecto.FechaInicio == fechaInicio));
    }
    
    [TestMethod]
    public void AgregarProyectoDelegaCorrectamente()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var adminSistemas = _gu.Usuarios.First();
        _gu.AgregarUsuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", adminSistemas);
        var adminProyecto = _gu.Usuarios.First(u => u.Email == "ana@mail.com");
        
        var adminSistemasDTO = new UsuarioVerificarPermisosDTO() {Id = adminSistemas.Id};
        var adminProyectoDTO = new UsuarioDTO {Id = adminProyecto.Id};
        
        _gp.AgregarProyecto(nombre, descripcion, fechaInicio, adminProyectoDTO, adminSistemasDTO);

        Assert.IsTrue(_gp.Proyectos.Any(proyecto =>
            proyecto.Nombre == nombre && proyecto.Descripcion == descripcion && proyecto.FechaInicio == fechaInicio));
    }

    [TestMethod]
    public void EliminarProyecto()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;
        Usuario admin = new Usuario { EsAdminSistema = true };

        GestorProyectos gestorProyecto = new GestorProyectos();
        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio, admin);
        gestorProyecto.AgregarProyecto(proyecto, admin);


        gestorProyecto.EliminarProyecto(proyecto, admin);

        CollectionAssert.DoesNotContain(gestorProyecto.Proyectos, proyecto);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void EliminarProyectoSinSerAdministrador()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;
        Usuario usuario = new Usuario { Email = "usuario@normal.com" };

        var adminSistema = new Usuario() { EsAdminSistema = true };
        GestorProyectos gestorProyecto = new GestorProyectos();
        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio, adminSistema);
        gestorProyecto.AgregarProyecto(proyecto, adminSistema);


        gestorProyecto.EliminarProyecto(proyecto, usuario);

        CollectionAssert.DoesNotContain(gestorProyecto.Proyectos, proyecto);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void EliminarProyectoQueNoEstaEnLista()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;
        var admin = new Usuario();

        GestorProyectos gestorProyecto = new GestorProyectos();
        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio, admin);

        gestorProyecto.EliminarProyecto(proyecto, admin);
    }
    
    [TestMethod]
    public void EliminarProyectoDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var adminSistemas = _gu.Usuarios.First();
        var proyecto = new Proyecto("P1", "desc", DateTime.Today, new Usuario());
        
        _gp.AgregarProyecto(proyecto, adminSistemas);
        
        var adminSistemasDTO = new UsuarioVerificarPermisosDTO() {Id = adminSistemas.Id};
        
        _gp.EliminarProyecto(proyecto.Id, adminSistemasDTO);
        
        Assert.IsTrue(_gp.Proyectos.Count == 0);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuarioNoAdministradorNoPuedeModificarFechaInicio()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var otroUsuario = new Usuario("Ana", "López", "ana@mail.com", _fechaEjemplo, "Abcd1234*");
        var fechaInicio = DateTime.Today;
        var fechaNueva = DateTime.Today.AddDays(1);
        var proyecto = new Proyecto("Nombre", "Descripción", fechaInicio, administrador);

        var gestor = new GestorProyectos();
        gestor.Proyectos.Add(proyecto);
        gestor.ModificarFechaInicio(proyecto, fechaNueva, otroUsuario);
    }

    [TestMethod]
    public void ModificarFechaInicio()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;
        var fechaMañana = DateTime.Today.AddDays(1);

        GestorProyectos gestorProyecto = new GestorProyectos();
        Usuario administrador = new Usuario { EsAdminSistema = true };
        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio, administrador);
        gestorProyecto.AgregarProyecto(proyecto, administrador);

        gestorProyecto.ModificarFechaInicio(proyecto, fechaMañana, administrador);

        Assert.AreEqual(fechaMañana, proyecto.FechaInicio);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ModificarFechaInicioDeProyectoNoEnLista()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;
        var fechaMañana = DateTime.Today.AddDays(1);

        GestorProyectos gestorProyecto = new GestorProyectos();
        Usuario administrador = new Usuario();
        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio, administrador);

        gestorProyecto.ModificarFechaInicio(proyecto, fechaMañana, administrador);
    }
    
    [TestMethod]
    public void ModificarFechaInicioDelegaCorrectamente()
    {
        var fechaInicio = DateTime.Today;
        var fechaMañana = DateTime.Today.AddDays(1);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("P1", "desc", fechaInicio, admin);
        
        _gp.AgregarProyecto(proyecto, admin);
        
        var adminSistemasDTO = new UsuarioVerificarPermisosDTO {Id = admin.Id};
        
        _gp.ModificarFechaInicio(proyecto.Id, fechaMañana, adminSistemasDTO);

        Assert.AreEqual(fechaMañana, proyecto.FechaInicio);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuarioNoAdministradorNoPuedeModificarDescripcion()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var otroUsuario = new Usuario("Ana", "López", "ana@mail.com", _fechaEjemplo, "Abcd1234*");
        var descripcion = "Descripción";
        var nuevaDescripcion = "Descripción 2";
        var proyecto = new Proyecto("Nombre", descripcion, DateTime.Today, administrador);

        var gestor = new GestorProyectos();
        gestor.Proyectos.Add(proyecto);
        gestor.ModificarDescripcion(proyecto, nuevaDescripcion, otroUsuario);
    }

    [TestMethod]
    public void ModificarDescripcion()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;
        var nuevaDescripcion = "Descripción 2";

        GestorProyectos gestorProyecto = new GestorProyectos();
        Usuario administrador = new Usuario { EsAdminSistema = true };
        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio, administrador);
        gestorProyecto.AgregarProyecto(proyecto, administrador);

        gestorProyecto.ModificarDescripcion(proyecto, nuevaDescripcion, administrador);

        Assert.AreEqual(nuevaDescripcion, proyecto.Descripcion);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ModificarDescripcionDeProyectoNoEnLista()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;
        var nuevaDescripcion = "Descripción 2";

        GestorProyectos gestorProyecto = new GestorProyectos();
        Usuario administrador = new Usuario();
        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio, administrador);

        gestorProyecto.ModificarDescripcion(proyecto, nuevaDescripcion, administrador);
    }
    
    [TestMethod]
    public void ModificarDescripcionDelegaCorrectamente()
    {
        var descripcion = "descripcion";
        var nuevaDescripcion = "nuevaDescripcion";
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("P1", descripcion, DateTime.Today, admin);
        
        _gp.AgregarProyecto(proyecto, admin);
        
        var adminSistemasDTO = new UsuarioVerificarPermisosDTO {Id = admin.Id};
        
        _gp.ModificarDescripcion(proyecto.Id, nuevaDescripcion, adminSistemasDTO);

        Assert.AreEqual(nuevaDescripcion, proyecto.Descripcion);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuarioNoAdministradorDeProyectoNoPuedeAsignarUsuarioAProyecto()
    {
        var gestorProyectos = new GestorProyectos();
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var falsoAdministrador = new Usuario("Ana", "López", "ana@mail.com", _fechaEjemplo, "Abcd1234*");
        var usuarioAAsignar = new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administrador);

        gestorProyectos.AsignarUsuarioAProyecto(usuarioAAsignar, proyecto, falsoAdministrador);
    }

    [TestMethod]
    public void AsignarUsuarioAProyecto()
    {
        var gestorProyectos = new GestorProyectos();
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var usuarioAAsignar = new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administrador);

        gestorProyectos.AsignarUsuarioAProyecto(usuarioAAsignar, proyecto, administrador);

        Assert.AreEqual(1, proyecto.MiembrosDelProyecto.Count);
    }

    [TestMethod]
    public void AdministradorDeSistemaPuedeAsignarUsuarioAProyecto()
    {
        var gestorProyectos = new GestorProyectos();
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        administrador.EsAdminSistema = true;
        var usuarioAAsignar = new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today);

        gestorProyectos.AsignarUsuarioAProyecto(usuarioAAsignar, proyecto, administrador);

        Assert.AreEqual(1, proyecto.MiembrosDelProyecto.Count);
    }

    [TestMethod]
    public void AsignarUsuarioAProyectoAgregaAsignacionEnUsuario()
    {
        var gestorProyectos = new GestorProyectos();
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var usuarioAAsignar = new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administrador);

        gestorProyectos.AsignarUsuarioAProyecto(usuarioAAsignar, proyecto, administrador);

        Assert.AreEqual(1, usuarioAAsignar.ProyectosEnLosQueEsMiembro.Count);
    }

    [TestMethod]
    public void AsignacionTieneDatosCorrectos()
    {
        var gestorProyectos = new GestorProyectos();
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var usuarioAAsignar = new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administrador);

        gestorProyectos.AsignarUsuarioAProyecto(usuarioAAsignar, proyecto, administrador);

        var asignacionDeUsuario = usuarioAAsignar.ProyectosEnLosQueEsMiembro.First();
        var asignacionDeProyecto = proyecto.MiembrosDelProyecto.First();
        Assert.IsTrue(asignacionDeUsuario == proyecto && asignacionDeProyecto == usuarioAAsignar);
    }
    
    [TestMethod]
    public void AsignarUsuarioAProyectoDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        _gu.AgregarUsuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var usuarioAAsignar = _gu.Usuarios.First(u => u.Email == "ana@mail.com");;
        var proyecto = new Proyecto("P1", "descripcion", DateTime.Today, admin);
        
        _gp.AgregarProyecto(proyecto, admin);
        
        var usuarioAAsignarDTO = new UsuarioDTO() {Id = usuarioAAsignar.Id};
        var adminDTO = new UsuarioVerificarPermisosDTO() {Id = admin.Id};
        
        _gp.AsignarUsuarioAProyecto(usuarioAAsignarDTO, proyecto.Id, adminDTO);
        
        Assert.AreEqual(1, proyecto.MiembrosDelProyecto.Count);
    }

    [TestMethod]
    public void EliminarAsignacionEliminaUsuarioDeMiembrosDelProyecto()
    {
        var gestorProyectos = new GestorProyectos();
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var usuarioAsignado = new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administrador);

        proyecto.MiembrosDelProyecto.Add(usuarioAsignado);
        usuarioAsignado.ProyectosEnLosQueEsMiembro.Add(proyecto);

        gestorProyectos.EliminarUsuarioDeProyecto(usuarioAsignado, proyecto, administrador);

        Assert.IsFalse(proyecto.MiembrosDelProyecto.Contains(usuarioAsignado));
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]

    public void EliminarAsignacionQueNoExisteDaError()
    {
        var gestorProyectos = new GestorProyectos();
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var usuarioAsignado = new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administrador);

        gestorProyectos.EliminarUsuarioDeProyecto(usuarioAsignado, proyecto, administrador);
    }

    [TestMethod]
    public void EliminarAsignacionEliminaProyectoDeProyectosEnLosQueEsMiembro()
    {
        var gestorProyectos = new GestorProyectos();
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var usuarioAsignado = new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administrador);

        proyecto.MiembrosDelProyecto.Add(usuarioAsignado);
        usuarioAsignado.ProyectosEnLosQueEsMiembro.Add(proyecto);

        gestorProyectos.EliminarUsuarioDeProyecto(usuarioAsignado, proyecto, administrador);

        Assert.IsFalse(usuarioAsignado.ProyectosEnLosQueEsMiembro.Contains(proyecto));
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void UsuarioNoAdministradorDeProyectoNoPuedeEliminarAUsuarioDeProyecto()
    {
        var gestorProyectos = new GestorProyectos();
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var falsoAdministrador = new Usuario("Ana", "López", "ana@mail.com", _fechaEjemplo, "Abcd1234*");
        var usuarioAsignado = new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administrador);

        proyecto.MiembrosDelProyecto.Add(usuarioAsignado);
        usuarioAsignado.ProyectosEnLosQueEsMiembro.Add(proyecto);

        gestorProyectos.EliminarUsuarioDeProyecto(usuarioAsignado, proyecto, falsoAdministrador);
    }

    [TestMethod]
    public void AdministradorDeSistemaPuedeEliminarAUsuarioDeProyecto()
    {
        var gestorProyectos = new GestorProyectos();
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        administrador.EsAdminSistema = true;
        var usuarioAsignado = new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today);

        proyecto.MiembrosDelProyecto.Add(usuarioAsignado);
        usuarioAsignado.ProyectosEnLosQueEsMiembro.Add(proyecto);

        gestorProyectos.EliminarUsuarioDeProyecto(usuarioAsignado, proyecto, administrador);
    }

    [TestMethod]
    public void EliminarMiembroDeProyectoEliminaAsignacionesDeTareas()
    {
        var gestorProyectos = new GestorProyectos();
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var usuarioAsignado = new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administrador);
        var tarea1 = new Tarea();
        var tarea2 = new Tarea();
        var tarea3 = new Tarea();

        proyecto.MiembrosDelProyecto.Add(usuarioAsignado);
        proyecto.Tareas.Add(tarea1);
        proyecto.Tareas.Add(tarea2);
        proyecto.Tareas.Add(tarea3);

        tarea1.UsuariosAsignados.Add(usuarioAsignado);
        usuarioAsignado.TareasAsignadas.Add(tarea1);
        tarea2.UsuariosAsignados.Add(usuarioAsignado);
        usuarioAsignado.TareasAsignadas.Add(tarea2);
        tarea3.UsuariosAsignados.Add(usuarioAsignado);
        usuarioAsignado.TareasAsignadas.Add(tarea3);

        gestorProyectos.EliminarUsuarioDeProyecto(usuarioAsignado, proyecto, administrador);

        Assert.IsFalse(tarea1.UsuariosAsignados.Contains(usuarioAsignado) &&
                       tarea2.UsuariosAsignados.Contains(usuarioAsignado) &&
                       tarea3.UsuariosAsignados.Contains(usuarioAsignado));
    }
    
    [TestMethod]
    public void EliminarUsuarioDeProyectoDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        _gu.AgregarUsuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var usuarioAAsignar = _gu.Usuarios.First(u => u.Email == "ana@mail.com");;
        var proyecto = new Proyecto("P1", "descripcion", DateTime.Today, admin);
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AsignarUsuarioAProyecto(usuarioAAsignar, proyecto, admin);
        
        var usuarioAAsignarDTO = new UsuarioDTO() {Id = usuarioAAsignar.Id};
        var adminDTO = new UsuarioVerificarPermisosDTO() {Id = admin.Id};
        
        _gp.EliminarUsuarioDeProyecto(usuarioAAsignarDTO, proyecto.Id, adminDTO);
        
        Assert.AreEqual(0, proyecto.MiembrosDelProyecto.Count);
    }

    [TestMethod]
    public void AdminDeSistemaPuedeCambiarAdministradorDeProyecto()
    {
        var gestorProyectos = new GestorProyectos();
        var administradorDeProyecto = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var nuevoAdministradorDeProyecto =
            new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var administradorDeSistema = new Usuario("Camila", "Rodríguez", "camila@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administradorDeProyecto);

        administradorDeSistema.EsAdminSistema = true;
        gestorProyectos.AgregarProyecto(proyecto, administradorDeSistema);
        gestorProyectos.ModificarAdministradorDeProyecto(proyecto, nuevoAdministradorDeProyecto,
            administradorDeSistema);

        Assert.AreEqual(nuevoAdministradorDeProyecto, proyecto.Administrador);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void NoAdminDeSistemaNoPuedeCambiarAdministradorDeProyecto()
    {
        var gestorProyectos = new GestorProyectos();
        var administradorDeProyecto = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var nuevoAdministradorDeProyecto =
            new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var administradorDeSistema = new Usuario("Camila", "Rodríguez", "camila@mail.com", _fechaEjemplo, "Abcd1234*")
            { EsAdminSistema = true };
        var falsoAdministradorDeSistema =
            new Usuario("Matias", "Rodríguez", "matias@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administradorDeProyecto);

        gestorProyectos.AgregarProyecto(proyecto, administradorDeSistema);
        gestorProyectos.ModificarAdministradorDeProyecto(proyecto, nuevoAdministradorDeProyecto,
            falsoAdministradorDeSistema);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AdminDeSistemaNoPuedeCambiarAdministradorDeProyectoDeProyectoNoEnLista()
    {
        var gestorProyectos = new GestorProyectos();
        var administradorDeProyecto = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var nuevoAdministradorDeProyecto =
            new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var administradorDeSistema = new Usuario("Camila", "Rodríguez", "camila@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administradorDeProyecto);

        administradorDeSistema.EsAdminSistema = true;
        gestorProyectos.ModificarAdministradorDeProyecto(proyecto, nuevoAdministradorDeProyecto,
            administradorDeSistema);
    }
    
    [TestMethod]
    public void ModificarAdministradorDeProyectoDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        _gu.AgregarUsuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var adminDeProyecto = _gu.Usuarios.First(u => u.Email == "ana@mail.com");;
        _gu.AgregarUsuario("Marcos", "López", "marcos@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var nuevoAdminDeProyecto = _gu.Usuarios.First(u => u.Email == "marcos@mail.com");;
        var proyecto = new Proyecto("P1", "descripcion", DateTime.Today, adminDeProyecto);
        
        _gp.AgregarProyecto(proyecto, admin);
        
        var nuevoAdminDeProyectoDTO = new UsuarioDTO() {Id = nuevoAdminDeProyecto.Id};
        var adminDTO = new UsuarioVerificarPermisosDTO() {Id = admin.Id};
        
        _gp.ModificarAdministradorDeProyecto(proyecto.Id, nuevoAdminDeProyectoDTO,
            adminDTO);

        Assert.AreEqual(nuevoAdminDeProyecto, proyecto.Administrador);
    }

    [TestMethod]
    public void UsuarioEsAdminDeAlgunProyecto()
    {
        var gestorProyectos = new GestorProyectos();
        var administradorDeProyecto = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administradorDeProyecto);

        var adminSistema = new Usuario { EsAdminSistema = true };
        gestorProyectos.AgregarProyecto(proyecto, adminSistema);

        Assert.IsTrue(gestorProyectos.EsAdminDeAlgunProyecto(administradorDeProyecto));
    }

    [TestMethod]
    public void UsuarioNoEsAdminDeNingunProyecto()
    {
        var gestorProyectos = new GestorProyectos();
        var administradorDeProyecto = new Usuario("Juan", "Pérez", "juan@mail.com", _fechaEjemplo, "Abcd1234*");
        var usuario = new Usuario("Marcos", "González", "marcos@mail.com", _fechaEjemplo, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administradorDeProyecto);

        gestorProyectos.Proyectos.Add(proyecto);

        Assert.IsFalse(gestorProyectos.EsAdminDeAlgunProyecto(usuario));
    }
    
    [TestMethod]
    public void EsAdminDeAlgunProyectoDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        _gu.AgregarUsuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var adminDeProyecto = _gu.Usuarios.First(u => u.Email == "ana@mail.com");;
        var proyecto = new Proyecto("P1", "descripcion", DateTime.Today, adminDeProyecto);
        
        _gp.AgregarProyecto(proyecto, admin);
        
        var adminDeProyectoDTO = new UsuarioVerificarPermisosDTO() {Id = adminDeProyecto.Id};

        Assert.IsTrue(_gp.EsAdminDeAlgunProyecto(adminDeProyectoDTO));
    }

    [TestMethod]
    public void DarProyectoConId()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        Usuario adminProyecto = new Usuario();
        Usuario usuarioAdmin = new Usuario();
        usuarioAdmin.EsAdminSistema = true;

        GestorProyectos gestorProyecto = new GestorProyectos();
        gestorProyecto.AgregarProyecto(nombre, descripcion, fechaInicio, adminProyecto, usuarioAdmin);

        var proyectoAgregado = gestorProyecto.Proyectos.First();
        int idProyectoAgregado = proyectoAgregado.Id;

        Assert.AreEqual(gestorProyecto.ObtenerProyectoPorId(idProyectoAgregado), proyectoAgregado);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void DarProyectoConIdNoEncontrado()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        Usuario adminProyecto = new Usuario();
        Usuario usuarioAdmin = new Usuario();
        usuarioAdmin.EsAdminSistema = true;

        GestorProyectos gestorProyecto = new GestorProyectos();
        gestorProyecto.AgregarProyecto(nombre, descripcion, fechaInicio, adminProyecto, usuarioAdmin);

        var proyectoAgregado = gestorProyecto.Proyectos.First();
        int idProyectoAgregado = proyectoAgregado.Id;

        Assert.AreEqual(gestorProyecto.ObtenerProyectoPorId(idProyectoAgregado + 1), proyectoAgregado);
    }
    
    [TestMethod]
    public void ObtenerProyectoDTOPorIdDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("P1", "descripcion", DateTime.Today, admin);
        
        _gp.AgregarProyecto(proyecto, admin);
        
        var proyectoDTO = new ProyectoDTO() {Id = proyecto.Id, Nombre = proyecto.Nombre};
        
        Assert.IsTrue(_gp.ObtenerProyectoDTOPorId(proyecto.Id).Nombre == proyectoDTO.Nombre);
    }

    [TestMethod]
    public void AgregarProyectoConAdmin()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        var administradorDeSistema = new Usuario();
        administradorDeSistema.EsAdminSistema = true;
        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio, administradorDeSistema);

        GestorProyectos gestorProyecto = new GestorProyectos();
        gestorProyecto.AgregarProyecto(proyecto, administradorDeSistema);

        Assert.IsTrue(gestorProyecto.Proyectos.Any(proyecto =>
            proyecto.Nombre == nombre && proyecto.Descripcion == descripcion && proyecto.FechaInicio == fechaInicio));
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void AgregarProyectoConUsuarioNoAdministrador()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        var usuario = new Usuario();

        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio, usuario);

        GestorProyectos gestorProyecto = new GestorProyectos();
        gestorProyecto.AgregarProyecto(proyecto, usuario);
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AgregarProyectoQueYaEstaTiraError()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        var administradorDeSistema = new Usuario();
        administradorDeSistema.EsAdminSistema = true;
        Proyecto proyecto1 = new Proyecto(nombre, descripcion, fechaInicio, administradorDeSistema);
        Proyecto proyecto2 = new Proyecto(nombre, "descripcion2", fechaInicio, administradorDeSistema);

        GestorProyectos gestorProyecto = new GestorProyectos();
        gestorProyecto.AgregarProyecto(proyecto1, administradorDeSistema);
        gestorProyecto.AgregarProyecto(proyecto2, administradorDeSistema);
    }
    
    [TestMethod]
    public void AgregarProyectoConAdminDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("P1", "descripcion", DateTime.Today, admin);
        
        var adminDTO = new UsuarioVerificarPermisosDTO {Id = admin.Id};
        var adminProyDTO = new UsuarioDTO { Id = admin.Id };
        var proyectoDTO = new ProyectoDTO {Id = proyecto.Id, Nombre = proyecto.Nombre, Descripcion = proyecto.Descripcion, FechaInicio = proyecto.FechaInicio, Administrador = adminProyDTO};
        
        _gp.AgregarProyecto(proyectoDTO, adminDTO);

        Assert.IsTrue(_gp.Proyectos.Any(proyecto =>
            proyecto.Nombre == "P1"));
    }

    [TestMethod]
    public void ObtenerProyectosVisiblesParaAdminSistema()
    {
        var gestor = new GestorProyectos();
        var admin = new Usuario("Admin123!");
        admin.EsAdminSistema = true;
        var p1 = new Proyecto("proyecto 1", "ssss", DateTime.Today, new Usuario());
        var p2 = new Proyecto("proyecto 2", "ssss", DateTime.Today, new Usuario());
        gestor.AgregarProyecto(p1, admin);
        gestor.AgregarProyecto(p2, admin);

        var proyectos = gestor.ObtenerProyectosVisibles(admin);

        Assert.AreEqual(2, proyectos.Count);
        Assert.IsTrue(proyectos.Contains(p1));
        Assert.IsTrue(proyectos.Contains(p2));
    }

    [TestMethod]
    public void ObtenerProyectosVisiblesParaAdminDeUnProyectoPeroNoMiembro()
    {
        var gestor = new GestorProyectos();
        var admin = new Usuario("Admin123!");
        admin.EsAdminSistema = true;
        var usuario = new Usuario("Usuario123!");
        var p1 = new Proyecto("proyecto 1", "ssss", DateTime.Today);
        var p2 = new Proyecto("proyecto 2", "ssss", DateTime.Today);
        p2.Administrador = usuario;
        gestor.AgregarProyecto(p1, admin);
        gestor.AgregarProyecto(p2, admin);
        gestor.AsignarUsuarioAProyecto(usuario, p1, admin);

        var proyectos = gestor.ObtenerProyectosVisibles(usuario);

        Assert.AreEqual(2, proyectos.Count);
        Assert.IsTrue(proyectos.Contains(p1));
        Assert.IsTrue(proyectos.Contains(p2));
    }
    
    [TestMethod]
    public void ObtenerProyectosVisiblesParaLiderDeUnProyectoPeroNoMiembro()
    {
        var gestor = new GestorProyectos();
        var admin = new Usuario("Admin123!");
        admin.EsAdminSistema = true;
        var usuario = new Usuario("Usuario123!");
        var p1 = new Proyecto("proyecto 1", "ssss", DateTime.Today, new Usuario());
        var p2 = new Proyecto("proyecto 2", "ssss", DateTime.Today, new Usuario());
        p1.Lider = usuario;
        p2.Administrador = usuario;
        gestor.AgregarProyecto(p1, admin);
        gestor.AgregarProyecto(p2, admin);

        var proyectos = gestor.ObtenerProyectosVisibles(usuario);

        Assert.AreEqual(2, proyectos.Count);
        Assert.IsTrue(proyectos.Contains(p1));
        Assert.IsTrue(proyectos.Contains(p2));
    }
    
    [TestMethod]
    public void ObtenerProyectosVisiblesDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("P1", "descripcion", DateTime.Today, admin);
        
        _gp.AgregarProyecto(proyecto, admin);
        
        var adminDTO = new UsuarioVerificarPermisosDTO {Id = admin.Id};
        var proyectoDTO = new ProyectoResumenDTO {Id = proyecto.Id, Nombre = proyecto.Nombre};

        var proyectos = _gp.ObtenerProyectosVisibles(adminDTO);
        
        Assert.IsTrue(proyectos.First().Nombre == proyectoDTO.Nombre);
    }

    [TestMethod]
    public void GestoresConMismoRepositorioCompartenLista()
    {
        var repo = new RepositorioEnMemoria<Proyecto>();
        var gestor1 = new GestorProyectos(repo);
        var gestor2 = new GestorProyectos(repo);

        var admin = new Usuario { EsAdminSistema = true };
        var p = new Proyecto();
        gestor1.AgregarProyecto(p, admin);

        CollectionAssert.Contains(gestor2.Proyectos, p);
    }

    [TestMethod]
    public void ObtenerDisponibilidadRecursoEntreFechasSinTareas()
    {
        var gp = new GestorProyectos();
        var recurso = new Recurso { CantidadDisponible = 3 };

        var fechaInicio = DateTime.Today;
        var fechaFin = DateTime.Today.AddDays(1);
        Assert.IsTrue(gp.ObtenerDisponibilidadRecurso(recurso, fechaInicio, fechaFin, 3));
    }

    [TestMethod]
    public void ObtenerDisponibilidadRecursoEntreFechasConTareasQueAfectan()
    {
        var gp = new GestorProyectos();
        var recurso = new Recurso { CantidadDisponible = 3 };
        var admin = new Usuario { EsAdminSistema = true };
        var p = new Proyecto { Administrador = admin };
        gp.AgregarProyecto(p, admin);
        var t = new Tarea("A", "", DateTime.Today.AddDays(1), 24);

        var fechaInicio = DateTime.Today;
        var fechaFin = DateTime.Today.AddDays(3);
        p.AgregarTarea(t, admin);
        p.AsignarRecursoATarea(admin, t, recurso, 3);
        Assert.IsFalse(gp.ObtenerDisponibilidadRecurso(recurso, fechaInicio, fechaFin, 1));
    }

    [TestMethod]
    public void TareasFueraDeFechaNoAfectanADisponibilidad()
    {
        var gp = new GestorProyectos();
        var recurso = new Recurso { CantidadDisponible = 3 };
        var admin = new Usuario { EsAdminSistema = true };
        var p = new Proyecto { Administrador = admin };
        gp.AgregarProyecto(p, admin);
        var t = new Tarea("A", "", DateTime.Today.AddDays(5), 24);

        var fechaInicio = DateTime.Today;
        var fechaFin = DateTime.Today.AddDays(3);
        p.AgregarTarea(t, admin);
        p.AsignarRecursoATarea(admin, t, recurso, 3);
        Assert.IsTrue(gp.ObtenerDisponibilidadRecurso(recurso, fechaInicio, fechaFin, 3));
    }
    
    [TestMethod]
    public void ObtenerDisponibilidadRecursoDelegaCorrectamente()
    {
        var fechaInicio = DateTime.Today;
        var fechaFin = DateTime.Today.AddDays(1);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var recurso = new Recurso { CantidadDisponible = 3 };
        _gr.AgregarRecurso(admin, recurso);

        var recursoDTO = new RecursoCantidadDisponibleDTO { Id = recurso.Id };
        
        Assert.IsTrue(_gp.ObtenerDisponibilidadRecurso(recursoDTO, fechaInicio, fechaFin, 3));
    }

    [TestMethod]
    public void EncontrarFechaDisponibilidadRecurso()
    {
        var gp = new GestorProyectos();
        var recurso = new Recurso { CantidadDisponible = 3 };
        Assert.AreEqual(DateTime.Today, gp.EncontrarFechaDisponible(recurso, 2, 3));
    }

    [TestMethod]
    public void EncontrarFechaDisponibilidadRecursoConTareas()
    {
        var gp = new GestorProyectos();
        var recurso = new Recurso { CantidadDisponible = 3 };
        var admin = new Usuario { EsAdminSistema = true };
        var p = new Proyecto { Administrador = admin };
        gp.AgregarProyecto(p, admin);
        var t = new Tarea("A", "", DateTime.Today, 24);
        p.AgregarTarea(t, admin);
        p.AsignarRecursoATarea(admin, t, recurso, 3);
        Assert.AreEqual(DateTime.Today.AddDays(1), gp.EncontrarFechaDisponible(recurso, 1, 3));
    }

    [TestMethod]
    [ExpectedException(typeof(RecursoIndisponibleException))]
    public void EncontrarFechaDisponibleTiraExcepcionSiNoSePuedeEncontrarFecha()
    {
        var gp = new GestorProyectos();
        var recurso = new Recurso { CantidadDisponible = 1 };
        gp.EncontrarFechaDisponible(recurso, 2, 1);
    }
    
    [TestMethod]
    public void EncontrarFechaDisponibleDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("P1", "descripcion", DateTime.Today, admin);
        var recurso = new Recurso { CantidadDisponible = 3 };
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        
        _gp.AgregarProyecto(proyecto, admin);
        _gr.AgregarRecurso(admin, recurso);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        _gp.AsignarRecursoATarea(admin, tarea, recurso, 3, proyecto);
        
        var recursoDTO = new RecursoCantidadDisponibleDTO {Id = recurso.Id};
        
        Assert.AreEqual(DateTime.Today.AddDays(1), _gp.EncontrarFechaDisponible(recursoDTO, 1, 3));
    }
    
    [TestMethod]
    public void AgregarTareaAProyectoDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var proyecto = new Proyecto("P1", "descripcion", DateTime.Today, admin);
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        
        _gp.AgregarProyecto(proyecto, admin);
        
        var adminDTO = new UsuarioVerificarPermisosDTO {Id = admin.Id};
        var proyectoDTO = new ProyectoDTO() {Id = proyecto.Id};
        var tareaDTO = new TareaDTO {Id = tarea.Id, Titulo = tarea.Titulo, FechaInicio = tarea.FechaInicio, Descripcion = tarea.Descripcion};

        _gp.AgregarTareaAProyecto(proyectoDTO, tareaDTO, adminDTO);
        
        Assert.IsTrue(_gp.Proyectos.First().Tareas.Count == 1);
    }

    [TestMethod]
    public void ObtenerTareasNoCompletadasDelegaEnProyectoCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea1 = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        var tarea2 = new Tarea("Barrer", "Cocina", DateTime.Today, 2);
        var tarea3 = new Tarea("Cocinar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        
        _gp.AgregarTareaAProyecto(proyecto, tarea1, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea2, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea3, admin);
        
        var proyectoDTO = new ProyectoDTO {Id = proyecto.Id};
        
        var res = _gp.TareasNoCompletadas(proyectoDTO);
        
        Assert.IsTrue(res.Count == 3);
    }

    [TestMethod]
    public void ObtenerTareaPorIdDelegaEnProyectoCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Barrer", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        
        var proyectoDTO = new ProyectoDTO {Id = proyecto.Id};
        
        var resultado = _gp.ObtenerTareaPorId(tarea.Id, proyectoDTO);
        
        Assert.IsTrue(tarea.Titulo == resultado.Titulo);
    }
    
    [TestMethod]
    public void TareasDisponiblesParaAsignarDelegaEnProyectoCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea1 = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        var tarea2 = new Tarea("Barrer", "Cocina", DateTime.Today, 2);
        var tarea3 = new Tarea("Cocinar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        _gp.AgregarProyecto(proyecto, admin);
        
        _gp.AgregarTareaAProyecto(proyecto, tarea1, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea2, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea3, admin);
        
        var proyectoDTO = new ProyectoDTO {Id = proyecto.Id};
        var tarea1DTO = new TareaDTO {Id = tarea1.Id};
        
        var res = _gp.TareasDisponiblesParaAsignar(tarea1DTO, proyectoDTO);
        
        Assert.IsTrue(res.Count == 2);
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AsignarMiembroATareaDevuelveErrorSiProyectoNoPertenece()
    {
        var gp = new GestorProyectos();
        var proyecto = new Proyecto();
        var tarea = new Tarea();
        var admin = new Usuario() { EsAdminSistema = true };
        var usuario = new Usuario();
        proyecto.Tareas.Add(tarea);
        
        gp.AsignarMiembroATarea(usuario, tarea, admin, proyecto);
    }
    
    [TestMethod]
    public void AsignarMiembroATareaDelegaEnProyectoCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        _gu.AgregarUsuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var miembroDeProyecto = _gu.Usuarios.First(u => u.Email == "ana@mail.com");

        _gp.AgregarProyecto(proyecto, admin);
        _gp.AsignarUsuarioAProyecto(miembroDeProyecto, proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);

        var proyectoDTO = new ProyectoDTO {Id = proyecto.Id};
        var adminDTO = new UsuarioVerificarPermisosDTO { Id = admin.Id };
        var miembroDeProyectoDTO = new UsuarioDTO {Id = miembroDeProyecto.Id};
        
        _gp.AsignarMiembroATarea(miembroDeProyectoDTO, tarea.Id, adminDTO, proyectoDTO);

        Assert.IsTrue(tarea.UsuariosAsignados.Contains(miembroDeProyecto) && miembroDeProyecto.TareasAsignadas.Contains(tarea));
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AsignarRecursoATareaDevuelveErrorSiProyectoNoPertenece()
    {
        var gp = new GestorProyectos();
        var proyecto = new Proyecto();
        var tarea = new Tarea();
        var admin = new Usuario() { EsAdminSistema = true };
        var recurso = new Recurso();
        proyecto.Tareas.Add(tarea);
        
        gp.AsignarRecursoATarea(admin, tarea, recurso, 2, proyecto);
    }
    
    [TestMethod]
    public void AsignarRecursoATareaDelegaEnProyectoCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        Recurso recurso = new Recurso();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        _gr.AgregarRecurso(admin, recurso);
        
        var proyectoDTO = new ProyectoDTO {Id = proyecto.Id};
        var adminDTO = new UsuarioVerificarPermisosDTO { Id = admin.Id };
        var recursoDTO = new RecursoDTO {Id = recurso.Id};

        _gp.AsignarRecursoATarea(adminDTO, tarea.Id, recursoDTO, 3, proyectoDTO);
        
        Assert.IsTrue(tarea.RecursoPerteneceATarea(recurso) && tarea.UsoTotalDeRecurso(recurso) == 3);
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void EliminarAsignacionDeTareaDevuelveErrorSiProyectoNoPertenece()
    {
        var gp = new GestorProyectos();
        var proyecto = new Proyecto();
        var tarea = new Tarea();
        var admin = new Usuario() { EsAdminSistema = true };
        var usuario = new Usuario();
        
        tarea.UsuariosAsignados.Add(usuario);
        usuario.TareasAsignadas.Add(tarea);
        proyecto.Tareas.Add(tarea);
        proyecto.MiembrosDelProyecto.Add(usuario);
        
        gp.EliminarAsignacionDeTarea(usuario, tarea, admin, proyecto);
    }
    
    [TestMethod]
    public void EliminarAsignacionDeTareaDelegaEnProyectoCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        _gu.AgregarUsuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var miembroDeProyecto = _gu.Usuarios.First(u => u.Email == "ana@mail.com");

        _gp.AgregarProyecto(proyecto, admin);
        _gp.AsignarUsuarioAProyecto(miembroDeProyecto, proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        _gp.AsignarMiembroATarea(miembroDeProyecto, tarea, admin, proyecto);

        var proyectoDTO = new ProyectoDTO {Id = proyecto.Id};
        var adminDTO = new UsuarioVerificarPermisosDTO { Id = admin.Id };
        var miembroDeProyectoDTO = new UsuarioDTO {Id = miembroDeProyecto.Id};
        
        _gp.EliminarAsignacionDeTarea(miembroDeProyectoDTO, tarea.Id, adminDTO, proyectoDTO);
        
        Assert.IsTrue(!tarea.UsuariosAsignados.Contains(miembroDeProyecto) && !miembroDeProyecto.TareasAsignadas.Contains(tarea));
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DesasignarRecursoDeTareaDeTareaDevuelveErrorSiProyectoNoPertenece()
    {
        var gp = new GestorProyectos();
        var proyecto = new Proyecto();
        var tarea = new Tarea();
        var recurso = new Recurso();
        var admin = new Usuario() { EsAdminSistema = true };
        
        tarea.AgregarRecurso(recurso,2);
        proyecto.Tareas.Add(tarea);
        
        gp.DesasignarRecursoDeTarea(admin, tarea, recurso, proyecto);
    }
    
    [TestMethod]
    public void DesasignarRecursoDeTareaDelegaEnProyectoCorrectamente()
    {
        var proyecto = new Proyecto("1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        
        Recurso recurso = new Recurso();
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        _gr.AgregarRecurso(admin, recurso);
        _gp.AsignarRecursoATarea(admin, tarea, recurso, 3, proyecto);
        
        var proyectoDTO = new ProyectoDTO {Id = proyecto.Id};
        var adminDTO = new UsuarioVerificarPermisosDTO { Id = admin.Id };
        var recursoDTO = new RecursoDTO {Id = recurso.Id};
        
        _gp.DesasignarRecursoDeTarea(adminDTO, tarea.Id, recursoDTO, proyectoDTO);
        
        Assert.IsTrue(!tarea.RecursoPerteneceATarea(recurso));
    }

    [TestMethod]
    public void ExportarProyectosLideradosPorDevuelveSoloProyectosDondeElUsuarioEsLider()
    {
        var hoy = DateTime.Today;
        var adminSistema = new Usuario { EsAdminSistema = true };
        var usuarioLider = new Usuario { Email = "lider@example.com" };
        var otroUsuario = new Usuario { Email = "otro@example.com" };

        var proyectoLiderado = new Proyecto("Proyecto A", "desc", hoy, adminSistema) { Lider = usuarioLider };
        var proyectoNoLiderado = new Proyecto("Proyecto B", "desc", hoy, adminSistema) { Lider = otroUsuario };

        var gestor = new GestorProyectos();
        gestor.AgregarProyecto(proyectoLiderado, adminSistema);
        gestor.AgregarProyecto(proyectoNoLiderado, adminSistema);
        var exportador = new ExportadorProyectosJSON();

        var resultado = gestor.ExportarProyectosLideradosPor(usuarioLider, exportador);

        Assert.IsTrue(resultado.Contains("Proyecto A"));
        Assert.IsTrue(resultado.Contains("Nombre"));
        Assert.IsFalse(resultado.Contains("Proyecto B"));
    }
    
    [TestMethod]
    public void ExportarProyectosJsonLideradosPorDelegaCorrectamente()
    {
        var hoy = DateTime.Today;
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        _gu.AgregarUsuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var usuarioLider = _gu.Usuarios.First(u => u.Email == "ana@mail.com");
        _gu.AgregarUsuario("Otro", "López", "otro@example.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var proyecto = new Proyecto("P1", "desc", hoy, new Usuario()) { Lider = usuarioLider };
        
        _gp.AgregarProyecto(proyecto, admin);
                
        var usuarioLiderDTO = new UsuarioDTO() { Id = usuarioLider.Id };

        var resultado = _gp.ExportarProyectosLideradosPor(usuarioLiderDTO, "JSON");

        Assert.IsTrue(resultado.Contains("P1") && resultado.Contains("Nombre"));
    }
    
    [TestMethod]
    public void ExportarProyectosCsvLideradosPorDelegaCorrectamente()
    {
        var hoy = DateTime.Today;
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        _gu.AgregarUsuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var usuarioLider = _gu.Usuarios.First(u => u.Email == "ana@mail.com");
        _gu.AgregarUsuario("Otro", "López", "otro@example.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var proyecto = new Proyecto("P1", "desc", hoy, new Usuario()) { Lider = usuarioLider };
        
        _gp.AgregarProyecto(proyecto, admin);
        var tarea = new Tarea("TareaA", "", 3);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
                
        var usuarioLiderDTO = new UsuarioDTO() { Id = usuarioLider.Id };

        var resultado = _gp.ExportarProyectosLideradosPor(usuarioLiderDTO, "CSV");

        Assert.IsTrue(resultado.Contains("P1") && resultado.Contains("TareaA"));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ExportarProyectosConMetodoNoImplementadoTiraExcepcion()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();

        var adminDto = _gu.ObtenerUsuarioDTOPorId(admin.Id);
        _gp.ExportarProyectosLideradosPor(adminDto, "FormatoInvalido");
    }

    [TestMethod]
    public void ProyectosLideradosPorDevuelveSoloProyectosDelUsuario()
    {
        var hoy = DateTime.Today;
        var usuarioLider = new Usuario { Email = "lider@example.com" };
        var otroUsuario = new Usuario { Email = "otro@example.com" };

        var proyecto1 = new Proyecto("P1", "desc", hoy, new Usuario()) { Lider = usuarioLider };
        var proyecto2 = new Proyecto("P2", "desc", hoy, new Usuario()) { Lider = otroUsuario };


        var gestor = new GestorProyectos();
        gestor.AgregarProyecto(proyecto1, new Usuario { EsAdminSistema = true });
        gestor.AgregarProyecto(proyecto2, new Usuario { EsAdminSistema = true });

        var resultado = gestor.ProyectosLideradosPor(usuarioLider);

        Assert.AreEqual(1, resultado.Count);
        Assert.AreSame(proyecto1, resultado[0]);
    }
    
    [TestMethod]
    public void ModificarLiderDeProyectoConUsuarioAdmin()
    {
        var hoy = DateTime.Today;
        var antiguoLider = new Usuario { Email = "lider@example.com" };
        var nuevoLider = new Usuario { Email = "otro@example.com" };
        var admin = new Usuario { EsAdminSistema = true };

        var proyecto1 = new Proyecto("P1", "desc", hoy, admin, antiguoLider);

        var gestor = new GestorProyectos();
        gestor.AgregarProyecto(proyecto1, admin);

        gestor.ModificarLiderDeProyecto(proyecto1, nuevoLider, admin);

        Assert.AreEqual(nuevoLider, proyecto1.Lider);
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void ModificarLiderDeProyectoConUsuarioNoAdmin()
    {
        var hoy = DateTime.Today;
        var antiguoLider = new Usuario { Email = "lider@example.com" };
        var nuevoLider = new Usuario { Email = "otro@example.com" };
        var admin = new Usuario { EsAdminSistema = true };

        var proyecto1 = new Proyecto("P1", "desc", hoy, admin, antiguoLider);

        var gestor = new GestorProyectos();
        gestor.AgregarProyecto(proyecto1, admin);

        gestor.ModificarLiderDeProyecto(proyecto1, nuevoLider, antiguoLider);
    }
    
    [TestMethod]
    public void ModificarLiderDeProyectoDelegaCorrectamente()
    {
        var hoy = DateTime.Today;
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        _gu.AgregarUsuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var antiguoLider = _gu.Usuarios.First(u => u.Email == "ana@mail.com");
        _gu.AgregarUsuario("Marcos", "López", "marcos@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var nuevoLider = _gu.Usuarios.First(u => u.Email == "marcos@mail.com");

        var proyecto = new Proyecto("P1", "desc", hoy, new Usuario()) { Administrador = admin, Lider = antiguoLider };
        
        _gp.AgregarProyecto(proyecto, admin);
        
        var proyectoDTO = new ProyectoDTO() { Id = proyecto.Id };
        var nuevoLiderDTO = new UsuarioDTO() { Id = nuevoLider.Id };
        var adminDTO = new UsuarioVerificarPermisosDTO() { Id = admin.Id };
        
        _gp.ModificarLiderDeProyecto(proyectoDTO, nuevoLiderDTO, adminDTO);

        Assert.AreEqual(nuevoLider, proyecto.Lider);
    }

    [TestMethod]
    public void ObtenerDisponibilidadDeRecursoPorFechaHayClavePorCadaFecha()
    {
        var gp = new GestorProyectos();
        var r = new Recurso();
        var dic = gp.DisponibilidadRecursoPorFechas(r, DateTime.Today, DateTime.Today.AddDays(2));
        var fechas = new List<DateTime>
        {
            DateTime.Today,
            DateTime.Today.AddDays(1),
            DateTime.Today.AddDays(2),
        };
        CollectionAssert.AreEquivalent(fechas, dic.Keys);
    }

    [TestMethod]
    public void ObtenerDisponibilidadDeRecursoPorFechaPorDefectoEsCantiadDeRecurso()
    {
        var gp = new GestorProyectos();
        var recurso = new Recurso { CantidadDisponible = 3 };
        var dic = gp.DisponibilidadRecursoPorFechas(recurso, DateTime.Today, DateTime.Today.AddDays(3));
        Assert.IsTrue(dic.All(t => t.Value == 3));
    }

    [TestMethod]
    public void ObtenerDisponibilidadDeRecursoPorFechasCuandoElRecursoEsUtilizado()
    {
        var gp = new GestorProyectos();
        var recurso = new Recurso { CantidadDisponible = 3 };
        var admin = new Usuario { EsAdminSistema = true };
        var p = new Proyecto { Administrador = admin };
        var t = new Tarea {FechaInicio = DateTime.Today, DuracionEnHoras = 24};
        gp.AgregarProyecto(p, admin);
        p.AgregarTarea(t, admin);
        p.AsignarRecursoATarea(admin, t, recurso, 2);

        var dic = gp.DisponibilidadRecursoPorFechas(recurso, DateTime.Today, DateTime.Today.AddDays(4));
        
        Assert.AreEqual(1, dic[DateTime.Today]);
        Assert.AreEqual(3, dic[DateTime.Today.AddDays(1)]);
    }
    
    [TestMethod]
    public void ObtenerDisponibilidadDeRecursoPorFechaDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var recurso = new Recurso { CantidadDisponible = 3 };
        
        _gr.AgregarRecurso(admin, recurso);
        
        var recursoDTO = new RecursoCantidadDisponibleDTO { Id = recurso.Id };
        
        var dic = _gp.DisponibilidadRecursoPorFechas(recursoDTO, DateTime.Today, DateTime.Today.AddDays(3));
        Assert.IsTrue(dic.All(t => t.Value == 3));
    }
    
    [TestMethod]
    public void RecursosUsadosPorProyectoDelegaCorrectamente()
    {
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        var recurso = new Recurso { CantidadDisponible = 3 };
        var proyecto = new Proyecto("P1", "desc", DateTime.Today, new Usuario());
        var tarea = new Tarea("Limpiar", "Cocina", DateTime.Today, 2);
        
        _gp.AgregarProyecto(proyecto, admin);
        _gp.AgregarTareaAProyecto(proyecto, tarea, admin);
        _gr.AgregarRecurso(admin, recurso);
        _gp.AsignarRecursoATarea(admin, tarea, recurso, 3, proyecto);
        
        var proyectoDTO = new ProyectoDTO { Id = proyecto.Id };
        
        var res = _gp.RecursosUsadosPorProyecto(proyectoDTO);
        Assert.IsTrue(res.Count() == 1);
    }
    
    [TestMethod]
    public void EliminarLiderDeProyectoEliminaCorrectamente()
    {
        var hoy = DateTime.Today;
        var antiguoLider = new Usuario { Email = "lider@example.com" };
        var admin = new Usuario { EsAdminSistema = true };

        var proyecto1 = new Proyecto("P1", "desc", hoy, admin, antiguoLider);

        var gestor = new GestorProyectos();
        gestor.AgregarProyecto(proyecto1, admin);

        gestor.EliminarLiderDeProyecto(proyecto1, admin);

        Assert.AreEqual(null, proyecto1.Lider);
    }
    
    [TestMethod]
    public void EliminarLiderDeProyectoDelega()
    {
        var hoy = DateTime.Today;
        _gu.AgregarAdministrador("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Pass_Juan1", (Usuario?) null);
        var admin = _gu.Usuarios.First();
        _gu.AgregarUsuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*", admin);
        var usuarioLider = _gu.Usuarios.First(u => u.Email == "ana@mail.com");
        
        var proyecto = new Proyecto("P1", "desc", hoy, new Usuario()) { Administrador = admin, Lider = usuarioLider };
        
        _gp.AgregarProyecto(proyecto, admin);
        
        var proyectoDTO = new ProyectoDTO() { Id = proyecto.Id };
        var adminDTO = new UsuarioVerificarPermisosDTO() { Id = admin.Id };
        
        _gp.EliminarLiderDeProyecto(proyectoDTO, adminDTO);

        Assert.AreEqual(null, proyecto.Lider);
    }
}