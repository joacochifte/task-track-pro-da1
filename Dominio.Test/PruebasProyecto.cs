using Dominio.Enums;
using Dominio.Excepciones;

namespace Dominio.Test;

[TestClass]
public class PruebasProyecto
{
    [TestMethod]
    public void CrearProyecto()
    {
        Proyecto p = new Proyecto();
        Assert.IsInstanceOfType<Proyecto>(p);
    }
    
    [TestMethod]
    public void AsignarNombre()
    {
        Proyecto p = new Proyecto();
        p.Nombre = "Nombre";
        Assert.AreEqual(p.Nombre, "Nombre");
    }
     
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NombreNoVacio()
    {
        var proyecto = new Proyecto();
        proyecto.Nombre = "";
    }

    [TestMethod]
    public void AsignarDescripcion()
    {
        Proyecto p = new Proyecto();
        p.Descripcion = "Descripcion";
        Assert.AreEqual(p.Descripcion, "Descripcion");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AsignarDescripcionMayora400()
    {
        Proyecto p = new Proyecto();
        p.Descripcion =
            new string('A', 401);
    }
    
    [TestMethod]
    public void AsignarFechaInicio()
    {
        Proyecto p = new Proyecto();
        var fechaActual = DateTime.Today;
        p.FechaInicio = fechaActual;
        Assert.AreEqual(p.FechaInicio, fechaActual);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void AsignarFechaInicioPasada()
    {
        Proyecto p = new Proyecto();
        p.FechaInicio = DateTime.Today.AddDays(-1);
    }
    
    
    [TestMethod]
    public void AsignarAdministrador()
    {
        Proyecto proyecto = new Proyecto();
        Usuario usuario = new Usuario();

        proyecto.Administrador = usuario;
        
        Assert.AreEqual(proyecto.Administrador, usuario);
    }
    
    [TestMethod]
    public void ConstructorConParametros()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        
        Proyecto p1 = new Proyecto();
        p1.Nombre = nombre;
        p1.Descripcion = descripcion;
        p1.FechaInicio = fechaInicio;
        
        Proyecto p2 = new Proyecto(nombre, descripcion, fechaInicio);
        Assert.IsTrue(p1.Nombre == p2.Nombre && p1.Descripcion == p2.Descripcion && p1.FechaInicio == p2.FechaInicio);
    }
    
    [TestMethod]
    public void ConstructorCon4Parametros()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        var usuarioAdmin =  new Usuario();
        
        Proyecto p1 = new Proyecto();
        p1.Nombre = nombre;
        p1.Descripcion = descripcion;
        p1.FechaInicio = fechaInicio;
        p1.Administrador = usuarioAdmin;
        
        
        Proyecto p2 = new Proyecto(nombre, descripcion, fechaInicio,  usuarioAdmin);
        Assert.IsTrue(p1.Nombre == p2.Nombre && p1.Descripcion == p2.Descripcion && p1.FechaInicio == p2.FechaInicio && p1.Administrador == usuarioAdmin);
    }
    
    [TestMethod]
    public void ConstructorCon5Parametros()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        var usuarioAdmin =  new Usuario();
        var usuarioLider = new Usuario();
        
        Proyecto p1 = new Proyecto();
        p1.Nombre = nombre;
        p1.Descripcion = descripcion;
        p1.FechaInicio = fechaInicio;
        p1.Administrador = usuarioAdmin;
        p1.Lider = usuarioLider;
        
        
        Proyecto p2 = new Proyecto(nombre, descripcion, fechaInicio,  usuarioAdmin, usuarioLider);
        Assert.IsTrue(p1.Nombre == p2.Nombre && p1.Descripcion == p2.Descripcion && p1.FechaInicio == p2.FechaInicio && p1.Lider == p2.Lider && p1.Administrador == usuarioAdmin);
    }
    
    [TestMethod]
    public void ProyectosIguales()
    {
        var nombre = "Proyecto";
        Proyecto p1 = new Proyecto(nombre, "descripción 1", DateTime.Today);
        Proyecto p2 = new Proyecto(nombre, "descripción 2", DateTime.Today.AddDays(1));

        Assert.IsTrue(p1.Equals(p2));
    }
    
    [TestMethod]
    public void ProyectoDiferenteANull()
    {
        Proyecto p = new Proyecto("Nombre", "descripción", DateTime.Today);
        Assert.IsFalse(p.Equals(null));
    }
    
    [TestMethod]
    public void ProyectoDiferenteAInstanciaDeOtraClase()
    {
        Proyecto p = new Proyecto("Nombre", "descripción", DateTime.Today);
        Usuario u = new Usuario();
        Assert.IsFalse(p.Equals(u));
    }
    
    [TestMethod]
    public void ProyectoConNombresDiferentesSonDiferentes()
    {
        Proyecto p1 = new Proyecto("Nombre 1", "descripción", DateTime.Today);
        Proyecto p2 = new Proyecto("Nombre 2", "descripción", DateTime.Today);
        Assert.IsFalse(p1.Equals(p2));
    }
    
    [TestMethod]
    public void NoAgregarAsignacionRepetida()
    {
        var proyecto = new Proyecto();
        var usuario  = new Usuario();

        proyecto.AgregarMiembro(usuario);
        proyecto.AgregarMiembro(usuario);

        Assert.AreEqual(1, proyecto.MiembrosDelProyecto.Count);
    }

    [TestMethod]
    public void ObtenerListaTareas()
    {
        Proyecto p = new Proyecto();
        CollectionAssert.AreEqual(new List<Tarea>(), p.Tareas);
    }
    
    [TestMethod]
    public void AdministradorDeProyectoAgregaTareas()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        Tarea tarea = new Tarea();

        proyecto.AgregarTarea(tarea, administrador);
        
        Assert.IsTrue(proyecto.Tareas.Contains(tarea));
    }
    
    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void NoAdministradorDeProyectoNoAgregaTareas()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var falsoAdmin = new Usuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1),  "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        Tarea tarea = new Tarea();

        proyecto.AgregarTarea(tarea, falsoAdmin);
    }
    
    [TestMethod]
    public void AdministradorDeSistemasAgregaTareas()
    {
        var administradorDeProyecto = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var administradorDeSistema = new Usuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1),  "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administradorDeProyecto);
        Tarea tarea = new Tarea();
        administradorDeSistema.EsAdminSistema = true;

        proyecto.AgregarTarea(tarea, administradorDeSistema);
        
        Assert.IsTrue(proyecto.Tareas.Contains(tarea));
    }
    
    [TestMethod]
    public void NoAgregaTareasRepetidas()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        Tarea tarea = new Tarea();

        proyecto.AgregarTarea(tarea, administrador);
        proyecto.AgregarTarea(tarea, administrador);
        
        Assert.AreEqual(1, proyecto.Tareas.Count);
    }
    
    [TestMethod]
    public void AdministradorDeProyectoEliminaTareas()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        Tarea tarea = new Tarea();
        proyecto.Tareas.Add(tarea);
        
        proyecto.EliminarTarea(tarea, administrador);
        
        Assert.IsFalse(proyecto.Tareas.Contains(tarea));
    }
    
    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void NoAdministradorDeProyectoNoEliminaTareas()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var falsoAdmin = new Usuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1),  "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        Tarea tarea = new Tarea();
        proyecto.Tareas.Add(tarea);
        
        proyecto.EliminarTarea(tarea, falsoAdmin);
    }
    
    [TestMethod]
    public void AdministradorDeSistemasEliminaTareas()
    {
        var administradorDeProyecto = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var administradorDeSistema = new Usuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1),  "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administradorDeProyecto);
        Tarea tarea = new Tarea();
        administradorDeSistema.EsAdminSistema = true;
        proyecto.Tareas.Add(tarea);
        
        proyecto.EliminarTarea(tarea, administradorDeSistema);
        
        Assert.IsFalse(proyecto.Tareas.Contains(tarea));
    }
    
    [TestMethod]
    public void LiderDeProyectoAgregaTareas()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var lider = new Usuario("Joaco", "Lopez", "joaco@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        Tarea tarea = new Tarea();
        
        proyecto.Lider = lider;
        proyecto.AgregarTarea(tarea, lider);
        
        Assert.IsTrue(proyecto.Tareas.Contains(tarea));
    }
    
    [TestMethod]
    public void LiderDeProyectoEliminaTareas()
    {
        var admin = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var lider = new Usuario("Joaco", "Lopez", "joaco@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, admin);
        Tarea tarea = new Tarea();

        proyecto.Lider = lider;
        proyecto.Tareas.Add(tarea);
        proyecto.EliminarTarea(tarea, lider);
        
        Assert.IsFalse(proyecto.Tareas.Contains(tarea));
    }
    
    [TestMethod]
    public void EliminarTareaEliminaAsignacionesMiembrosATarea()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var usuarioAsignado1 = new Usuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var usuarioAsignado2 = new Usuario("Felipe", "Rodríguez", "felipe@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var usuarioAsignado3 = new Usuario("Germán", "López", "german@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, administrador);
        var tarea = new Tarea();

    
        proyecto.MiembrosDelProyecto.Add(usuarioAsignado1);
        proyecto.MiembrosDelProyecto.Add(usuarioAsignado2);
        proyecto.MiembrosDelProyecto.Add(usuarioAsignado3);
        proyecto.Tareas.Add(tarea);
        
        tarea.UsuariosAsignados.Add(usuarioAsignado1);
        usuarioAsignado1.TareasAsignadas.Add(tarea);
        tarea.UsuariosAsignados.Add(usuarioAsignado2);
        usuarioAsignado2.TareasAsignadas.Add(tarea);
        tarea.UsuariosAsignados.Add(usuarioAsignado3);
        usuarioAsignado3.TareasAsignadas.Add(tarea);

        proyecto.EliminarTarea(tarea, administrador);

        Assert.IsFalse(usuarioAsignado1.TareasAsignadas.Contains(tarea) && usuarioAsignado1.TareasAsignadas.Contains(tarea) && usuarioAsignado1.TareasAsignadas.Contains(tarea));
    }
    
    [TestMethod]
    public void AsignarMiembroATareaAgregaUsuarioALaListaDeAsignados()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var miembroDeProyecto = new Usuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        var tarea = new Tarea();

        proyecto.MiembrosDelProyecto.Add(miembroDeProyecto);
        proyecto.Tareas.Add(tarea);

        proyecto.AsignarMiembroATarea(miembroDeProyecto, tarea, administrador);

        Assert.IsTrue(tarea.UsuariosAsignados.Contains(miembroDeProyecto));
    }
    
    [TestMethod]
    public void AsignarMiembroATareaAgregaTareaALaListaDeTareasAsignadas()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var miembroDeProyecto = new Usuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        var tarea = new Tarea();

        proyecto.MiembrosDelProyecto.Add(miembroDeProyecto);
        proyecto.Tareas.Add(tarea);

        proyecto.AsignarMiembroATarea(miembroDeProyecto, tarea, administrador);

        Assert.IsTrue(miembroDeProyecto.TareasAsignadas.Contains(tarea));
    }
    
    [TestMethod]
    public void LiderDeProyectoPuedeAsignarMiembroATarea()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var lider = new Usuario("Joaco", "Lopez", "joaco@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var miembroDeProyecto = new Usuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        var tarea = new Tarea();

        proyecto.Lider = lider;
        proyecto.Tareas.Add(tarea);
        proyecto.MiembrosDelProyecto.Add(miembroDeProyecto);
        proyecto.AsignarMiembroATarea(miembroDeProyecto, tarea, lider);

        Assert.IsTrue(miembroDeProyecto.TareasAsignadas.Contains(tarea));
        Assert.IsTrue(tarea.UsuariosAsignados.Contains(miembroDeProyecto));
    }
    
    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void NoAdminDelProyectoNoPuedeAsignarMiembroATarea()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var falsoAdmin = new Usuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1),  "Abcd1234*");
        var miembroDeProyecto = new Usuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        var tarea = new Tarea();
        
        proyecto.MiembrosDelProyecto.Add(miembroDeProyecto);
        proyecto.Tareas.Add(tarea);

        proyecto.AsignarMiembroATarea(miembroDeProyecto, tarea, falsoAdmin);
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void NoMiembroDeProyectoNoPuedeSerAsignadoATarea()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var noMiembroDeProyecto = new Usuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        var tarea = new Tarea();

        proyecto.Tareas.Add(tarea);

        proyecto.AsignarMiembroATarea(noMiembroDeProyecto, tarea, administrador);
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void NoTareaDeProyectoNoPuedeSerAsignada()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var miembroDeProyecto = new Usuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        var tarea = new Tarea();

        proyecto.MiembrosDelProyecto.Add(miembroDeProyecto);

        proyecto.AsignarMiembroATarea(miembroDeProyecto, tarea, administrador);
    }
    
    [TestMethod]
    public void EliminarAsignacionDeTareaQuitaUsuarioDeListaDeAsignados()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var miembroDeProyecto = new Usuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        var tarea = new Tarea();

        proyecto.MiembrosDelProyecto.Add(miembroDeProyecto);
        proyecto.Tareas.Add(tarea);
        
        tarea.UsuariosAsignados.Add(miembroDeProyecto);
        miembroDeProyecto.TareasAsignadas.Add(tarea);

        proyecto.EliminarAsignacionDeTarea(miembroDeProyecto, tarea, administrador);

        Assert.IsFalse(tarea.UsuariosAsignados.Contains(miembroDeProyecto));
    }
    
    [TestMethod]
    public void LiderPuedeEliminarAsignacionDeTarea()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var lider = new Usuario("Joaco", "Lopez", "joaco@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var miembroDeProyecto = new Usuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        var tarea = new Tarea();

        proyecto.Lider = lider;
        proyecto.MiembrosDelProyecto.Add(miembroDeProyecto);
        proyecto.Tareas.Add(tarea);
        
        tarea.UsuariosAsignados.Add(miembroDeProyecto);
        miembroDeProyecto.TareasAsignadas.Add(tarea);

        proyecto.EliminarAsignacionDeTarea(miembroDeProyecto, tarea, lider);

        Assert.IsFalse(tarea.UsuariosAsignados.Contains(miembroDeProyecto));
        Assert.IsFalse(miembroDeProyecto.TareasAsignadas.Contains(tarea));
    }
    
    [TestMethod]
    public void EliminarAsignacionDeTareaQuitaTareaDeListaDeTareasAsignadas()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var miembroDeProyecto = new Usuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        var tarea = new Tarea();

        proyecto.MiembrosDelProyecto.Add(miembroDeProyecto);
        proyecto.Tareas.Add(tarea);
        
        tarea.UsuariosAsignados.Add(miembroDeProyecto);
        miembroDeProyecto.TareasAsignadas.Add(tarea);

        proyecto.EliminarAsignacionDeTarea(miembroDeProyecto, tarea, administrador);

        Assert.IsFalse(miembroDeProyecto.TareasAsignadas.Contains(tarea));
    }
    
    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void NoAdminDelProyectoNoPuedeEliminarAsignacionMiembroATarea()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var falsoAdmin = new Usuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1),  "Abcd1234*");
        var miembroDeProyecto = new Usuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        var tarea = new Tarea();
        
        proyecto.MiembrosDelProyecto.Add(miembroDeProyecto);
        proyecto.Tareas.Add(tarea);
        
        tarea.UsuariosAsignados.Add(miembroDeProyecto);
        miembroDeProyecto.TareasAsignadas.Add(tarea);

        proyecto.EliminarAsignacionDeTarea(miembroDeProyecto, tarea, falsoAdmin);
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void NoSePuedeEliminarAsignacionSiUsuarioNoEstabaAsignadoALaTarea()
    {
        var administrador = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var miembroDeProyecto = new Usuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto("Nombre", "Descripción", DateTime.Today, administrador);
        var tarea = new Tarea();

        proyecto.MiembrosDelProyecto.Add(miembroDeProyecto);
        proyecto.Tareas.Add(tarea);

        proyecto.EliminarAsignacionDeTarea(miembroDeProyecto, tarea, administrador);
    }
    
    [TestMethod]
    public void MiembroAsignadoPuedeMarcarTareaComoEfectuada()
    {
        var miembroDeProyecto = new Usuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto();
        var tarea = new Tarea();

        proyecto.MiembrosDelProyecto.Add(miembroDeProyecto);
        proyecto.Tareas.Add(tarea);
        
        tarea.UsuariosAsignados.Add(miembroDeProyecto);
        miembroDeProyecto.TareasAsignadas.Add(tarea);

        proyecto.MarcarTareaComoEfectuada(miembroDeProyecto, tarea);

        Assert.IsTrue(tarea.Estado == EstadoTarea.Completado);
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void MiembroNoAsignadoNoPuedeMarcarTareaComoEfectuada()
    {
        var miembroDeProyecto = new Usuario("Ana", "López", "ana@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var proyecto = new Proyecto();
        var tarea = new Tarea();

        proyecto.MiembrosDelProyecto.Add(miembroDeProyecto);
        proyecto.Tareas.Add(tarea);

        proyecto.MarcarTareaComoEfectuada(miembroDeProyecto, tarea);
    }

    [TestMethod]
    public void CaminoCriticoSinTareas()
    {
        Proyecto p = new Proyecto();
        CollectionAssert.AreEqual(new List<Tarea>(), p.CaminoCritico());
    }

    [TestMethod]
    public void CaminoCriticoUnaSolaTarea()
    {
        Proyecto p = new Proyecto();
        Tarea t = new Tarea("Título", "", 100);
        p.Tareas.Add(t);
        CollectionAssert.AreEqual(new List<Tarea>() {t}, p.CaminoCritico());
    }

    [TestMethod]
    public void CaminoCriticoTareasLineales()
    {
        // CASO: A -> B -> C
        var a = new Tarea("A", "", 20);
        var b = new Tarea("B", "", 50);
        var c = new Tarea("C", "", 20);

        var a_b = new Sucesor();
        a_b.Tarea = b;
        a.Sucesores.Add(a_b);
        
        var b_c = new Sucesor();
        b_c.Tarea = c;
        b.Sucesores.Add(b_c);

        var p = new Proyecto();
        p.Tareas.Add(b);
        p.Tareas.Add(a);
        p.Tareas.Add(c);
        
        CollectionAssert.AreEqual(new List<Tarea>() {a, b, c}, p.CaminoCritico());
    }

    [TestMethod]
    public void CaminoCriticoTareasConRamas()
    {
        // CASO: A -> B y A -> C.
        var a = new Tarea("A", "", 20);
        var b = new Tarea("B", "", 50);
        var c = new Tarea("C", "", 20);

        var a_b = new Sucesor();
        a_b.Tarea = b;
        a.Sucesores.Add(a_b);
        
        var a_c = new Sucesor();
        a_c.Tarea = c;
        a.Sucesores.Add(a_c);
        
        var p = new Proyecto();
        p.Tareas.Add(a);
        p.Tareas.Add(c);
        p.Tareas.Add(b);
        
        CollectionAssert.AreEqual(new List<Tarea>() {a,b}, p.CaminoCritico());
        Assert.AreEqual(30, c.Holgura);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CaminoCriticoDeUnCiclo()
    {
        // Caso A -> B, B -> C, C -> A
        var a = new Tarea();
        var b = new Tarea();
        var c = new Tarea();

        var a_b = new Sucesor();
        a_b.Tarea = b;
        a.Sucesores.Add(a_b);

        var b_c = new Sucesor();
        b_c.Tarea = c;
        b.Sucesores.Add(b_c);

        var c_a = new Sucesor();
        c_a.Tarea = a;
        c.Sucesores.Add(c_a);

        var p = new Proyecto();
        p.Tareas.Add(a);
        p.Tareas.Add(c);
        p.Tareas.Add(b);
        
        p.CaminoCritico();
    }

    [TestMethod]
    public void CaminoCriticoConMasDeUnCaminoCriticoPosible()
    {
        var a = new Tarea("A", "", 20);
        var b = new Tarea("B", "", 30);
        var c = new Tarea("C", "", 30);
        var d = new Tarea("D", "", 20);
        
        var a_b = new Sucesor();
        a_b.Tarea = b;
        a.Sucesores.Add(a_b);
        
        var c_d = new Sucesor();
        c_d.Tarea = d;
        c.Sucesores.Add(c_d);
        
        var p = new Proyecto();
        p.Tareas.Add(a);
        p.Tareas.Add(c);
        p.Tareas.Add(b);
        p.Tareas.Add(d);

        var posiblesResultados = new List<List<Tarea>>
        {
            new List<Tarea>() { a, b },
            new List<Tarea>() { c, d },
        };
        
        Assert.IsTrue(posiblesResultados.Any(caminoCritico => caminoCritico.SequenceEqual(p.CaminoCritico())));
    }

    [TestMethod]
    public void AsignarRecursoATareaConUsuarioAdministrador()
    {
        Proyecto proyecto = new Proyecto();
        Usuario usuario = new Usuario();
        Tarea tarea = new Tarea("T", "", 20);
        Recurso recurso = new Recurso();
        
        proyecto.Tareas.Add(tarea);
        proyecto.MiembrosDelProyecto.Add(usuario);
        proyecto.Administrador = usuario;

        proyecto.AsignarRecursoATarea(usuario, tarea, recurso, 3);
        
        Assert.IsTrue(tarea.RecursoPerteneceATarea(recurso));
        Assert.AreEqual(3, tarea.UsoTotalDeRecurso(recurso));
    }

    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void AsignarRecursoATareaConUsuarioNoAdministrador()
    {
        Proyecto proyecto = new Proyecto();
        Usuario usuario = new Usuario();
        Tarea tarea = new Tarea("T", "", 20);
        Recurso recurso = new Recurso();
        
        proyecto.Tareas.Add(tarea);
        proyecto.MiembrosDelProyecto.Add(usuario);
        proyecto.AsignarRecursoATarea(usuario, tarea, recurso, 3);
        
        Assert.IsFalse(tarea.RecursoPerteneceATarea(recurso));
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AsignarRecursoATareaQueNoPerteneceAlProyecto()
    {
        Proyecto proyecto = new Proyecto();
        Usuario usuario = new Usuario();
        Tarea tarea = new Tarea("T", "", 20);
        Recurso recurso = new Recurso();
        
        proyecto.MiembrosDelProyecto.Add(usuario);
        proyecto.Administrador = usuario;
        proyecto.AsignarRecursoATarea(usuario, tarea, recurso, 3);
        
        Assert.IsFalse(tarea.RecursoPerteneceATarea(recurso));
    }
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void NoAsignarRecursoATareaCompletada()
    {
        Proyecto proyecto = new Proyecto();
        Usuario usuario = new Usuario();
        Tarea tarea = new Tarea("T", "", 20);
        Recurso recurso = new Recurso();
        tarea.CompletarTarea();
        
        proyecto.Tareas.Add(tarea);
        proyecto.MiembrosDelProyecto.Add(usuario);
        proyecto.Administrador = usuario;
        proyecto.AsignarRecursoATarea(usuario, tarea, recurso, 3);
        
    }
    
    [TestMethod]
    public void DesasignarRecursoATareaConUsuarioAdministrador()
    {
        Proyecto proyecto = new Proyecto();
        Usuario usuario = new Usuario();
        Tarea tarea = new Tarea("T", "", 20);
        Recurso recurso = new Recurso();
        
        tarea.AgregarRecurso(recurso, 2);
        proyecto.Tareas.Add(tarea);
        proyecto.MiembrosDelProyecto.Add(usuario);
        proyecto.Administrador = usuario;
        
        proyecto.DesasignarRecursoDeTarea(usuario, tarea, recurso);
        
        Assert.IsTrue(!tarea.RecursoPerteneceATarea(recurso) && tarea.Recursos.Count == 0);
    }
    
    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void DesasignarRecursoATareaConUsuarioNoAdministrador()
    {
        Proyecto proyecto = new Proyecto();
        var usuario = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var admin = new Usuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        Tarea tarea = new Tarea("T", "", 20);
        Recurso recurso = new Recurso();
        
        tarea.AgregarRecurso(recurso, 2);
        proyecto.Tareas.Add(tarea);
        proyecto.MiembrosDelProyecto.Add(usuario);
        proyecto.Administrador = admin;
        
        proyecto.DesasignarRecursoDeTarea(usuario, tarea, recurso);
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DesasignarRecursoATareaQueNoPerteneceAlProyecto()
    {
        Proyecto proyecto = new Proyecto();
        var admin = new Usuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        Tarea tarea = new Tarea("T", "", 20);
        Recurso recurso = new Recurso();
        proyecto.Administrador = admin;
        
        tarea.AgregarRecurso(recurso, 2);
        proyecto.MiembrosDelProyecto.Add(admin);
        
        
        proyecto.DesasignarRecursoDeTarea(admin, tarea, recurso);
    }
    
    [TestMethod]
    public void DesasignarRecursoATareaConUsuarioAdministradorSistema()
    {
        Proyecto proyecto = new Proyecto();
        var admin = new Usuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1), "Abcd1234*") {EsAdminSistema = true};
        Tarea tarea = new Tarea("T", "", 20);
        Recurso recurso = new Recurso();
        
        tarea.AgregarRecurso(recurso, 2);
        proyecto.Tareas.Add(tarea);
        
        proyecto.DesasignarRecursoDeTarea(admin, tarea, recurso);
        
        Assert.IsTrue(tarea.UsoTotalDeRecurso(recurso) == 0 && tarea.Recursos.Count == 0);
    }
    
    [TestMethod]
    public void ModificarCantidadRecursoDeTareaConUsuarioAdministrador()
    {
        var admin = new Usuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        Proyecto proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, admin);
        Tarea tarea = new Tarea("T", "", 20);
        Recurso recurso = new Recurso();
        
        tarea.AgregarRecurso(recurso, 2);
        proyecto.Tareas.Add(tarea);

        const int NuevaCantidad = 5;
        
        proyecto.ModificarCantidadRecursoDeTarea(admin, tarea, recurso, NuevaCantidad);
        
        Assert.AreEqual(NuevaCantidad, tarea.UsoTotalDeRecurso(recurso));
    }
    
    [TestMethod]
    [ExpectedException(typeof(NoAutorizadoException))]
    public void ModificarCantidadRecursoDeTareaConUsuarioNoAdministrador()
    {
        var admin = new Usuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        var usuario = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        Proyecto proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, admin);
        Tarea tarea = new Tarea("T", "", 20);
        Recurso recurso = new Recurso();
        
        tarea.AgregarRecurso(recurso, 2);
        proyecto.Tareas.Add(tarea);

        var nuevaCantidad = 5;
        
        proyecto.ModificarCantidadRecursoDeTarea(usuario, tarea, recurso, nuevaCantidad);
    }
    
    [TestMethod]
    public void ModificarCantidadRecursoDeTareaConUsuarioAdministradorSistemas()
    {
        var adminSistemas = new Usuario("Marcos", "González", "marcos@mail.com", new DateTime(2000, 1, 1), "Abcd1234*") {EsAdminSistema = true};
        var adminProyecto = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        Proyecto proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, adminProyecto);
        Tarea tarea = new Tarea("T", "", 20);
        Recurso recurso = new Recurso();
        
        tarea.AgregarRecurso(recurso, 2);
        proyecto.Tareas.Add(tarea);

        const int nuevaCantidad = 5;
        
        proyecto.ModificarCantidadRecursoDeTarea(adminSistemas, tarea, recurso, nuevaCantidad);
        
        Assert.AreEqual(nuevaCantidad, tarea.UsoTotalDeRecurso(recurso));
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ModificarCantidadRecursoDeTareaNoEnProyecto()
    {
        var adminProyecto = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        Proyecto proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, adminProyecto);
        Tarea tarea = new Tarea("T", "", 20);
        Recurso recurso = new Recurso();
        
        proyecto.Tareas.Add(tarea);

        var nuevaCantidad = 5;
        
        proyecto.ModificarCantidadRecursoDeTarea(adminProyecto, tarea, recurso, nuevaCantidad);
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ModificarCantidadRecursoDeTareaDeRecursoNoEnTarea()
    {
        var adminProyecto = new Usuario("Juan", "Pérez", "juan@mail.com", new DateTime(2000, 1, 1), "Abcd1234*");
        Proyecto proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today, adminProyecto);
        Tarea tarea = new Tarea("T", "", 20);
        Recurso recurso = new Recurso();
        
        tarea.AgregarRecurso(recurso, 2);

        var nuevaCantidad = 5;
        
        proyecto.ModificarCantidadRecursoDeTarea(adminProyecto, tarea, recurso, nuevaCantidad);
    }
    
    [TestMethod]
    public void CaminoCriticoConMasDeUnCaminoCriticoPosibleConTareasEnComun()
    {
        var a = new Tarea("A", "", 20);
        var b = new Tarea("B", "", 30);
        var c = new Tarea("C", "", 30);
        
        var a_b = new Sucesor();
        a_b.Tarea = b;
        a.Sucesores.Add(a_b);
        
        var a_c = new Sucesor();
        a_c.Tarea = c;
        a.Sucesores.Add(a_c);
        
        var p = new Proyecto();
        p.Tareas.Add(a);
        p.Tareas.Add(c);
        p.Tareas.Add(b);

        var posiblesResultados = new List<List<Tarea>>
        {
            new List<Tarea>() { a, b },
            new List<Tarea>() { a, c },
        };
        
        Assert.IsTrue(posiblesResultados.Any(caminoCritico => caminoCritico.SequenceEqual(p.CaminoCritico())));
    }

    [TestMethod]
    public void CaminoCriticoConDependenciaSS()
    {
        var a = new Tarea("A", "", 20);
        var b = new Tarea("B", "", 30);
        var c = new Tarea("C", "", 30);
        var d = new Tarea("D", "", 20);
        
        var a_b = new Sucesor();
        a_b.Tarea = b;
        a.Sucesores.Add(a_b);
        
        var b_c = new Sucesor();
        b_c.Tarea = c;
        b.Sucesores.Add(b_c);

        var b_d = new Sucesor();
        b_d.Tarea = d;
        b_d.Tipo = TipoDependencia.InicioAInicio;
        b.Sucesores.Add(b_d);
        
        var p = new Proyecto();
        p.Tareas.Add(a);
        p.Tareas.Add(c);
        p.Tareas.Add(b);
        p.Tareas.Add(d);
        
        // B tiene que empezar junto con D
        Assert.AreEqual(b.ComienzoMasTemprano, d.ComienzoMasTemprano);
        CollectionAssert.AreEqual(new List<Tarea>() { a, b, c }, p.CaminoCritico());
    }

    [TestMethod]
    public void CaminoCriticoConTareasIndependientes()
    {
        var a = new Tarea("A", "", 20);
        var b = new Tarea("B", "", 30);
        var c = new Tarea("C", "", 30);
        
        var p = new Proyecto();
        p.Tareas.Add(a);
        p.Tareas.Add(c);
        p.Tareas.Add(b);

        var posiblesValores = new List<List<Tarea>>
        {
            new() { b },
            new() { c }
        };
        
        Assert.IsTrue(posiblesValores.Any(caminoCritico => caminoCritico.SequenceEqual(p.CaminoCritico())));
    }

    [TestMethod]
    public void CaminoCriticoConTareasCompletadas()
    {
        var a = new Tarea("A", "", 20);
        var b = new Tarea("B", "", 30);
        var c = new Tarea("C", "", 30);
        
        var a_b = new Sucesor();
        a_b.Tarea = b;
        a.Sucesores.Add(a_b);
        
        var b_c = new Sucesor();
        b_c.Tarea = c;
        b.Sucesores.Add(b_c);
        
        var p = new Proyecto();
        p.Tareas.Add(a);
        p.Tareas.Add(c);
        p.Tareas.Add(b);
        
        a.CompletarTarea();
        
        CollectionAssert.AreEqual(new List<Tarea>() { b, c }, p.CaminoCritico());
        Assert.AreEqual(0, b.ComienzoMasTemprano);
    }
    
    [TestMethod]
    public void CaminoCriticoConTareasCriticasSinSucesores()
    {
        var a = new Tarea("A", "", 1);
        var b = new Tarea("B", "", 3);
        var p = new Proyecto();
        var admin = new Usuario { EsAdminSistema = true };
        p.AgregarTarea(a, admin);
        p.AgregarTarea(b, admin);

        var a_b = new Dependencia()
        {
            Tarea = a,
            Tipo = TipoDependencia.InicioAInicio,
        };
        b.AgregarDependencia(a_b);
        
        Console.WriteLine(a.ComienzoMasTemprano);
        Console.WriteLine(b.FinMasTardio);
        
        CollectionAssert.AreEqual(new List<Tarea> { a, b }, p.CaminoCritico());
    }

    [TestMethod]
    public void CaminoCriticoConDependenciasQueNoAfectanRutaCritica()
    {
        var t1 = new Tarea("A", "", 3);
        var t2 = new Tarea("B", "", 1);

        var p = new Proyecto();
        var admin = new Usuario { EsAdminSistema = true};
        p.AgregarTarea(t1, admin);
        p.AgregarTarea(t2,admin);

        var dep = new Dependencia
        {
            Tarea = t1,
            Tipo = TipoDependencia.InicioAInicio
        };
        t2.AgregarDependencia(dep);

        CollectionAssert.AreEqual(new List<Tarea> { t1 }, p.CaminoCritico());

    }

    [TestMethod]
    public void CaminoCriticoConTareasQueEmpiezanMasTarde()
    {
        var t1 = new Tarea("A", "", DateTime.Today.AddDays(1), 3);
        var p = new Proyecto();
        var admin = new Usuario { EsAdminSistema = true };
        p.AgregarTarea(t1, admin);
        p.CaminoCritico();
        Assert.AreEqual(24, t1.ComienzoMasTemprano);
    }

    [TestMethod]
    public void CaminoCriticoConTareasSucesorasQueEmpiezanMasTarde()
    {
        var t1 = new Tarea("A", "", 3);
        var t2 = new Tarea("B", "", DateTime.Today.AddDays(1), 5);
        
        var p = new Proyecto();
        var admin = new Usuario { EsAdminSistema = true };
        p.AgregarTarea(t1, admin);
        p.AgregarTarea(t2, admin);

        var dep = new Dependencia
        {
            Tarea = t1,
        };
        t2.AgregarDependencia(dep);
        p.CaminoCritico();
        Assert.AreEqual(24, t2.ComienzoMasTemprano);
    }

    [TestMethod]
    public void CaminoCriticoConVariasTareasQueEmpiezanMasTarde()
    {
        var t1 = new Tarea("A", "", DateTime.Today.AddDays(1),3);
        var t2 = new Tarea("B", "", DateTime.Today.AddDays(2), 5);
        
        var p = new Proyecto();
        var admin = new Usuario { EsAdminSistema = true };
        p.AgregarTarea(t1, admin);
        p.AgregarTarea(t2, admin);

        var dep = new Dependencia
        {
            Tarea = t1,
        };
        t2.AgregarDependencia(dep);
        Assert.AreEqual(24, t1.ComienzoMasTemprano);
        Assert.AreEqual(48, t2.ComienzoMasTemprano);
    }

    [TestMethod]
    public void CaminoCriticoConTareaPredecesoraQueSeAtrasa()
    {
        var t1 = new Tarea("A", "", DateTime.Today.AddDays(1), 3);
        var t2 = new Tarea("B", "", 5);
        var p = new Proyecto();
        var admin = new Usuario { EsAdminSistema = true };
        p.AgregarTarea(t1, admin);
        p.AgregarTarea(t2, admin);

        var dep = new Dependencia
        {
            Tarea = t1,
        };
        t2.AgregarDependencia(dep);
        p.CaminoCritico();
        Assert.AreEqual(24, t1.ComienzoMasTemprano);
        Assert.AreEqual(27, t2.ComienzoMasTemprano);
        Assert.AreEqual(0, t1.Holgura);
        Assert.AreEqual(0, t2.Holgura);
    }
    
    [TestMethod]
    public void Tarea_IdsSonUnicos()
    {
        Proyecto proyecto = new Proyecto();
        for (int i = 0; i < 7; i++)
        {
            proyecto.Tareas.Add(new Tarea());
        }
        bool hayIguales = false;
        foreach (Tarea tarea in proyecto.Tareas)
        {
            int idTarea = tarea.Id;
            int contador = 0;
            foreach (Tarea tarea2 in proyecto.Tareas)
            {
                int idTarea2 = tarea2.Id;
                if (idTarea == idTarea2)
                {
                    contador++;
                }
            }

            if (contador > 1)
            {
                hayIguales = true;
            }
        }
        Assert.IsFalse(hayIguales);
    }
    
    [TestMethod]
    public void ProyectosConIdDiferenciadosPorUnaUnidad()
    {
        var p1 = new Proyecto();
        var p2 = new Proyecto();
    
        Assert.AreEqual(p1.Id + 1, p2.Id);
    }

    [TestMethod]
    public void AsignarProyectoDeTareaAlAgregarTareaAProyecto()
    {
        Proyecto proyecto = new Proyecto();
        var t = new Tarea();
        var u = new Usuario { EsAdminSistema = true };
        proyecto.AgregarTarea(t, u);
        
        Assert.AreEqual(proyecto, t.Proyecto);
    }

    [TestMethod]
    public void ObtenerDuracionProyectoPorDefectoEn0()
    {
        var p = new Proyecto();
        Assert.AreEqual(0, p.DuracionEnHoras);
    }

    [TestMethod]
    public void LaDuracionEnHorasSeEstablaceAlCalcularRutaCritica()
    {
        var p = new Proyecto();
        var admin = new Usuario { EsAdminSistema = true };
        var t = new Tarea()
        {
            Duracion = 10
        };
        p.AgregarTarea(t, admin);
        p.CaminoCritico();
        Assert.AreEqual(10, p.DuracionEnHoras);
    }

    [TestMethod]
    public void RecalcularRutaCriticaAlAgregarTarea()
    {
        var p = new Proyecto();
        var admin = new Usuario { EsAdminSistema = true };
        var t = new Tarea()
        {
            Duracion = 10
        };
        p.AgregarTarea(t, admin);
        
        Assert.AreEqual(10, p.DuracionEnHoras);
    }

    [TestMethod]
    public void ObtenerTareaPorIdDevuelveCorrecto()
    {
        var p = new Proyecto();
        var t = new Tarea("Limpiar", "Cocina", 2);
        int idTarea = t.Id;
        
        p.AgregarTarea(t, new Usuario("Admin123!") {EsAdminSistema = true});
        Assert.AreEqual(p.ObtenerTareaPorId(idTarea), t);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ObtenerTareaPorIdLanzaExcepcionSiNoExiste()
    {
        var p = new Proyecto();
        p.ObtenerTareaPorId(224);
    }

    [TestMethod]
    public void ObtenerDependenciasParaAsignarDeUnaTareaDevuelveListaVaciaSiNoHayTarea()
    {
        var p = new Proyecto();
        var t = new Tarea("Limpiar", "Cocina", 2);
        var admin = new Usuario { EsAdminSistema = true };
        p.AgregarTarea(t, admin);
        var res = p.TareasDisponiblesParaAsignar(t);
        CollectionAssert.AreEqual(new List<Tarea>(), res);
    }

    [TestMethod]
    public void ObtenerDependenciasParaAsignarDeUnaTareaDevuelveLasDemasTareasSiNoHayDependenciasAsignadas()
    {
        var p = new Proyecto();
        var t1 = new Tarea("Limpiar", "Cocina", 2);
        var t2 = new Tarea("Barrer", "Cocina", 2);
        var admin = new Usuario { EsAdminSistema = true };
        
        p.AgregarTarea(t1, admin);
        p.AgregarTarea(t2, admin);
        
        var res = p.TareasDisponiblesParaAsignar(t1);
        
        CollectionAssert.AreEqual(new List<Tarea> { t2 }, res);
    }

    [TestMethod]
    public void ObtenerDependenciasParaAsignarNoDevuelveDependenciasYaAsignadas()
    {
        var p = new Proyecto();
        var t1 = new Tarea("Limpiar", "Cocina", 2);
        var t2 = new Tarea("Barrer", "Cocina", 2);
        var t3 = new Tarea("Cocinar", "Cocina", 2);
        var admin = new Usuario { EsAdminSistema = true };
        
        p.AgregarTarea(t1, admin);
        p.AgregarTarea(t2, admin);
        p.AgregarTarea(t3, admin);

        var dep = new Dependencia
        {
            Tarea = t2
        };
        t1.AgregarDependencia(dep);

        var res = p.TareasDisponiblesParaAsignar(t1);
        
        CollectionAssert.AreEqual(new List<Tarea> { t3 }, res);
    }
    
    [TestMethod]
    public void ObtenerTareasNoCompletadasDevuelveListaVaciaSiNoHayTarea()
    {
        var proyecto = new Proyecto();
        
        var res = proyecto.TareasNoCompletadas();
        CollectionAssert.AreEqual(new List<Tarea>(), res);
    }
    
    [TestMethod]
    public void ObtenerTareasNoCompletadasDevuelveLasTareasNoCompletadas()
    {
        var proyecto = new Proyecto();
        var tarea1 = new Tarea("Limpiar", "Cocina", 2);
        var tarea2 = new Tarea("Barrer", "Cocina", 2);
        var tarea3 = new Tarea("Cocinar", "Cocina", 2);
        var usuario = new Usuario();
        var admin = new Usuario() { EsAdminSistema = true};

        proyecto.MiembrosDelProyecto.Add(usuario);
        proyecto.Tareas.Add(tarea1);
        proyecto.Tareas.Add(tarea2);
        proyecto.Tareas.Add(tarea3);
        tarea2.CompletarTarea();
        
        var res = proyecto.TareasNoCompletadas();
        
        CollectionAssert.AreEqual(new List<Tarea> { tarea1, tarea3 }, res);
    }
    
    [TestMethod]
    public void ObtenerRecursosUsadosPorProyectoSiNoHayRecursos()
    {
        var proyecto = new Proyecto();
        Assert.AreEqual(0, proyecto.RecursosUsadosPorProyecto().Count);
    }

    [TestMethod]
    public void ObtenerRecursosUsadosPorProyectoSiHayRecursos()
    {
        var recurso = new Recurso();
        var admin = new  Usuario { EsAdminSistema = true };
        var proyecto = new Proyecto();
        var t = new Tarea();
        proyecto.AgregarTarea(t, admin);
        proyecto.AsignarRecursoATarea(admin, t, recurso, 3);
        
        Assert.IsTrue(proyecto.RecursosUsadosPorProyecto().Contains(recurso));
    }
    
    [TestMethod]
    public void ProyectoPuedeTenerLider()
    {
        var proyecto = new Proyecto();
        var lider = new Usuario("Lider123!");
        
        proyecto.Lider = lider;

        Assert.AreEqual(lider, proyecto.Lider);
    }
    
    [TestMethod]
    public void ProyectoPuedeNoTenerLider()
    {
        var proyecto = new Proyecto();

        Assert.IsNull(proyecto.Lider);
    }
}