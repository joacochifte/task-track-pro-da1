namespace Aplicacion;

public class UsuarioVerificarPermisosDTO
{
    public bool EsAdminSistema { get; set; }
    public List<ProyectoResumenDTO> ProyectosEnLosQueEsMiembro { get; set; } = [];
    
}