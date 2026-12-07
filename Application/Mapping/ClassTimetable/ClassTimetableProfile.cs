using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ClassTimetable;

namespace Mappings.ClassTimetable
{
    public class ClassTimetableProfile : Profile
    {
        public ClassTimetableProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ClassTimetable.CardView.ClassTimetableCardViewProfileDTO, ClassTimetableModel>()
                .AfterMap<AuditResolver<DTOs.ClassTimetable.CardView.ClassTimetableCardViewProfileDTO, ClassTimetableModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ClassTimetableModel, DTOs.ClassTimetable.List.ClassTimetableListProfileDTO>();

            #endregion
        }
    }
}
