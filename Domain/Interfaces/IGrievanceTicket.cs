using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.GrievanceTicket;
using DTOs.GrievanceTicket;

namespace Interfaces
    {
    public interface IGrievanceTicket
    {
        Task<Response>GetGrievanceTicket(Request request);
        Task<List<GrievanceTicketModel>> GetAllGrievanceTicket();
        Task<GrievanceTicketModel?> GetGrievanceTicketById(Int32 id);
        Task<Response> GetGrievanceTicket_GrievanceTicketListProfile(Request request);
        Task<IEnumerable<GrievanceTicketReferenceResponse>> GetGrievanceTicketReferencesAsync(Int32 grievanceticketId);
        Task<CreationResponseModel<Int32>>CreateGrievanceTicket(GrievanceTicketModel grievanceticket);
        Task<CreationResponseModel<Int32>>UpdateGrievanceTicket(GrievanceTicketModel grievanceticket);
        Task<bool>DeleteGrievanceTicket(Int32 id);
        Task<CreationResponseModel<Int32>>CreateGrievanceTicketForm(GrievanceTicketModel grievanceticket);
        Task<CreationResponseModel<Int32>>UpdateGrievanceTicketForm(GrievanceTicketModel grievanceticket);
    }
}
