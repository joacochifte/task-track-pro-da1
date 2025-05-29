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
    
    [TestMethod]
    public void ExportarProyectosJSON_DosProyectosSinTareas_OrdenadosPorFecha()
    {
        var fecha1 = DateTime.Today;
        var fecha2 = DateTime.Today.AddDays(1);
        var proyectoViejo = new Proyecto("Proyecto Viejo", "desc", fecha1);
        var proyectoNuevo = new Proyecto("Proyecto Nuevo", "desc", fecha2);

        var exportador = new ExportadorProyectosJSON();
        
        var resultado = exportador.Exportar(new List<Proyecto> { proyectoNuevo, proyectoViejo });

        var esperado = JsonSerializer.Serialize(new[]
        {
            new
            {
                Nombre = "Proyecto Viejo",
                FechaInicio = fecha1.ToString("dd/MM/yyyy"),
                Tareas = Array.Empty<object>()
            },
            new
            {
                Nombre = "Proyecto Nuevo",
                FechaInicio = fecha2.ToString("dd/MM/yyyy"),
                Tareas = Array.Empty<object>()
            }
        }, new JsonSerializerOptions { WriteIndented = true });

        Assert.AreEqual(esperado.Replace("\r", "").Trim(), resultado.Replace("\r", "").Trim());
    }

}