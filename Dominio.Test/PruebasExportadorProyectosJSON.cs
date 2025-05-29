using System.Text.Json;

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

        var esperado = JsonSerializer.Serialize(new[]
        {
            new
            {
                Nombre = "Proyecto 1",
                FechaInicio = DateTime.Today.ToString("dd/MM/yyyy"),
                Tareas = Array.Empty<object>()
            }
        }, new JsonSerializerOptions { WriteIndented = true });

        Assert.AreEqual(
            esperado.Replace("\r", "").Trim(),
            resultado.Replace("\r", "").Trim()
        );
    }

}