using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ExamResultRecord;

namespace Mappings.ExamResultRecord
{
    public class ExamResultRecordProfile : Profile
    {
        public ExamResultRecordProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ExamResultRecord.CardView.ExamResultRecordCardViewProfileDTO, ExamResultRecordModel>()
                .AfterMap<AuditResolver<DTOs.ExamResultRecord.CardView.ExamResultRecordCardViewProfileDTO, ExamResultRecordModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ExamResultRecordModel, DTOs.ExamResultRecord.List.ExamResultRecordListProfileDTO>();

            #endregion
        }
    }
}
