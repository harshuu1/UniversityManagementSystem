using AutoMapper;
using Application.AuditResolver;
using Entities.Models.Kpi;
using DTOs.Kpi;

namespace Mappings.Kpi
{
    public class KpiProfile : Profile
    {
        public KpiProfile()
        {
            #region POST & PUT Dto Mapping
                CreateMap<KpiDto, KpiModel>()
                    .AfterMap<AuditResolver<KpiDto,KpiModel >>();

                CreateMap<KpiUsageItemDto, KpiUsageDto>();
            #endregion
        }
    }
}
