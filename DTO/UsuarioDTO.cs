namespace DTO;

public class UsuarioDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Email { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public bool EsAdminSistema { get; set; } = false;
    public List<ProyectoDTO> ProyectosEnLosQueEsMiembro { get; set; } = [];
    public List<TareaDTO> TareasAsignadas { get; set; } = [];
    public List<AlertaDTO> Alertas { get; } = [];
    
    public override bool Equals(object? obj)
    {
        if (obj is UsuarioDTO usuarioDto)
        {
            return usuarioDto.Email == Email;
        }

        return false;
    }

    public static explicit operator UsuarioVerificarPermisosDTO(UsuarioDTO usuarioDto)
    {
        return new UsuarioVerificarPermisosDTO
        {
            Id = usuarioDto.Id,
            Email = usuarioDto.Email,
            Nombre = usuarioDto.Nombre,
            EsAdminSistema = usuarioDto.EsAdminSistema,
            ProyectosEnLosQueEsMiembro = usuarioDto.ProyectosEnLosQueEsMiembro.Select(proyectoDto => (ProyectoResumenDTO) proyectoDto).ToList()
        };
    }

}