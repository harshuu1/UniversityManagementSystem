using Application.AuditResolver;
using AutoMapper;
using Entities.Models.StudentAcademicHistory;

namespace Mappings.StudentAcademicHistory
{
    public class StudentAcademicHistoryProfile : Profile
    {
        public StudentAcademicHistoryProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.StudentAcademicHistory.CardView.StudentAcademicHistoryCardViewProfileDTO, StudentAcademicHistoryModel>()
                .AfterMap<AuditResolver<DTOs.StudentAcademicHistory.CardView.StudentAcademicHistoryCardViewProfileDTO, StudentAcademicHistoryModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<StudentAcademicHistoryModel, DTOs.StudentAcademicHistory.List.StudentAcademicHistoryListProfileDTO>();

            #endregion
        }
    }
}
