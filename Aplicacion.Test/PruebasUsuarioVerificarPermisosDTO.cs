namespace Aplicacion.Test;

[TestClass]
public class PruebasUsuarioVerificarPermisosDTO
{
    [TestMethod]
    public void CrearUsuarioVerificarPermisosDTO()
    {
        UsuarioVerificarPermisosDTO usuarioPermisos = new UsuarioVerificarPermisosDTO();
        Assert.IsInstanceOfType<UsuarioVerificarPermisosDTO>(usuarioPermisos);
    }
    
    [TestMethod]
    public void EsAdminDeSistema()
    {
        UsuarioVerificarPermisosDTO usuarioResumen = new UsuarioVerificarPermisosDTO();
        usuarioResumen.EsAdminSistema = true;
        Assert.AreEqual(usuarioResumen.EsAdminSistema, true);
    }
    
    [TestMethod]
    public void ObtenerListaAsignaciones()
    {
        UsuarioVerificarPermisosDTO usuarioResumen = new UsuarioVerificarPermisosDTO();
        CollectionAssert.AreEqual(new List<ProyectoResumenDTO>(), usuarioResumen.ProyectosEnLosQueEsMiembro);
    }
    
    [TestMethod]
    public void AsignarNombre()
    {
        UsuarioVerificarPermisosDTO usuarioPermisos = new UsuarioVerificarPermisosDTO();
        usuarioPermisos.Nombre = "Nombre";
        Assert.AreEqual(usuarioPermisos.Nombre, "Nombre");
    }
}