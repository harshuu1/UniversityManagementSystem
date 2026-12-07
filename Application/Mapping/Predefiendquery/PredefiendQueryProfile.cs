using Application.AuditResolver;
using AutoMapper;
using DTOs.PredefindQuery;
using Entities.Models.PredefinedQuery;

namespace Mappings.Predefiendquery
{
    public class PredefiendQueryProfile : Profile
    {
        public  PredefiendQueryProfile()
        {
            #region POST & PUT Dto Mapping
            //mapping of original model with create and update dto
            CreateMap<PredefinedQueryDto, PredefinedQueryModel>()
      .AfterMap<AuditResolver<PredefinedQueryDto, PredefinedQueryModel>>();
 
          #endregion
        }

    }
}
