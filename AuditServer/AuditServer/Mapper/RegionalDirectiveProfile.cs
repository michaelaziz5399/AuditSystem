using AuditServer.DataBase.Dtos.AuditMissionDtos;
using AuditServer.DataBase.Dtos.RegionalDirectiveDto;
using AuditServer.DataBase.Entities;
using AutoMapper;

namespace AuditServer.Mapper
{
    public class RegionalDirectiveProfile : Profile
    {
        public RegionalDirectiveProfile()
        {
            // تحويل المهمة الفرعية إلى ملخص خفيف
            CreateMap<AuditMission, AuditMissionSummaryDto>()
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.Name));

            // تحويل التكليف الإقليمي إلى ملخص للقائمة العامة
            CreateMap<RegionalDirective, RegionalDirectiveSummaryDto>()
                .ForMember(dest => dest.RegionName, opt => opt.MapFrom(src => src.Region.Name))
                .ForMember(dest => dest.RegionalManagerName, opt => opt.MapFrom(src => src.RegionalManager.FullName))
                .ForMember(dest => dest.MissionsCount, opt => opt.MapFrom(src => src.Missions.Count));

            // تحويل التكليف الإقليمي إلى تفاصيل كاملة مع المهام الفرعية المختصرة
            CreateMap<RegionalDirective, RegionalDirectiveDetailsDto>()
                .ForMember(dest => dest.RegionName, opt => opt.MapFrom(src => src.Region.Name))
                .ForMember(dest => dest.RegionalManagerName, opt => opt.MapFrom(src => src.RegionalManager.FullName))
                .ForMember(dest => dest.MissionsCount, opt => opt.MapFrom(src => src.Missions.Count))
                .ForMember(dest => dest.Missions, opt => opt.MapFrom(src => src.Missions));

            // تحويل DTO الإنشاء إلى الكيان
            CreateMap<CreateRegionalDirectiveDto, RegionalDirective>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IssuedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Region, opt => opt.Ignore())
                .ForMember(dest => dest.RegionalManager, opt => opt.Ignore())
                .ForMember(dest => dest.Missions, opt => opt.Ignore());

            // تحويل DTO التعديل إلى الكيان
            CreateMap<UpdateRegionalDirectiveDto, RegionalDirective>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.RegionId, opt => opt.Ignore())
                .ForMember(dest => dest.Region, opt => opt.Ignore())
                .ForMember(dest => dest.RegionalManager, opt => opt.Ignore())
                .ForMember(dest => dest.IssuedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Missions, opt => opt.Ignore());
        }
    }
}
