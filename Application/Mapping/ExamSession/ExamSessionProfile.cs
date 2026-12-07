using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ExamSession;

namespace Mappings.ExamSession
{
    public class ExamSessionProfile : Profile
    {
        public ExamSessionProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ExamSession.CardView.ExamSessionCardViewProfileDTO, ExamSessionModel>()
                .AfterMap<AuditResolver<DTOs.ExamSession.CardView.ExamSessionCardViewProfileDTO, ExamSessionModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ExamSessionModel, DTOs.ExamSession.List.ExamSessionListProfileDTO>();

            #endregion
        }
    }
}
