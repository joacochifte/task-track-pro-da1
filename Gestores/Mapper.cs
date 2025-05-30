using AutoMapper;
using Dominio;
using DTO;

namespace Gestores;

public class Mapper :  Profile
{
    public Mapper()
    {
        CreateMap<UsuarioVerificarPermisosDTO, Usuario>();
        CreateMap<Usuario, UsuarioVerificarPermisosDTO>();
    }
}