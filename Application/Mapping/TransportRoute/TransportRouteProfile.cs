using Application.AuditResolver;
using AutoMapper;
using Entities.Models.TransportRoute;

namespace Mappings.TransportRoute
{
    public class TransportRouteProfile : Profile
    {
        public TransportRouteProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.TransportRoute.CardView.TransportRouteCardViewProfileDTO, TransportRouteModel>()
                .AfterMap<AuditResolver<DTOs.TransportRoute.CardView.TransportRouteCardViewProfileDTO, TransportRouteModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<TransportRouteModel, DTOs.TransportRoute.List.TransportRouteListProfileDTO>();

            #endregion
        }
    }
}
