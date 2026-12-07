using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.HostelRoomAllocation;
using DTOs.HostelRoomAllocation;
using Entities.Models.HostelBuilding;

namespace Interfaces
    {
    public interface IHostelRoomAllocation
    {
        Task<Response>GetHostelRoomAllocation(Request request);
        Task<List<HostelRoomAllocationModel>> GetAllHostelRoomAllocation();
        Task<HostelRoomAllocationModel?> GetHostelRoomAllocationById(Int32 id);
        Task<Response> GetHostelRoomAllocation_HostelRoomAllocationListProfile(Request request);
        Task<IEnumerable<HostelRoomAllocationReferenceResponse>> GetHostelRoomAllocationReferencesAsync(Int32 hostelroomallocationId);
        Task<CreationResponseModel<Int32>>CreateHostelRoomAllocation(HostelRoomAllocationModel hostelroomallocation);
        Task<CreationResponseModel<Int32>>UpdateHostelRoomAllocation(HostelRoomAllocationModel hostelroomallocation);
        Task<bool>DeleteHostelRoomAllocation(Int32 id);
        Task<CreationResponseModel<Int32>>CreateHostelRoomAllocationForm(HostelRoomAllocationModel hostelroomallocation);
        Task<CreationResponseModel<Int32>>UpdateHostelRoomAllocationForm(HostelRoomAllocationModel hostelroomallocation);
   Task<IEnumerable<HostelBuildingModel>>  GetHostelBuildingByPlantId(Int32 PlantId);
    }
}
