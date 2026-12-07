using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ExamRegistration;

namespace Mappings.ExamRegistration
{
    public class ExamRegistrationProfile : Profile
    {
        public ExamRegistrationProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ExamRegistration.CardView.ExamRegistrationCardViewProfileDTO, ExamRegistrationModel>()
                .AfterMap<AuditResolver<DTOs.ExamRegistration.CardView.ExamRegistrationCardViewProfileDTO, ExamRegistrationModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ExamRegistrationModel, DTOs.ExamRegistration.List.ExamRegistrationListProfileDTO>();

            #endregion
        }
    }
}
