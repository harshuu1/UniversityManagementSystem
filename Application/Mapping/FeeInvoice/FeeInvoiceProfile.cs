using Application.AuditResolver;
using AutoMapper;
using Entities.Models.FeeInvoice;

namespace Mappings.FeeInvoice
{
    public class FeeInvoiceProfile : Profile
    {
        public FeeInvoiceProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.FeeInvoice.CardView.FeeInvoiceCardViewProfileDTO, FeeInvoiceModel>()
                .AfterMap<AuditResolver<DTOs.FeeInvoice.CardView.FeeInvoiceCardViewProfileDTO, FeeInvoiceModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<FeeInvoiceModel, DTOs.FeeInvoice.List.FeeInvoiceListProfileDTO>();

            #endregion
        }
    }
}
