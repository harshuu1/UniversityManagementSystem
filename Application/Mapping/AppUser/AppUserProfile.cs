using Application.AuditResolver;
using AutoMapper;
using DTOs.AppUser;
using Entities.Models.AppUser;

namespace Mappings.AppUser;

public class AppUserProfile : Profile
{
    public AppUserProfile()
    {
        #region POST & PUT Dto Mapping

        //mapping of original model with create and update dto
        CreateMap<AppUserDTO, AppUserModel>()
                    .AfterMap<AuditResolver<AppUserDTO, AppUserModel>>();

        #endregion POST & PUT Dto Mapping
    }
}