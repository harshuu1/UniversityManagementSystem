using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.Campus;
using DTOs.Campus;

namespace Interfaces
    {
    public interface ICampus
    {
        Task<Response>GetCampus(Request request);
        Task<List<CampusModel>> GetAllCampus();
        Task<CampusModel?> GetCampusById(Int32 id);
        Task<Response> GetCampus_CampusListProfile(Request request);
        Task<IEnumerable<CampusReferenceResponse>> GetCampusReferencesAsync(Int32 campusId);
        Task<CreationResponseModel<Int32>>CreateCampus(CampusModel campus);
        Task<CreationResponseModel<Int32>>UpdateCampus(CampusModel campus);
        Task<bool>DeleteCampus(Int32 id);
        Task<CreationResponseModel<Int32>>CreateCampusForm(CampusModel campus);
        Task<CreationResponseModel<Int32>>UpdateCampusForm(CampusModel campus);
    }
}
