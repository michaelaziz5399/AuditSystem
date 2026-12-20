using AuditServer.DataBase.Dtos.AttendanceDtos;
using AuditServer.DataBase.Entities;
using AutoMapper;

namespace AuditServer.Mapper;

public class AttendanceProfile:Profile
{
    public AttendanceProfile()
    {
        CreateMap<DailyAttendance, DailyAttendanceDto>()
            .ForMember(dest => dest.AuditorName, opt => opt.MapFrom(src => src.Auditor.FullName))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.Name))
            .ForMember(dest => dest.BranchCode, opt => opt.MapFrom(src => src.Branch.BranchCode));
    }
}
