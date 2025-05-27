using AutoMapper;
using Dominio;
using Aplicacion;

namespace Gestores;

public class Mapper :  Profile
{
    public Mapper()
    {
        CreateMap<UsuarioVerificarPermisosDTO, Usuario>();
        CreateMap<Usuario, UsuarioVerificarPermisosDTO>();
    }
}