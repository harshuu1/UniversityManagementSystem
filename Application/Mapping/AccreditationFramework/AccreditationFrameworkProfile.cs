using Application.AuditResolver;
using AutoMapper;
using Entities.Models.AccreditationFramework;

namespace Mappings.AccreditationFramework
{
    public class AccreditationFrameworkProfile : Profile
    {
        public AccreditationFrameworkProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.AccreditationFramework.CardView.AccreditationFrameworkCardViewProfileDTO, AccreditationFrameworkModel>()
                .AfterMap<AuditResolver<DTOs.AccreditationFramework.CardView.AccreditationFrameworkCardViewProfileDTO, AccreditationFrameworkModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<AccreditationFrameworkModel, DTOs.AccreditationFramework.List.AccreditationFrameworkListProfileDTO>();

            #endregion
        }
    }
}
