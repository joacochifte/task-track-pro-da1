using System.Text.Json;
using Gestores.Exportadores;
using Dominio;

namespace Gestores.Test;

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
    
    [TestMethod]
    public void ExportarProyectosJSON_ProyectoConTareasSinRecursos()
    {
        var hoy = DateTime.Today;
        var proyecto = new Proyecto("Proyecto Tareas", "desc", hoy);
        
        var tarea1 = new Tarea("Tarea B", "sdsd", DateTime.Today, 2);
        tarea1.FechaInicio = hoy;
        
        var tarea2 = new Tarea("Tarea A", "sdsd", DateTime.Today, 3);
        tarea1.FechaInicio = hoy;;

        proyecto.AgregarTarea(tarea1, new Usuario() {EsAdminSistema = true});
        proyecto.AgregarTarea(tarea2, new Usuario() {EsAdminSistema = true});

        var exportador = new ExportadorProyectosJSON();

        var resultado = exportador.Exportar(new List<Proyecto> { proyecto });

        var caminoCritico = proyecto.CaminoCritico();

        var esperado = JsonSerializer.Serialize(new[]
        {
            new
            {
                Nombre = "Proyecto Tareas",
                FechaInicio = hoy.ToString("dd/MM/yyyy"),
                Tareas = new[]
                {
                    new
                    {
                        Titulo = "Tarea B",
                        FechaInicio = hoy.ToString("dd/MM/yyyy"),
                        Duracion = 2,
                        EnCaminoCritico = caminoCritico.Contains(tarea1) ? "S" : "N",
                        Recursos = Array.Empty<object>()
                    },
                    new
                    {
                        Titulo = "Tarea A",
                        FechaInicio = hoy.ToString("dd/MM/yyyy"),
                        Duracion = 3,
                        EnCaminoCritico = caminoCritico.Contains(tarea2) ? "S" : "N",
                        Recursos = Array.Empty<object>()
                    }
                }
            }
        }, new JsonSerializerOptions { WriteIndented = true });

        Assert.AreEqual(esperado.Replace("\r", "").Trim(), resultado.Replace("\r", "").Trim());
    }

    [TestMethod]
    public void ExportarProyectosJSON_ProyectoConTareasConRecursos()
    {
        var hoy = DateTime.Today;
        var proyecto = new Proyecto("Proyecto Recursos", "desc", hoy);

        var tarea = new Tarea("Tarea 1", "desc", hoy, 5);
        
        var recurso1 = new Recurso();
        recurso1.Nombre = "Recurso 1";
        recurso1.Tipo = "Programador";
        recurso1.CantidadDisponible = 3;
        
        var recurso2 = new Recurso();
        recurso2.Nombre = "Recurso 2";
        recurso2.Tipo = "Abogado";
        recurso2.CantidadDisponible = 2;
        
        tarea.AgregarRecurso(recurso1, 2);
        tarea.AgregarRecurso(recurso2, 1);

        proyecto.AgregarTarea(tarea, new Usuario() { EsAdminSistema = true });

        var exportador = new ExportadorProyectosJSON();
        var resultado = exportador.Exportar(new List<Proyecto> { proyecto });

        var caminoCritico = proyecto.CaminoCritico();

        var esperado = JsonSerializer.Serialize(new[]
        {
            new
            {
                Nombre = "Proyecto Recursos",
                FechaInicio = hoy.ToString("dd/MM/yyyy"),
                Tareas = new[]
                {
                    new
                    {
                        Titulo = "Tarea 1",
                        FechaInicio = hoy.ToString("dd/MM/yyyy"),
                        Duracion = 5,
                        EnCaminoCritico = caminoCritico.Contains(tarea) ? "S" : "N",
                        Recursos = new[]
                        {
                            new { Nombre = "Recurso 1", Cantidad = 2 },
                            new { Nombre = "Recurso 2", Cantidad = 1 }
                        }
                    }
                }
            }
        }, new JsonSerializerOptions { WriteIndented = true });

        Assert.AreEqual(esperado.Replace("\r", "").Trim(), resultado.Replace("\r", "").Trim());
    }
    
    [TestMethod]
    public void ExportarProyectosJSON_DosProyectosConTareasYRecursos()
    {
        var hoy = DateTime.Today;
        var mañana = hoy.AddDays(1);
        
        // Proyecto viejo
        var proyecto1 = new Proyecto("Proyecto A", "desc", hoy);
        var tarea1 = new Tarea("Tarea Uno", "desc", hoy, 2);
        var recurso1 = new Recurso();
        recurso1.Nombre = "Recurso 1";
        recurso1.Tipo = "Programador";
        recurso1.CantidadDisponible = 3;
        tarea1.AgregarRecurso(recurso1, 1);
        proyecto1.AgregarTarea(tarea1, new Usuario() { EsAdminSistema = true });

        // Proyecto nuevo
        var proyecto2 = new Proyecto("Proyecto B", "desc", mañana);
        var tarea2 = new Tarea("Tarea Dos", "desc", mañana, 3);
        var recurso2 = new Recurso();
        recurso2.Nombre = "Recurso 2";
        recurso2.Tipo = "Abogado";
        recurso2.CantidadDisponible = 2;
        tarea2.AgregarRecurso(recurso2, 2);
        proyecto2.AgregarTarea(tarea2, new Usuario() { EsAdminSistema = true });

        var exportador = new ExportadorProyectosJSON();
        var resultado = exportador.Exportar(new List<Proyecto> { proyecto2, proyecto1 });

        var camino1 = proyecto1.CaminoCritico();
        var camino2 = proyecto2.CaminoCritico();

        var esperado = JsonSerializer.Serialize(new[]
        {
            new
            {
                Nombre = "Proyecto A",
                FechaInicio = hoy.ToString("dd/MM/yyyy"),
                Tareas = new[]
                {
                    new
                    {
                        Titulo = "Tarea Uno",
                        FechaInicio = hoy.ToString("dd/MM/yyyy"),
                        Duracion = 2,
                        EnCaminoCritico = proyecto1.CaminoCritico().Contains(tarea1) ? "S" : "N",
                        Recursos = new[]
                        {
                            new { Nombre = "Recurso 1", Cantidad = 1 }
                        }
                    }
                }
            },
            new
            {
                Nombre = "Proyecto B",
                FechaInicio = mañana.ToString("dd/MM/yyyy"),
                Tareas = new[]
                {
                    new
                    {
                        Titulo = "Tarea Dos",
                        FechaInicio = mañana.ToString("dd/MM/yyyy"),
                        Duracion = 3,
                        EnCaminoCritico = proyecto2.CaminoCritico().Contains(tarea2) ? "S" : "N",
                        Recursos = new[]
                        {
                            new { Nombre = "Recurso 2", Cantidad = 2 }
                        }
                    }
                }
            }
        }, new JsonSerializerOptions { WriteIndented = true });
        
        Assert.AreEqual(esperado.Replace("\r", "").Trim(), resultado.Replace("\r", "").Trim());
    }

}