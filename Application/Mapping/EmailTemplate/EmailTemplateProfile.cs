using Application.AuditResolver;
using DTOs.EmailTemplate;
using Entities.Models.EmailTemplate;
using AutoMapper;

namespace Mappings.EmailTemplate
{
    public class EmailTemplateProfile : Profile
    {
        public EmailTemplateProfile()
        {
            #region POST & PUT Dto Mapping
            //mapping of original model with create and update dto

            CreateMap<EmailTemplateDTO, EmailTemplateModel>()
             .AfterMap<AuditResolver<EmailTemplateDTO, EmailTemplateModel>>();

            #endregion
        }
    }
}
