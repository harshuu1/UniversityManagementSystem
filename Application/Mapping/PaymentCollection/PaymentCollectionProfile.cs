using Application.AuditResolver;
using AutoMapper;
using Entities.Models.PaymentCollection;

namespace Mappings.PaymentCollection
{
    public class PaymentCollectionProfile : Profile
    {
        public PaymentCollectionProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.PaymentCollection.CardView.PaymentCollectionCardViewProfileDTO, PaymentCollectionModel>()
                .AfterMap<AuditResolver<DTOs.PaymentCollection.CardView.PaymentCollectionCardViewProfileDTO, PaymentCollectionModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<PaymentCollectionModel, DTOs.PaymentCollection.List.PaymentCollectionListProfileDTO>();

            #endregion
        }
    }
}
