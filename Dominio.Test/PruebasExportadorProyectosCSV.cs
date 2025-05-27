using Dominio;

namespace Dominio.Test;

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
}