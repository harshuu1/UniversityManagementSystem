using Application.AuditResolver;
using AutoMapper;
using Entities.Models.AttendanceRecord;

namespace Mappings.AttendanceRecord
{
    public class AttendanceRecordProfile : Profile
    {
        public AttendanceRecordProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.AttendanceRecord.CardView.AttendanceRecordCardViewProfileDTO, AttendanceRecordModel>()
                .AfterMap<AuditResolver<DTOs.AttendanceRecord.CardView.AttendanceRecordCardViewProfileDTO, AttendanceRecordModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<AttendanceRecordModel, DTOs.AttendanceRecord.List.AttendanceRecordListProfileDTO>();

            #endregion
        }
    }
}
