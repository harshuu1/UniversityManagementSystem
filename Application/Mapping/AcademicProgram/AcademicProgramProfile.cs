using Application.AuditResolver;
using AutoMapper;
using Entities.Models.AcademicProgram;

namespace Mappings.AcademicProgram
{
    public class AcademicProgramProfile : Profile
    {
        public AcademicProgramProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.AcademicProgram.CardView.AcademicProgramCardViewProfileDTO, AcademicProgramModel>()
                .AfterMap<AuditResolver<DTOs.AcademicProgram.CardView.AcademicProgramCardViewProfileDTO, AcademicProgramModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<AcademicProgramModel, DTOs.AcademicProgram.List.AcademicProgramListProfileDTO>();

            #endregion
        }
    }
}
