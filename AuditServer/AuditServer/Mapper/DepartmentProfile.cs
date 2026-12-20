using AuditServer.DataBase.Dtos.DepartmentDtos;
using AuditServer.DataBase.Entities;
using AutoMapper;

namespace AuditServer.Mapper;

/// <summary>
/// إعدادات تحويل كيان الإدارات والأقسام الفرعية إلى DTOs والعكس
/// </summary>
public class DepartmentProfile : Profile
{
    public DepartmentProfile()
    {
        CreateMap<Department, DepartmentDto>()
            .ForMember(dest => dest.ParentDepartmentName,
                opt => opt.MapFrom(src => src.ParentDepartment != null ? src.ParentDepartment.Name : null))
            .ForMember(dest => dest.SubDepartmentsCount,
                opt => opt.MapFrom(src => src.SubDepartments.Count))
            .ForMember(dest => dest.UsersCount,
                opt => opt.MapFrom(src => src.Users.Count));

        CreateMap<CreateDepartmentDto, Department>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ParentDepartment, opt => opt.Ignore())
            .ForMember(dest => dest.SubDepartments, opt => opt.Ignore())
            .ForMember(dest => dest.Users, opt => opt.Ignore());

    }
}
