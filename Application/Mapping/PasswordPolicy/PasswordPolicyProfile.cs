using Application.AuditResolver;
using AutoMapper;
using DTOs.PasswordPolicy;
using Entities.Models.PasswordPolicy;

namespace Mappings.PasswordPolicy
{
    public class PasswordPolicyProfile: Profile
    {
        public PasswordPolicyProfile()
        {
            #region POST & PUT Dto Mapping
            //mapping of original model with create and update dto
            CreateMap<PasswordPolicyDto, PasswordPolicyModel>()
                    .AfterMap<AuditResolver<PasswordPolicyDto, PasswordPolicyModel>>();

            #endregion
        }



    }
}
