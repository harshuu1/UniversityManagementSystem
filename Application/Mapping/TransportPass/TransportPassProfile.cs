using Application.AuditResolver;
using AutoMapper;
using Entities.Models.TransportPass;

namespace Mappings.TransportPass
{
    public class TransportPassProfile : Profile
    {
        public TransportPassProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.TransportPass.CardView.TransportPassCardViewProfileDTO, TransportPassModel>()
                .AfterMap<AuditResolver<DTOs.TransportPass.CardView.TransportPassCardViewProfileDTO, TransportPassModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<TransportPassModel, DTOs.TransportPass.List.TransportPassListProfileDTO>();

            #endregion
        }
    }
}
