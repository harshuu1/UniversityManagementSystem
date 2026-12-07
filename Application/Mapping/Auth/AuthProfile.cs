using Application.AuditResolver;
using AutoMapper;
using DTOs.Auth;
using Entities.Models.AppUser;

namespace Mappings.Auth;

public class AuthProfile : Profile
{
    public AuthProfile()
    {
        #region POST & PUT Dto Mapping

        //mapping of original model with create and update dto
        CreateMap<AuthDTO, AuthUserModel>()
                    .AfterMap<AuditResolver<AuthDTO, AuthUserModel>>();

        #endregion POST & PUT Dto Mapping
    }
}