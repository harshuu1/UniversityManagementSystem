using Application.AuditResolver;
using AutoMapper;
using Entities.Models.FeeInvoiceLine;

namespace Mappings.FeeInvoiceLine
{
    public class FeeInvoiceLineProfile : Profile
    {
        public FeeInvoiceLineProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.FeeInvoiceLine.CardView.FeeInvoiceLineCardViewProfileDTO, FeeInvoiceLineModel>()
                .AfterMap<AuditResolver<DTOs.FeeInvoiceLine.CardView.FeeInvoiceLineCardViewProfileDTO, FeeInvoiceLineModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<FeeInvoiceLineModel, DTOs.FeeInvoiceLine.List.FeeInvoiceLineListProfileDTO>();

            #endregion
        }
    }
}
