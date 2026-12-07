using Application.AuditResolver;
using AutoMapper;
using Entities.Models.RoomVenue;

namespace Mappings.RoomVenue
{
    public class RoomVenueProfile : Profile
    {
        public RoomVenueProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.RoomVenue.CardView.RoomVenueCardViewProfileDTO, RoomVenueModel>()
                .AfterMap<AuditResolver<DTOs.RoomVenue.CardView.RoomVenueCardViewProfileDTO, RoomVenueModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<RoomVenueModel, DTOs.RoomVenue.List.RoomVenueListProfileDTO>();

            #endregion
        }
    }
}
