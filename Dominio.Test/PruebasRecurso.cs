namespace Dominio.Test;

[TestClass]
public class PruebasRecurso
{
    [TestMethod]
    public void CrearRecurso()
    {
        var r = new Recurso();
    }

    [TestMethod]
    public void ObtenerNombrePorDefecto()
    {
        var r = new Recurso();
        Assert.AreEqual("Sin nombre", r.Nombre);
    }
    
    [TestMethod]
    public void ModificarNombre()
    {
        var r = new Recurso();
        r.Nombre = "Otro nombre";
        Assert.AreEqual("Otro nombre", r.Nombre);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NombreNoPuedeSerVacio()
    {
        var r = new Recurso();
        r.Nombre = "";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NombreNoPuedeSerNull()
    {
        var r = new Recurso();
        r.Nombre = null;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void NombreNoPuedeSerEspacios()
    {
        var r = new Recurso();
        r.Nombre = "  ";
    }

    [TestMethod]
    public void ObtenerTipoPorDefecto()
    {
        var r = new Recurso();
        Assert.AreEqual("Sin tipo", r.Tipo);
    }

    [TestMethod]
    public void ModificarTipo()
    {
        var r = new Recurso();
        r.Tipo = "Humano";
        Assert.AreEqual("Humano", r.Tipo);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TipoNoPuedeSerVacio()
    {
        var r = new Recurso();
        r.Tipo = "";
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TipoNoPuedeSerNull()
    {
        var r = new Recurso();
        r.Tipo = null;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TipoNoPuedeSerEspacios()
    {
        var r = new Recurso();
        r.Tipo = "  ";
    }

    [TestMethod]
    public void ObtenerDescripcionPorDefecto()
    {
        var r = new Recurso();
        Assert.AreEqual("", r.Descripcion);
    }

    [TestMethod]
    public void ModificarDescripcion()
    {
        var r = new Recurso();
        r.Descripcion = "Otra descripción";
        Assert.AreEqual("Otra descripción", r.Descripcion);
    }
    
    [TestMethod]
    public void Test_Recurso_Equals_Y_GetHashCode()
    {
        var recurso1 = new Recurso { Nombre = "Empleado 1", Tipo = "Humano" };
        var recurso2 = new Recurso { Nombre = "Empleado 1", Tipo = "Humano" };
        var recurso3 = new Recurso { Nombre = "Empleado 2", Tipo = "Humano" };
        
        Assert.IsTrue(recurso1.Equals(recurso2));
        Assert.IsFalse(recurso1.Equals(recurso3));
        Assert.AreEqual(recurso1.GetHashCode(), recurso2.GetHashCode());
        Assert.AreNotEqual(recurso1.GetHashCode(), recurso3.GetHashCode());
    }

    [TestMethod]
    public void Recurso_Es_Exclusivo_Por_Defecto()
    {
        var r = new Recurso();
        Assert.IsTrue(r.EsExclusivo());
    }

    [TestMethod]
    public void Recurso_No_Es_Exclusivo_Agregado_A_2_Proyectos()
    {
        var u = new Usuario()
        {
            EsAdminSistema = true
        };
        var r = new Recurso();
        var p1 = new Proyecto();
        var p2 = new Proyecto();
        var t1 = new Tarea();
        var t2 = new Tarea();
        p1.Tareas.Add(t1);
        p2.Tareas.Add(t2);
        p1.AsignarRecursoATarea(u, t1, r, 1);
        p2.AsignarRecursoATarea(u, t2, r, 1);
        Assert.IsFalse(r.EsExclusivo());
    }
    
    [TestMethod]
    public void RecursosConIdDiferenciadosPorUnaUnidad()
    {
        var r1 = new Recurso();
        var r2 = new Recurso();
    
        Assert.AreEqual(r1.Id + 1, r2.Id);
    }

    [TestMethod]
    public void ObtenerCantidadDeRecursoPorDefectoEn1()
    {
        var r1 = new Recurso();
        Assert.AreEqual(1, r1.CantidadDisponible);
    }

    [TestMethod]
    public void EstablecerCantidadDeRecursos()
    {
        var r1 = new Recurso();
        const int nuevoValor = 4;
        r1.CantidadDisponible = nuevoValor;
        Assert.AreEqual(nuevoValor, r1.CantidadDisponible);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void EstablecerCantidadDeRecursosNoPuedeSerMenorACero()
    {
        var r1 = new Recurso();
        const int nuevoValor = -1;
        r1.CantidadDisponible = nuevoValor;
    }
}