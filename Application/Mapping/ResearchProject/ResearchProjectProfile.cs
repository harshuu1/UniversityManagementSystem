using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ResearchProject;

namespace Mappings.ResearchProject
{
    public class ResearchProjectProfile : Profile
    {
        public ResearchProjectProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ResearchProject.CardView.ResearchProjectCardViewProfileDTO, ResearchProjectModel>()
                .AfterMap<AuditResolver<DTOs.ResearchProject.CardView.ResearchProjectCardViewProfileDTO, ResearchProjectModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ResearchProjectModel, DTOs.ResearchProject.List.ResearchProjectListProfileDTO>();

            #endregion
        }
    }
}
