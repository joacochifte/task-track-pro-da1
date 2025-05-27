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
    public void ExportarProyectosJSONConUnProyectoSinTareas()
    {
        var proyecto = new Proyecto("Proyecto 1", "desc", DateTime.Today);

        var exportador = new ExportadorProyectosJSON();
        var resultado = exportador.Exportar(new List<Proyecto> { proyecto });

        string esperado = @$"
        [
          {{
            ""Nombre"": ""Proyecto 1"",
            ""FechaInicio"": ""01/03/2024"",
            ""Tareas"": []
          }}
        ]
        ".Replace("\r", "");

        Assert.AreEqual(esperado, resultado);
    }

}