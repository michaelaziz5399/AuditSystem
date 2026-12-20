using AuditServer.DataBase.Dtos.DelegationDtos;
using AuditServer.DataBase.Entities;
using AutoMapper;

namespace AuditServer.Mapper;

/// <summary>
/// إعدادات تحويل كيان AuditorDelegation إلى DTOs والعكس
/// </summary>
public class DelegationProfile : Profile
{
    public DelegationProfile()
    {
        CreateMap<AuditorDelegation, DelegationDto>()
            .ForMember(dest => dest.DelegateeName, opt => opt.MapFrom(src => src.Delegatee.FullName))
            .ForMember(dest => dest.TargetRegionName, opt => opt.MapFrom(src => src.TargetRegion.Name))
            .ForMember(dest => dest.DelegatorName, opt => opt.MapFrom(src => src.Delegator.FullName));

        CreateMap<SaveDelegationDto, AuditorDelegation>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Delegatee, opt => opt.Ignore())
            .ForMember(dest => dest.TargetRegion, opt => opt.Ignore())
            .ForMember(dest => dest.DelegatorId, opt => opt.Ignore())
            .ForMember(dest => dest.Delegator, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore());
    }
}
