namespace Dominio.Test;

[TestClass]
public class PruebasGestorProyectos
{
    [TestMethod]
    public void CrearGestorProyectos()
    {
        GestorProyectos gp = new GestorProyectos();
        Assert.IsInstanceOfType<GestorProyectos>(gp);
    }

    [TestMethod]
    public void ObtenerListaProyectos()
    {
        GestorProyectos gp = new GestorProyectos();
        CollectionAssert.AreEqual(new List<Proyecto>(), gp.ListaProyectos);
    }
    
    [TestMethod]
    public void AgregarProyecto()
    {
        var nombre = "Nombre";
        var descripcion = "descripción";
        var fechaInicio = DateTime.Today;
        
        GestorProyectos gp = new GestorProyectos();
        gp.AgregarProyecto(nombre, descripcion, fechaInicio);
        
        Assert.IsTrue(gp.ListaProyectos.Any(p => p.Nombre == nombre && p.Descripcion == descripcion && p.FechaInicio == fechaInicio));
    }
    
    [TestMethod]
    public void EliminarProyecto()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;

        GestorProyectos gp = new GestorProyectos();
        Proyecto p = new Proyecto(nombre, descripcion, fechaInicio);
        gp.ListaProyectos.Add(p);
        
        gp.EliminarProyecto(p);
        
        CollectionAssert.DoesNotContain(gp.ListaProyectos, p);
    }

    [TestMethod]
    public void ModificarFechaInicio()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;
        var fechaMañana = DateTime.Today.AddDays(1);

        GestorProyectos gp = new GestorProyectos();
        Proyecto p = new Proyecto(nombre, descripcion, fechaInicio);
        gp.ListaProyectos.Add(p);
        
        gp.ModificarFechaInicio(p, fechaMañana);
        
        Assert.AreEqual(fechaMañana, p.FechaInicio);
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ModificarFechaInicioDeProyectoNoEnLista()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;
        var fechaMañana = DateTime.Today.AddDays(1);

        GestorProyectos gp = new GestorProyectos();
        Proyecto p = new Proyecto(nombre, descripcion, fechaInicio);
        
        gp.ModificarFechaInicio(p, fechaMañana);
    }
    
    [TestMethod]
    public void ModificarDescripcion()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;
        var nuevaDescripcion = "Descripción 2";

        GestorProyectos gp = new GestorProyectos();
        Proyecto p = new Proyecto(nombre, descripcion, fechaInicio);
        gp.ListaProyectos.Add(p);
        
        gp.ModificarDescripcion(p, nuevaDescripcion);
        
        Assert.AreEqual(nuevaDescripcion, p.Descripcion);
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ModificarDescripcionDeProyectoNoEnLista()
    {
        var nombre = "Nombre";
        var descripcion = "Descripción";
        var fechaInicio = DateTime.Today;
        var nuevaDescripcion = "Descripción 2";

        GestorProyectos gp = new GestorProyectos();
        Proyecto p = new Proyecto(nombre, descripcion, fechaInicio);
        
        gp.ModificarDescripcion(p, nuevaDescripcion);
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
}