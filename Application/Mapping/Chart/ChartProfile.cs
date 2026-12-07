using Application.AuditResolver;
using AutoMapper;
using DTOs.Chart;
using Entities.Models.Chart;

namespace Mappings.Chart
{
    public class ChartProfile : Profile
    {
        public ChartProfile() 
        {
            #region POST & PUT Dto Mapping
            //mapping of original model with create and update dto
            CreateMap<ChartDto, ChartModel>();

            CreateMap<ChartConfigrationDto, ChartConfiguration>()
                .AfterMap<AuditResolver<ChartConfigrationDto, ChartConfiguration>>();

            CreateMap<ChartConfigurationRequestDto, ChartConfiguration>()
                .AfterMap<AuditResolver<ChartConfigurationRequestDto, ChartConfiguration>>();
            #endregion
        }
    }
}
