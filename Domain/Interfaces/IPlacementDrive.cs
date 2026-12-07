using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.PlacementDrive;
using DTOs.PlacementDrive;

namespace Interfaces
    {
    public interface IPlacementDrive
    {
        Task<Response>GetPlacementDrive(Request request);
        Task<List<PlacementDriveModel>> GetAllPlacementDrive();
        Task<PlacementDriveModel?> GetPlacementDriveById(Int32 id);
        Task<Response> GetPlacementDrive_PlacementDriveListProfile(Request request);
        Task<IEnumerable<PlacementDriveReferenceResponse>> GetPlacementDriveReferencesAsync(Int32 placementdriveId);
        Task<CreationResponseModel<Int32>>CreatePlacementDrive(PlacementDriveModel placementdrive);
        Task<CreationResponseModel<Int32>>UpdatePlacementDrive(PlacementDriveModel placementdrive);
        Task<bool>DeletePlacementDrive(Int32 id);

        // Academicprogram Mapping Methods
        Task DeletePlacementDrive_EligibleProgramsMappingsByPlacementDriveId(Int32 placementdriveId);
        Task SavePlacementDrive_EligibleProgramsMappings(List<PlacementDrive_EligibleProgramsModel> mappings);

        Task<CreationResponseModel<Int32>>CreatePlacementDriveForm(PlacementDriveModel placementdrive);
        Task<CreationResponseModel<Int32>>UpdatePlacementDriveForm(PlacementDriveModel placementdrive);
    }
}
