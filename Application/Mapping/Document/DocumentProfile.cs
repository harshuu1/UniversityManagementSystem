using Application.AuditResolver;
using AutoMapper;
using DTOs.Document;
using Entities.Models.Document;

namespace Mappings.Document
{
    public class DocumentProfile : Profile
    {
        public DocumentProfile()
        {
            #region POST & PUT Dto Mapping
            //mapping of original model with create and update dto
            CreateMap<DocumentDto, DocumentModel>()
                .AfterMap<AuditResolver<DocumentDto, DocumentModel>>();

            #endregion

        }
    }
}
