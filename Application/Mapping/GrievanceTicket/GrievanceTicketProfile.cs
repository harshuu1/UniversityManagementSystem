using Application.AuditResolver;
using AutoMapper;
using Entities.Models.GrievanceTicket;

namespace Mappings.GrievanceTicket
{
    public class GrievanceTicketProfile : Profile
    {
        public GrievanceTicketProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.GrievanceTicket.CardView.GrievanceTicketCardViewProfileDTO, GrievanceTicketModel>()
                .AfterMap<AuditResolver<DTOs.GrievanceTicket.CardView.GrievanceTicketCardViewProfileDTO, GrievanceTicketModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<GrievanceTicketModel, DTOs.GrievanceTicket.List.GrievanceTicketListProfileDTO>();

            #endregion
        }
    }
}
