using AuditServer.DataBase.Dtos.BranchDtos;
using AuditServer.DataBase.Dtos.GovernorateDtos;
using AuditServer.DataBase.Dtos.RegionDtos;
using AuditServer.DataBase.Entities;
using AutoMapper;

namespace AuditServer.Mapper;

/// <summary>
/// إعدادات تحويل كيانات الأقاليم والمحافظات والفروع إلى DTOs والعكس
/// </summary>
public class GeographyProfile : Profile
{
    public GeographyProfile()
    {
        // Region mappings
        CreateMap<Region, RegionDto>()
            .ForMember(dest => dest.GovernoratesCount, opt => opt.MapFrom(src => src.Governorates.Count))
            .ForMember(dest => dest.DirectivesCount, opt => opt.MapFrom(src => src.RegionalDirectives.Count));

        CreateMap<CreateRegionDto, Region>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Governorates, opt => opt.Ignore())
            .ForMember(dest => dest.Users, opt => opt.Ignore())
            .ForMember(dest => dest.RegionalDirectives, opt => opt.Ignore());

        CreateMap<UpdateRegionDto, Region>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Governorates, opt => opt.Ignore())
            .ForMember(dest => dest.Users, opt => opt.Ignore())
            .ForMember(dest => dest.RegionalDirectives, opt => opt.Ignore());

        // Governorate mappings
        CreateMap<Governorate, GovernorateDto>()
            .ForMember(dest => dest.RegionName, opt => opt.MapFrom(src => src.Region.Name))
            .ForMember(dest => dest.BranchesCount, opt => opt.MapFrom(src => src.Branches.Count));

        CreateMap<CreateGovernorateDto, Governorate>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Region, opt => opt.Ignore())
            .ForMember(dest => dest.Branches, opt => opt.Ignore());

        CreateMap<UpdateGovernorateDto, Governorate>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Region, opt => opt.Ignore())
            .ForMember(dest => dest.Branches, opt => opt.Ignore());

        // Branch mappings
        CreateMap<Branch, BranchDto>()
            .ForMember(dest => dest.GovernorateName, opt => opt.MapFrom(src => src.Governorate.Name))
            .ForMember(dest => dest.RegionId, opt => opt.MapFrom(src => src.Governorate.RegionId))
            .ForMember(dest => dest.RegionName, opt => opt.MapFrom(src => src.Governorate.Region.Name));

        CreateMap<CreateBranchDto, Branch>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Governorate, opt => opt.Ignore())
            .ForMember(dest => dest.OperationsOfficers, opt => opt.Ignore())
            .ForMember(dest => dest.AuditMissions, opt => opt.Ignore());

        CreateMap<UpdateBranchDto, Branch>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Governorate, opt => opt.Ignore())
            .ForMember(dest => dest.OperationsOfficers, opt => opt.Ignore())
            .ForMember(dest => dest.AuditMissions, opt => opt.Ignore());
    }
}
