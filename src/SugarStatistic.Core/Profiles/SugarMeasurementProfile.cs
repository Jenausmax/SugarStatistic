using System.Globalization;
using AutoMapper;
using SugarStatistic.Models.DTO;
using SugarStatistic.Models.Models;

namespace SugarStatistic.Core.Profiles;

/// <summary>
/// Профиль маппинга для <see cref="SugarMeasurement"/>.
/// </summary>
public class SugarMeasurementProfile : Profile
{
    public SugarMeasurementProfile()
    {
        CreateMap<SugarMeasurement, SugarMeasurementDto>()
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
            .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.DateTime))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.UserEmail))
            .ForMember(dest => dest.TimesAfterEating, opt => opt.MapFrom(src => src.TimesAfterEating))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id));

        CreateMap<SugarMeasurementDto, SugarMeasurement>()
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
            .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => DateTimeOffset.Parse(src.DateTime.ToString(CultureInfo.InvariantCulture),
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind)
                    .ToUniversalTime().UtcDateTime))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.UserEmail))
            .ForMember(dest => dest.TimesAfterEating, opt => opt.MapFrom(src => src.TimesAfterEating))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.LastUpdate, opt => opt.Ignore());

    }
}