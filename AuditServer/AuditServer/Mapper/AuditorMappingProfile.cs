using AuditServer.DataBase.Dtos.AuditorDtos;
using AuditServer.DataBase.Entities;
using AutoMapper;

namespace AuditServer.Mapper
{
    public class AuditorMappingProfile : Profile
    {
        public AuditorMappingProfile()
        {
            // Mapping للقائمة السريعة مع تعيين الدور وحالة الانتداب لاحقاً في الاستعلام/المعالجة
            CreateMap<ApplicationUser, AuditorResponseDto>()
                .ForMember(dest => dest.Regions, opt => opt.MapFrom(src => src.UserRegions.Select(ur => ur.Region.Name).ToList()))
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.IsDelegated, opt => opt.Ignore());

            // Mapping للتفاصيل (يرث من AuditorResponseDto ويضيف بيانات القسم والتواصل)
            CreateMap<ApplicationUser, AuditorDetailsResponseDto>()
                .IncludeBase<ApplicationUser, AuditorResponseDto>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department != null ? src.Department.Name : string.Empty));
            CreateMap<UpdateAuditorDto, ApplicationUser>()
                .ForMember(dest => dest.UserName, opt => opt.Ignore()); 
        }
    }
}
