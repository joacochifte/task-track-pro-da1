using Dominio;
using Dominio.Enums;

namespace Dominio.Test;

[TestClass]
public class PruebasTarea
{
    [TestMethod]
    public void CrearTarea()
    {
        Tarea t = new Tarea();
        Assert.IsInstanceOfType(t, typeof(Tarea));
    }

    [TestMethod]
    public void AsignarTituloTarea()
    {
        Tarea t = new Tarea();
        t.Titulo = "Tarea 1";
        Assert.AreEqual(t.Titulo, "Tarea 1");
    }
    
    [TestMethod]
    public void AsignarDescripcionTarea()
    {
        Tarea t = new Tarea();
        t.Descripcion = "Se debe de utilizar unicamente el color rojo";
        Assert.AreEqual(t.Descripcion, "Se debe de utilizar unicamente el color rojo");
    }
    
    [TestMethod]
    public void AsignarFechaInicioTarea()
    {
        Tarea t = new Tarea();
        DateTime fecha = DateTime.Today;
        t.FechaInicio = fecha;
        Assert.AreEqual(t.FechaInicio,  fecha);
    }
    
    [TestMethod]
    public void AsignarDuracionTarea()
    {
        Tarea t = new Tarea();
        t.Duracion = 99 ;
        Assert.AreEqual(t.Duracion,  99);
    }
    
    [TestMethod]
    public void AsignarHolguraTarea()
    {
        Tarea t = new Tarea();
        t.Holgura = 0 ;
        Assert.AreEqual(t.Holgura,  0);
    }
    
    [TestMethod]
    public void AsignarRecursoTarea()
    {
        Tarea t = new Tarea();
        Recurso r = new Recurso();
        r.Nombre = "Empleado 1";

        t.AgregarRecurso(r, 2);
        
        Assert.AreEqual(1, t.Recursos.Count);
        Assert.IsTrue(t.RecursoPerteneceATarea(r));
        Assert.AreEqual(2, t.UsoTotalDeRecurso(r));
    }
    
    [TestMethod]
    public void DesasignarRecurso()
    {
        Tarea tarea = new Tarea();
        Recurso recurso1 = new Recurso() { Nombre = "NombreRecurso1", Tipo = "Tipo" };
        Recurso recurso2 = new Recurso() { Nombre = "NombreRecurso2", Tipo = "Tipo" };
        

        tarea.AgregarRecurso(recurso1, 2);
        tarea.AgregarRecurso(recurso2, 2);

        tarea.DesasignarRecurso(recurso2);
        
        Assert.IsTrue(tarea.RecursoPerteneceATarea(recurso1) && !tarea.RecursoPerteneceATarea(recurso2));

    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void DesasignarRecursoTiraErrorSiRecursoNoEnLista()
    {
        Tarea tarea = new Tarea();
        Recurso recurso1 = new Recurso() { Nombre = "NombreRecurso1", Tipo = "Tipo" };

        tarea.DesasignarRecurso(recurso1);
    }
    
    [TestMethod]
    public void AsignarSucesorTarea()
    {
        Tarea t = new Tarea();
        Sucesor d = new Sucesor();
        t.AgregarSucesor(d);
        
        Assert.AreEqual(1, t.Sucesores.Count);
        Assert.AreSame(d, t.Sucesores[0]);
    }

    [TestMethod]
    public void EstablecerECompletadoTarea()
    {
        Tarea t = new Tarea();
        t.CompletarTarea();
        
        Assert.AreEqual(t.Estado, EstadoTarea.Completado);
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void NoSePuedeCompletarTareaBloqueada()
    {
        Tarea tarea = new Tarea();
        tarea.BloquearTarea();
        tarea.CompletarTarea();
    }

    [TestMethod]
    public void BloquearTarea()
    {
        Tarea t = new Tarea();
        t.BloquearTarea();
    }
    
    [TestMethod]
    public void ObtenerUsuariosAsignados()
    {
        Tarea tarea = new Tarea();
        CollectionAssert.AreEqual(new List<Usuario>(), tarea.UsuariosAsignados);
    }

    [TestMethod]
    public void CrearTareaConTodosLosParam()
    {
        Tarea t = new Tarea("Limpiar", "Hay que limpiar la cocina", new DateTime(2025,9,9), 5);
        Assert.AreEqual(t.Titulo, "Limpiar");
        Assert.AreEqual(t.Descripcion, "Hay que limpiar la cocina");
        Assert.AreEqual(t.FechaInicio, new DateTime(2025, 9, 9));
        Assert.AreEqual(t.Duracion, 5);
    }
    
    [TestMethod]
    public void CrearTareaConTodosLosParamMenosDuracion()
    {
        Tarea t = new Tarea("Limpiar", "Hay que limpiar la cocina", 5);
        Assert.AreEqual(t.Titulo, "Limpiar");
        Assert.AreEqual(t.Descripcion, "Hay que limpiar la cocina");
        Assert.AreEqual(t.Duracion, 5);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NoAgregarRecursoVacio()
    {
        Tarea t = new Tarea();
        t.AgregarRecurso(null, 1);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NoCrearTareaConDuracionNegativa()
    {
        Tarea t = new Tarea();
        t.Duracion = -1;
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NoAsignarHolguraNegativa()
    {
        Tarea t = new Tarea();
        t.Holgura = -1;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TituloNoPuedeSerVacio()
    {
        Tarea t = new Tarea();
        t.Titulo = "";
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void TareaNoPuedeSerBloqueadaSiEstaCompletada()
    {
        Tarea t = new Tarea();
        t.CompletarTarea();
        t.BloquearTarea();
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void NoAgregarSucesorVacio()
    {
        Tarea t = new Tarea();
        t.AgregarSucesor(null);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TituloNoPuedeSerNull()
    {
        Tarea t = new Tarea();
        t.Titulo = null;
    }

    [TestMethod]
    public void MarcarTareaPendienteSiEstaBloqueada()
    {
        Tarea t = new Tarea();
        t.BloquearTarea();
        t.EstablecerTareaPendiente();
        Assert.AreEqual(t.Estado, EstadoTarea.Pendiente);
    }

    [TestMethod]
    public void NoAgregarSucesoresConMismaTarea()
    {
        Tarea t = new Tarea();
        Tarea aux = new Tarea();
        
        Sucesor d1 = new Sucesor();
        Sucesor d2 = new Sucesor();
        d1.Tarea = aux;
        d2.Tarea = aux;
        
        t.AgregarSucesor(d1);
        t.AgregarSucesor(d2);

        Assert.AreEqual(1, t.Sucesores.Count);
    }

    [TestMethod]
    public void AsignarFechaCompletada()
    {
        Tarea t = new Tarea();
        t.FechaCompletada = DateTime.Today;
        Assert.AreEqual(t.FechaCompletada, DateTime.Today);
    }

    [TestMethod]
    public void SeAsignaLaFechaDeHoyCuandoCompletoTarea()
    {
        Tarea t = new Tarea();
        t.CompletarTarea();
        Assert.AreEqual(t.FechaCompletada, DateTime.Today);
    }

    [TestMethod]
    public void ObtenerComienzoMasTemprano()
    {
        Tarea t = new Tarea();
        Assert.AreEqual(-1, t.ComienzoMasTemprano);
    }

    [TestMethod]
    public void EstablecerComienzoMasTemprano()
    {
        Tarea t = new Tarea();
        t.ComienzoMasTemprano = 100;
        Assert.AreEqual(100, t.ComienzoMasTemprano);
    }

    [TestMethod]
    public void ObtenerFinMasTemprano()
    {
        Tarea t = new Tarea();
        Assert.AreEqual(-1, t.FinMasTemprano);
    }

    [TestMethod]
    public void CalcularFinMasTempranoAutomaticamente()
    {
        Tarea t = new Tarea();
        t.Duracion = 100;
        t.ComienzoMasTemprano = 0;
        Assert.AreEqual(100, t.FinMasTemprano);
    }

    [TestMethod]
    public void ObtenerFinMasTardio()
    {
        Tarea t = new Tarea();
        Assert.AreEqual(int.MaxValue, t.FinMasTardio);
    }

    [TestMethod]
    public void EstablecerFinMasTardio()
    {
        Tarea t = new Tarea();
        t.FinMasTardio = 100;
        Assert.AreEqual(100, t.FinMasTardio);
    }

    [TestMethod]
    public void ObtenerInicioMasTardio()
    {
        Tarea t = new Tarea();
        Assert.AreEqual(-1, t.ComienzoMasTardio);
    }

    [TestMethod]
    public void CalcularInicioMasTardioAutomaticamente()
    {
        Tarea t = new Tarea();
        t.Duracion = 100;
        t.FinMasTardio = 120;
        Assert.AreEqual(20, t.ComienzoMasTardio);
    }

    [TestMethod]
    public void CalcularHolguraAutomaticamente()
    {
        Tarea t = new Tarea();
        t.Duracion = 100;
        t.ComienzoMasTemprano = 0;
        t.FinMasTardio = 150;
        Assert.AreEqual(50, t.Holgura);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NoAsignarFechaInicioMenorAHoy()
    {
        Tarea t = new Tarea();
        t.FechaInicio = DateTime.Today.AddDays(-1);
    }

    [TestMethod]
    public void AsignarHolguraDecimal()
    {
        Tarea t = new Tarea();
        float holgura = 1.5f;
        t.Holgura = holgura;
        Assert.AreEqual(holgura, t.Holgura);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NoAsignarDescripcionVacio()
    {
        Tarea t = new Tarea();
        t.Descripcion = null;
    }
    
    [TestMethod]
    public void ObtenerListaDependencias()
    {
        Tarea t = new Tarea();
        Assert.IsInstanceOfType<List<Dependencia>>(t.Dependencias);
    }

    [TestMethod]
    public void AgregarDependencia()
    {
        Tarea t1 = new Tarea();
        Tarea t2 = new Tarea();
        Dependencia d = new Dependencia()
        {
            Tarea = t2
        };
        t1.AgregarDependencia(d);
        
        CollectionAssert.Contains(t1.Dependencias, d);
    }

    [TestMethod]
    public void NoEsPosibleAgregarDependenciasRepetidas()
    {
        Tarea t1 = new Tarea();
        Tarea t2 = new Tarea();
        var d1 = new Dependencia()
        {
            Tarea = t2
        };
        var d2 = new Dependencia()
        {
            Tarea = t2
        };
        
        t1.AgregarDependencia(d1);
        t1.AgregarDependencia(d2);
        
        Assert.AreEqual(1, t1.Dependencias.Count(d => d.Tarea == t2));
    }

    [TestMethod]
    public void AlAgregarDependenciasSeActualizanSucesores()
    {
        Tarea t1 = new Tarea();
        Tarea t2 = new Tarea();
        var d = new Dependencia()
        {
            Tarea = t2
        };
        
        t1.AgregarDependencia(d);
        Assert.IsTrue(t2.Sucesores.Any(s => s.Tarea == t1));
    }

    [TestMethod]
    public void AlAgregarSucesoresSeActualizanDependencias()
    {
        Tarea t1 = new Tarea();
        Tarea t2 = new Tarea();
        var s = new Sucesor()
        {
            Tarea = t2
        };
        t1.AgregarSucesor(s);
        
        Assert.IsTrue(t2.Dependencias.Any(d => d.Tarea == t1));
    }

    [TestMethod]
    public void AgregarSucesoresInicioAInicioActualizanDependenciasInicioAInicio()
    {
        Tarea t1 = new Tarea();
        Tarea t2 = new Tarea();
        var s = new Sucesor()
        {
            Tarea = t2,
            Tipo = TipoDependencia.InicioAInicio
        };
        t1.AgregarSucesor(s);
        
        Assert.IsTrue(t2.Dependencias.Any(d => d.Tarea == t1 && d.Tipo == TipoDependencia.InicioAInicio));
    }

    [TestMethod]
    public void AgregarDependenciaInicioAInicioActualizanSucesoresInicioAInicio()
    {
        Tarea t1 = new Tarea();
        Tarea t2 = new Tarea();
        var d = new Dependencia()
        {
            Tarea = t2,
            Tipo = TipoDependencia.InicioAInicio
        };
        
        t1.AgregarDependencia(d);
        Assert.IsTrue(t2.Sucesores.Any(s => s.Tarea == t1 && s.Tipo == TipoDependencia.InicioAInicio));
    }

    [TestMethod]
    public void ObtenerAtrasadaPorDefecto()
    {
        var t = new Tarea();
        Assert.IsFalse(t.Atrasada);
    }

    [TestMethod]
    public void EstablecerAtrasada()
    {
        var t = new Tarea();
        t.Atrasada = true;
        Assert.IsTrue(t.Atrasada);
    }

    [TestMethod]
    public void AlertarUsuariosPorAtrasoEnTareaCritica()
    {
        var t = new Tarea("Nombre", "", 10);
        var u = new Usuario();
        t.UsuariosAsignados.Add(u);

        t.Holgura = 0;
        t.Atrasada = true;
        
        CollectionAssert.Contains(u.Alertas, new Alerta() { Titulo = $"Atraso tarea {t.Titulo}"});
    }

    [TestMethod]
    public void NoAlertarPorAtrasoSiTareaNoCritica()
    {
        var t = new Tarea("Nombre", "", 10);
        var u = new Usuario();
        t.UsuariosAsignados.Add(u);

        t.Holgura = 10;
        t.Atrasada = true;
        
        CollectionAssert.DoesNotContain(u.Alertas, new Alerta() { Titulo = $"Atraso tarea {t.Titulo}"});
    }

    [TestMethod]
    public void AlertarUsuariosPorCambioEnDuracionTareaCritica()
    {
        var t = new Tarea("Nombre", "", 10);
        var u = new Usuario();
        t.UsuariosAsignados.Add(u);

        t.Holgura = 0;
        t.Duracion = 20;
        
        CollectionAssert.Contains(u.Alertas, new Alerta() { Titulo = $"Cambio duración tarea {t.Titulo}"});
    }
        
    [TestMethod]
    public void NoAlertarPorCambioEnDuracionTareaNoCritica()
    {
        var t = new Tarea("Nombre", "", 10);
        var u = new Usuario();
        t.UsuariosAsignados.Add(u);
        
        t.Holgura = 10;
        t.Duracion = 20;
        
        CollectionAssert.DoesNotContain(u.Alertas, new Alerta() { Titulo = $"Cambio duración tarea {t.Titulo}"});
    }
  
    [TestMethod]
    public void ObtenerProyectoPorDefectoNull()
    {
        Tarea t1 = new Tarea();
        
        Assert.IsNull(t1.Proyecto);
    }

    [TestMethod]
    public void EstablecerProyectoDeTarea()
    {
        var p = new Proyecto();
        var t = new Tarea();
        
        t.Proyecto = p;
        
        Assert.AreEqual(p, t.Proyecto);
    }

    [TestMethod]
    public void RecalcularRutaCriticaAlCambiarDuracionDeTarea()
    {
        var p = new Proyecto();
        var t = new Tarea()
        {
            Duracion = 10
        };
        
        var admin = new Usuario { EsAdminSistema = true };
        p.AgregarTarea(t, admin);
        t.Duracion = 20;
        Assert.AreEqual(20, p.DuracionEnHoras);
    }

    [TestMethod]
    public void RecalcularRutaCriticaDelProyectoAlAgregarDependencia()
    {
        var p = new Proyecto();
        var admin = new Usuario { EsAdminSistema = true };
        var t1 = new Tarea()
        {
            Duracion = 10
        };
        p.AgregarTarea(t1, admin);
        var t2 = new Tarea()
        {
            Duracion = 20
        };
        p.AgregarTarea(t2, admin);
        var dep = new Dependencia()
        {
            Tarea = t1
        };
        t2.AgregarDependencia(dep);
        
        Assert.AreEqual(30, p.DuracionEnHoras);
    }
    
    [TestMethod]
    public void MarcarTareaComoCompletadaRecalculaRutaCriticaDelProyecto()
    {
        var p = new Proyecto();
        var t = new Tarea()
        {
            Duracion = 10
        };
        var admin = new Usuario { EsAdminSistema = true };
        p.AgregarTarea(t, admin);
        t.CompletarTarea();
        Assert.AreEqual(0, p.DuracionEnHoras);
    }

    [TestMethod]
    public void RecursosAsignadosATarea()
    {
        var tarea = new Tarea();
        var recurso1 = new Recurso() { Nombre = "NombreRecurso1", Tipo = "Tipo" };
        var recurso2 = new Recurso() { Nombre = "NombreRecurso2", Tipo = "Tipo" };
        var recurso3 = new Recurso() { Nombre = "NombreRecurso3", Tipo = "Tipo" };
        var recurso4 = new Recurso() { Nombre = "NombreRecurso4", Tipo = "Tipo" };
        tarea.AgregarRecurso(recurso1, 1);
        tarea.AgregarRecurso(recurso2, 1);
        tarea.AgregarRecurso(recurso3, 1);
        tarea.AgregarRecurso(recurso4, 1);
        
        List<Recurso> listaEsperada = new List<Recurso>();
        listaEsperada.Add(recurso1);
        listaEsperada.Add(recurso2);
        listaEsperada.Add(recurso3);
        listaEsperada.Add(recurso4);

        List<Recurso> listaObtenida = tarea.RecursosSinCantidades();
        
        CollectionAssert.AreEquivalent(listaEsperada, listaObtenida);
    }

    [TestMethod]
    public void EliminarDependencia()
    {
        var t1 = new Tarea();
        var t2 = new Tarea();
        var dep = new Dependencia()
        {
            Tarea = t1
        };
        t2.AgregarDependencia(dep);

        t2.EliminarDependencia(t1.Id);
        
        CollectionAssert.DoesNotContain(t2.Dependencias, dep);
    }

    [TestMethod]
    public void EliminarDependenciaTambienEliminaSucesorDeLaOtraTarea()
    {
        var t1 = new Tarea();
        var t2 = new Tarea();
        var dep = new Dependencia
        {
            Tarea = t1
        };
        
        t2.AgregarDependencia(dep);
        
        t2.EliminarDependencia(t1.Id);
        
        Assert.IsFalse(t1.Sucesores.Any(s => s.Tarea.Equals(t2)));
    }
    
    [TestMethod]
    public void EliminarDependenciaEjecutaCaminoCritico()
    {
        var administrador = new Usuario() { EsAdminSistema = true };
        var proyecto = new Proyecto();
        var tarea1 = new Tarea("Tarea 1", "desc", 2) { Proyecto = proyecto, ComienzoMasTemprano = 1};
        var tarea2 = new Tarea("Tarea 2", "desc", 7) { Proyecto = proyecto, ComienzoMasTemprano = 9};
        proyecto.AgregarTarea(tarea1, administrador);
        proyecto.AgregarTarea(tarea2, administrador);
        
        var dependencia = new Dependencia { Tarea = tarea2, Tipo = TipoDependencia.FinalAInicio };
        tarea1.AgregarDependencia(dependencia);

        var comienzoMasTempranoAntes = tarea1.ComienzoMasTemprano;
        
        tarea1.EliminarDependencia(tarea2.Id);
        
        Assert.AreNotEqual(comienzoMasTempranoAntes, tarea1.ComienzoMasTemprano);
    }

    [TestMethod]
    public void FechaFinTareaSeDeterminaSegunFechaInicioYDuracion()
    {
        var t = new Tarea { FechaInicio = DateTime.Today, Duracion = 24 };
        Assert.AreEqual(DateTime.Today.AddDays(1), t.FechaFin);
    }

    [TestMethod]
    public void AsignarDependenciaATareaSeAsignaASiMismaComoSucesor()
    {
        var t1 = new Tarea
        {
            Titulo = "A"
        };

        var t2 = new Tarea
        {
            Titulo = "B"
        };

        var a_b = new Dependencia
        {
            Tarea = t1
        };
        t2.AgregarDependencia(a_b);
        
        Assert.AreEqual(t2, a_b.TareaSucesora);
    }

    [TestMethod]
    public void AsignarSUcesorATareaSeAsignaASiMismaComoPredecesor()
    {
        var t1 = new Tarea
        {
            Titulo = "A"
        };

        var t2 = new Tarea
        {
            Titulo = "B"
        };

        var a_b = new Sucesor
        {
            Tarea = t2
        };
        t1.AgregarSucesor(a_b);
        
        Assert.AreEqual(t1, a_b.TareaPredecesora);
    }
}