using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ExamMarksEntry;

namespace Mappings.ExamMarksEntry
{
    public class ExamMarksEntryProfile : Profile
    {
        public ExamMarksEntryProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ExamMarksEntry.CardView.ExamMarksEntryCardViewProfileDTO, ExamMarksEntryModel>()
                .AfterMap<AuditResolver<DTOs.ExamMarksEntry.CardView.ExamMarksEntryCardViewProfileDTO, ExamMarksEntryModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ExamMarksEntryModel, DTOs.ExamMarksEntry.List.ExamMarksEntryListProfileDTO>();

            #endregion
        }
    }
}
