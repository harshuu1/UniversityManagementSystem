using AutoMapper;
using Application.AuditResolver;
using DTOs.StudentProfileFormDocument;
using Entities.Models.StudentProfile;

namespace Mappings.StudentProfileFormDocument
{
    public class StudentProfileFormDocumentProfile : Profile
    {
        public StudentProfileFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<StudentProfileFormDocumentDTO, StudentProfileFormDocumentModel>()
                .AfterMap<AuditResolver<StudentProfileFormDocumentDTO, StudentProfileFormDocumentModel>>();

             #endregion
        }
    }
}
