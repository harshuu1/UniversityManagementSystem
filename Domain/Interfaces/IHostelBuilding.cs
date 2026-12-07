using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.HostelBuilding;
using DTOs.HostelBuilding;

namespace Interfaces
    {
    public interface IHostelBuilding
    {
        Task<Response>GetHostelBuilding(Request request);
        Task<List<HostelBuildingModel>> GetAllHostelBuilding();
        Task<HostelBuildingModel?> GetHostelBuildingById(Int32 id);
        Task<Response> GetHostelBuilding_HostelBuildingListProfile(Request request);
        Task<IEnumerable<HostelBuildingReferenceResponse>> GetHostelBuildingReferencesAsync(Int32 hostelbuildingId);
        Task<CreationResponseModel<Int32>>CreateHostelBuilding(HostelBuildingModel hostelbuilding);
        Task<CreationResponseModel<Int32>>UpdateHostelBuilding(HostelBuildingModel hostelbuilding);
        Task<bool>DeleteHostelBuilding(Int32 id);
        Task<CreationResponseModel<Int32>>CreateHostelBuildingForm(HostelBuildingModel hostelbuilding);
        Task<CreationResponseModel<Int32>>UpdateHostelBuildingForm(HostelBuildingModel hostelbuilding);
    }
}
