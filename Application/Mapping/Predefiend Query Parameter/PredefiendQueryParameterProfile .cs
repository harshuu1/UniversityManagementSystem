using Application.AuditResolver;
using AutoMapper;
using DTOs.Predefiend_Query_Parameter;
using Entities.Models.PredefinedQuery;

namespace Mappings.Predefiendquery
{
    public class PredefiendQueryParameterProfile : Profile
    {
        public PredefiendQueryParameterProfile()
        {
            #region POST & PUT Dto Mapping

            // Mapping of DTO → Model with AuditResolver
            CreateMap<PredefinedQueryParameterDto, PredefinedQueryParameterModel>()
                .AfterMap<AuditResolver<PredefinedQueryParameterDto, PredefinedQueryParameterModel>>();

            #endregion
        }
    }
}
