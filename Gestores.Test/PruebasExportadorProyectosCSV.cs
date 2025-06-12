using Gestores.Exportadores;
using Dominio;

namespace Gestores.Test;

[TestClass]
public class PruebasExportadorProyectosCSV
{
    [TestMethod]
    public void ExportarProyectosCSVListaVaciaRetornaStringVacio()
    {
        var exportador = new ExportadorProyectosCSV();
        var resultado = exportador.Exportar(new List<Proyecto>());

        Assert.AreEqual("", resultado);
    }
    
    [TestMethod]
    public void ExportarProyectosCSVConProyectosTareasYRecursos()
    {
        var proyecto = new Proyecto("Proyecto 1", "Es un buen proyecto", DateTime.Today);
        var tarea = new Tarea("Tarea uno", "desc", DateTime.Today, 3);
        var recurso = new Recurso();
        var admin = new Usuario { EsAdminSistema = true };
    
        recurso.Nombre = "Recurso 1";
        recurso.Descripcion = "Es un buen recurso";
        recurso.CantidadDisponible = 2;
    
        proyecto.AgregarTarea(tarea, admin);
        proyecto.AsignarRecursoATarea(admin, tarea, recurso, 1);

        var exportador = new ExportadorProyectosCSV();
        var resultado = exportador.Exportar(new List<Proyecto> { proyecto });

        string esperado = $"""
                           Proyecto 1,{DateTime.Today:dd/MM/yyyy}
                           Tarea uno,{DateTime.Today:dd/MM/yyyy},S
                           1 Recurso 1
                           """.Replace("\r", ""); // Para compatibilidad con diferentes SO

        Assert.AreEqual(esperado, resultado);
    }
    
    [TestMethod]
    public void ExportarProyectosCSVConVariosProyectosTareasYRecursos()
    {
        // Proyecto 1
        var proyecto = new Proyecto("Proyecto 1", "Es un buen proyecto", DateTime.Today);
        var tarea = new Tarea("Tarea uno", "desc", DateTime.Today, 3);
        var recurso = new Recurso();
        var recurso2 = new Recurso();
        var tarea2 = new Tarea("Aarea dos", "desc", DateTime.Today.AddDays(1), 1);
        var recurso3 = new Recurso();
        
        // Proyecto 2
        var proyecto2 = new Proyecto("Proyecto 2", "Es un buen proyecto", DateTime.Today.AddDays(1));
        var tarea3 = new Tarea("Tarea uno", "desc", DateTime.Today, 3);
        var recurso4 = new Recurso();
        var tarea4 = new Tarea("Aarea dos", "desc", DateTime.Today.AddDays(1), 1);
        var recurso5 = new Recurso();
        
        var admin = new Usuario { EsAdminSistema = true };
    
        // Asignaciones proyecto 1
        recurso.Nombre = "Recurso 1";
        recurso.Descripcion = "Es un buen recurso";
        recurso.CantidadDisponible = 2;
        recurso2.Nombre = "Recurso 2";
        recurso2.Descripcion = "Es un buen recurso";
        recurso2.CantidadDisponible = 2;
        recurso3.Nombre = "Recurso 3";
        recurso3.Descripcion = "Es un buen recurso";
        recurso3.CantidadDisponible = 3;
        
        proyecto.AgregarTarea(tarea, admin);
        proyecto.AgregarTarea(tarea2, admin);
        proyecto.AsignarRecursoATarea(admin, tarea, recurso, 2);
        proyecto.AsignarRecursoATarea(admin, tarea, recurso2, 1);
        proyecto.AsignarRecursoATarea(admin, tarea, recurso3, 3);
        
        // Asignaciones proyecto 2
        recurso4.Nombre = "Recurso 4";
        recurso4.Descripcion = "Es un buen recurso";
        recurso4.CantidadDisponible = 4;
        recurso5.Nombre = "Recurso 5";
        recurso5.Descripcion = "Es un buen recurso";
        recurso5.CantidadDisponible = 5;
        
        proyecto2.AgregarTarea(tarea3, admin);
        proyecto2.AgregarTarea(tarea4, admin);
        proyecto2.AsignarRecursoATarea(admin, tarea3, recurso5, 2);
        proyecto2.AsignarRecursoATarea(admin, tarea3, recurso4, 1);
      

        var exportador = new ExportadorProyectosCSV();
        var resultado = exportador.Exportar(new List<Proyecto> { proyecto, proyecto2 });

        
        var esCriticaTarea1 = proyecto.CaminoCritico().Contains(tarea) ? "S" : "N";
        var esCriticaTarea2 = proyecto.CaminoCritico().Contains(tarea2) ? "S" : "N";
        var esCriticaTarea3 = proyecto2.CaminoCritico().Contains(tarea3) ? "S" : "N";
        var esCriticaTarea4 = proyecto2.CaminoCritico().Contains(tarea4) ? "S" : "N";
        
        string esperado = $"""
                           Proyecto 1,{DateTime.Today:dd/MM/yyyy}
                           Tarea uno,{DateTime.Today:dd/MM/yyyy},{esCriticaTarea1}
                           2 Recurso 1
                           1 Recurso 2
                           3 Recurso 3
                           Aarea dos,{DateTime.Today.AddDays(1):dd/MM/yyyy},{esCriticaTarea2}
                           Proyecto 2,{DateTime.Today.AddDays(1):dd/MM/yyyy}
                           Tarea uno,{DateTime.Today:dd/MM/yyyy},{esCriticaTarea3}
                           2 Recurso 5
                           1 Recurso 4
                           Aarea dos,{DateTime.Today.AddDays(1):dd/MM/yyyy},{esCriticaTarea4}
                           """.Replace("\r", "");


        Assert.AreEqual(esperado, resultado);
    }
}