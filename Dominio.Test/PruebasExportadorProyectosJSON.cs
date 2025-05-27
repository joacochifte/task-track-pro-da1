namespace Dominio.Test;

[TestClass]
public class PruebasExportadorProyectosJSON 
{
    [TestMethod]
    public void ExportarProyectosJSONListaVacia()
    {
        var exportador = new ExportadorProyectosJSON();
        var resultado = exportador.Exportar(new List<Proyecto>());

        string esperado = "[]";
        Assert.AreEqual(esperado, resultado);
    }
    
    [TestMethod]
    public void ExportarProyectosJSONListaVacia()
    {
        var exportador = new ExportadorProyectosJSON();
        var resultado = exportador.Exportar(new List<Proyecto>());

        string esperado = "[]";
        Assert.AreEqual(esperado, resultado);
    }
}