using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.Designation;
using DTOs.Designation;

namespace Interfaces
    {
    public interface IDesignation
    {
        Task<Response>GetDesignation(Request request);
        Task<List<DesignationModel>> GetAllDesignation();
        Task<DesignationModel?> GetDesignationById(Int32 id);
        Task<Response> GetDesignation_DesignationListProfile(Request request);
        Task<IEnumerable<DesignationReferenceResponse>> GetDesignationReferencesAsync(Int32 designationId);
        Task<CreationResponseModel<Int32>>CreateDesignation(DesignationModel designation);
        Task<CreationResponseModel<Int32>>UpdateDesignation(DesignationModel designation);
        Task<bool>DeleteDesignation(Int32 id);
        Task<CreationResponseModel<Int32>>CreateDesignationForm(DesignationModel designation);
        Task<CreationResponseModel<Int32>>UpdateDesignationForm(DesignationModel designation);
    }
}
