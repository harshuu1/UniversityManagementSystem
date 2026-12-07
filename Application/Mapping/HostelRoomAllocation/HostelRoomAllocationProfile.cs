using Application.AuditResolver;
using AutoMapper;
using Entities.Models.HostelRoomAllocation;

namespace Mappings.HostelRoomAllocation
{
    public class HostelRoomAllocationProfile : Profile
    {
        public HostelRoomAllocationProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.HostelRoomAllocation.CardView.HostelRoomAllocationCardViewProfileDTO, HostelRoomAllocationModel>()
                .AfterMap<AuditResolver<DTOs.HostelRoomAllocation.CardView.HostelRoomAllocationCardViewProfileDTO, HostelRoomAllocationModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<HostelRoomAllocationModel, DTOs.HostelRoomAllocation.List.HostelRoomAllocationListProfileDTO>();

            #endregion
        }
    }
}
