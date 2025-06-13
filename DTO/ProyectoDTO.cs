namespace DTO;

public class ProyectoDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFinalizacion { get; set; }
    public List<UsuarioDTO> MiembrosDelProyecto { get; set; } = [];
    public List<TareaDTO> Tareas { get; set; } = [];
    public UsuarioDTO Administrador { get; set; }
    public UsuarioDTO? Lider { get; set; }
    public int DuracionEnHoras { get; set; } = 0;

    public ProyectoDTO()
    {
    }

    public ProyectoDTO(string nombre, string descripcion, DateTime fechaInicio)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        FechaInicio = fechaInicio;
    }

    public ProyectoDTO(string nombre, string descripcion, DateTime fechaInicio, UsuarioDTO administrador)
        : this(nombre, descripcion, fechaInicio)
    {
        Administrador = administrador;
    }

    public ProyectoDTO(string nombre, string descripcion, DateTime fechaInicio, UsuarioDTO administrador,
        UsuarioDTO lider)
        : this(nombre, descripcion, fechaInicio, administrador)
    {
        Lider = lider;
    }

    public static explicit operator ProyectoResumenDTO(ProyectoDTO proyectoDto)
    {
        return new ProyectoResumenDTO
        {
            Id = proyectoDto.Id,
            Nombre = proyectoDto.Nombre,
            Descripcion = proyectoDto.Descripcion,
            FechaInicio = proyectoDto.FechaInicio,
        };
    }
    
    public static explicit operator ProyectoParticipantesDTO(ProyectoDTO proyectoDto)
    {
        return new ProyectoParticipantesDTO
        {
            Id = proyectoDto.Id,
            Administrador = proyectoDto.Administrador,
            MiembrosDelProyecto =  proyectoDto.MiembrosDelProyecto
        };
    }
}