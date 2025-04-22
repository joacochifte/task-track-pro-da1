namespace Dominio.Test;

[TestClass]
public class PruebasGestorProyectos
{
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
        CollectionAssert.AreEqual(new List<Proyecto>(), gestorProyecto.ListaProyectos);
    }
    
    [TestMethod]
    public void AgregarProyecto()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        
        GestorProyectos gestorProyecto = new GestorProyectos();
        gestorProyecto.AgregarProyecto(nombre, descripcion, fechaInicio);
        
        Assert.IsTrue(gestorProyecto.ListaProyectos.Any(proyecto => proyecto.Nombre == nombre && proyecto.Descripcion == descripcion && proyecto.FechaInicio == fechaInicio));
    }
    
    [TestMethod]
    public void EliminarProyecto()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;

        GestorProyectos gestorProyecto = new GestorProyectos();
        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio);
        gestorProyecto.ListaProyectos.Add(proyecto);
        
        gestorProyecto.EliminarProyecto(proyecto);
        
        CollectionAssert.DoesNotContain(gestorProyecto.ListaProyectos, proyecto);
    }

    [TestMethod]
    public void ModificarFechaInicio()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;
        var fechaMañana = DateTime.Today.AddDays(1);

        GestorProyectos gestorProyecto = new GestorProyectos();
        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio);
        gestorProyecto.ListaProyectos.Add(proyecto);
        
        gestorProyecto.ModificarFechaInicio(proyecto, fechaMañana);
        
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
        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio);
        
        gestorProyecto.ModificarFechaInicio(proyecto, fechaMañana);
    }
    
    [TestMethod]
    public void ModificarDescripcion()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;
        var nuevaDescripcion = "Descripción 2";

        GestorProyectos gestorProyecto = new GestorProyectos();
        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio);
        gestorProyecto.ListaProyectos.Add(proyecto);
        
        gestorProyecto.ModificarDescripcion(proyecto, nuevaDescripcion);
        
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
        Proyecto proyecto = new Proyecto(nombre, descripcion, fechaInicio);
        
        gestorProyecto.ModificarDescripcion(proyecto, nuevaDescripcion);
    }
    
    [TestMethod]
    public void AsignarUsuarioAProyecto()
    {
        var gestorProyectos = new GestorProyectos();
        var usuario = new Usuario("Juan", "Pérez", "juan@mail.com", DateTime.Today, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today);
        var rol = Rol.MiembroProyecto;

        gestorProyectos.AsignarUsuarioAProyecto(usuario, proyecto, rol);

        Assert.AreEqual(1, proyecto.ListaAsignaciones.Count);
    }
    
    [TestMethod]
    public void AsignarUsuarioAProyectoAgregaAsignacionEnUsuario()
    {
        var gestorProyectos = new GestorProyectos();
        var usuario = new Usuario("Juan", "Pérez", "juan@mail.com", DateTime.Today, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today);
        var rol = Rol.MiembroProyecto;

        gestorProyectos.AsignarUsuarioAProyecto(usuario, proyecto, rol);

        Assert.AreEqual(1, usuario.ListaAsignaciones.Count);
    }
    
    [TestMethod]
    public void AsignacionTieneUsuarioProyectoYRolCorrecto()
    {
        var gestorProyectos = new GestorProyectos();
        var usuario = new Usuario("Juan", "Pérez", "juan@mail.com", DateTime.Today, "Abcd1234*");
        var proyecto = new Proyecto("Proyecto", "Descripción", DateTime.Today);
        var rol = Rol.MiembroProyecto;

        gestorProyectos.AsignarUsuarioAProyecto(usuario, proyecto, rol);

        var asignacionDeUsuario = usuario.ListaAsignaciones.First();
        var asignacionDeProyecto = proyecto.ListaAsignaciones.First();
        Assert.IsTrue(asignacionDeUsuario.Usuario == usuario && asignacionDeProyecto.Usuario == usuario && asignacionDeUsuario.Proyecto == proyecto && asignacionDeProyecto.Proyecto == proyecto && asignacionDeUsuario.Rol == rol && asignacionDeProyecto.Rol == rol);
    }
}