using AuditServer.DataBase.Dtos.RoleDtos;
using AutoMapper;
using Microsoft.AspNetCore.Identity;

namespace AuditServer.Mapper;

/// <summary>
/// إعدادات تحويل كيان IdentityRole إلى DTOs والعكس
/// </summary>
public class RoleProfile : Profile
{
    public RoleProfile()
    {
        CreateMap<IdentityRole, RoleDto>()
            .ForMember(dest => dest.UsersCount, opt => opt.Ignore());

        CreateMap<SaveRoleDto, IdentityRole>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.NormalizedName, opt => opt.Ignore())
            .ForMember(dest => dest.ConcurrencyStamp, opt => opt.Ignore());
    }
}
