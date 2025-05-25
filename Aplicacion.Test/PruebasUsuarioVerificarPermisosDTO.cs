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
}