namespace Aplicacion.Test;

[TestClass]
public class PruebasRecursoDTO
{
    [TestMethod]
    public void CrearRecursoDTO()
    {
        RecursoDTO recurso = new RecursoDTO();
        Assert.IsInstanceOfType<RecursoDTO>(recurso);
    }
    
    [TestMethod]
    public void AsignarNombre()
    {
        RecursoDTO recurso = new RecursoDTO();
        recurso.Nombre = "Nombre";
        Assert.AreEqual(recurso.Nombre, "Nombre");
    }
    
    [TestMethod]
    public void AsignarId()
    {
        RecursoDTO recurso = new RecursoDTO();
        recurso.Id = 1;
        Assert.AreEqual(recurso.Id, 1);
    }
    
    [TestMethod]
    public void AsignarTipo()
    {
        RecursoDTO recurso = new RecursoDTO();
        recurso.Tipo = "Tipo";
        Assert.AreEqual(recurso.Tipo, "Tipo");
    }
    
    [TestMethod]
    public void AsignarDescripcion()
    {
        RecursoDTO recurso = new RecursoDTO();
        recurso.Descripcion = "Descripcion";
        Assert.AreEqual(recurso.Descripcion, "Descripcion");
    }
    
    [TestMethod]
    public void AsignarProyecto()
    {
        RecursoDTO recurso = new RecursoDTO();
        ProyectoResumenDTO proyecto = new ProyectoResumenDTO();
        recurso.Proyecto = proyecto;
        Assert.AreEqual(recurso.Proyecto, proyecto);
    }
}