using AutoMapper;
using Application.AuditResolver;
using DTOs.ResearchProjectFormDocument;
using Entities.Models.ResearchProject;

namespace Mappings.ResearchProjectFormDocument
{
    public class ResearchProjectFormDocumentProfile : Profile
    {
        public ResearchProjectFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<ResearchProjectFormDocumentDTO, ResearchProjectFormDocumentModel>()
                .AfterMap<AuditResolver<ResearchProjectFormDocumentDTO, ResearchProjectFormDocumentModel>>();

             #endregion
        }
    }
}
