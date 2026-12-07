using Application.AuditResolver;
using AutoMapper;
using DTOs.DashboardProfiles;
using Entities.Models.DashboardProfile;

namespace Mappings.DashboardProfiles
{
    public class DashboardProfile : Profile
    {
        public DashboardProfile() {

            #region POST & PUT Dto Mapping

            //mapping of original model with create and update dto
            CreateMap<DashboardProfileDTO, DashboardProfileModel>()
                .AfterMap<AuditResolver<DashboardProfileDTO, DashboardProfileModel>>();

            #endregion
        }
    }
}
