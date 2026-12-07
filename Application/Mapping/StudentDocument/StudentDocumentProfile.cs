using Application.AuditResolver;
using AutoMapper;
using Entities.Models.StudentDocument;

namespace Mappings.StudentDocument
{
    public class StudentDocumentProfile : Profile
    {
        public StudentDocumentProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.StudentDocument.CardView.StudentDocumentCardViewProfileDTO, StudentDocumentModel>()
                .AfterMap<AuditResolver<DTOs.StudentDocument.CardView.StudentDocumentCardViewProfileDTO, StudentDocumentModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<StudentDocumentModel, DTOs.StudentDocument.List.StudentDocumentListProfileDTO>();

            #endregion
        }
    }
}
