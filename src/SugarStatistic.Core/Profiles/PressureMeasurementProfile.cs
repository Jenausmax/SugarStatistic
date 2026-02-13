using AutoMapper;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Core.Profiles;

/// <summary>
/// Профиль маппинга для <see cref="PressureMeasurement"/>.
/// </summary>
public class PressureMeasurementProfile : Profile
{
    public PressureMeasurementProfile()
    {
        CreateMap<PressureMeasurement, PressureMeasurementDto>()
            .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.DateTime))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.UserEmail))
            .ForMember(dest => dest.LowerPressure, opt => opt.MapFrom(src => src.LowerPressure))
            .ForMember(dest => dest.UpperPressure, opt => opt.MapFrom(src => src.UpperPressure))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id));

        CreateMap<PressureMeasurementDto, PressureMeasurement>()
            .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.DateTime))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.UserEmail))
            .ForMember(dest => dest.LowerPressure, opt => opt.MapFrom(src => src.LowerPressure))
            .ForMember(dest => dest.UpperPressure, opt => opt.MapFrom(src => src.UpperPressure))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.LastUpdate, opt => opt.Ignore());
    }
}