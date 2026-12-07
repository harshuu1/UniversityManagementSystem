using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.AccreditationFramework;
using DTOs.AccreditationFramework;

namespace Interfaces
    {
    public interface IAccreditationFramework
    {
        Task<Response>GetAccreditationFramework(Request request);
        Task<List<AccreditationFrameworkModel>> GetAllAccreditationFramework();
        Task<AccreditationFrameworkModel?> GetAccreditationFrameworkById(Int32 id);
        Task<Response> GetAccreditationFramework_AccreditationFrameworkListProfile(Request request);
        Task<IEnumerable<AccreditationFrameworkReferenceResponse>> GetAccreditationFrameworkReferencesAsync(Int32 accreditationframeworkId);
        Task<CreationResponseModel<Int32>>CreateAccreditationFramework(AccreditationFrameworkModel accreditationframework);
        Task<CreationResponseModel<Int32>>UpdateAccreditationFramework(AccreditationFrameworkModel accreditationframework);
        Task<bool>DeleteAccreditationFramework(Int32 id);
        Task<CreationResponseModel<Int32>>CreateAccreditationFrameworkForm(AccreditationFrameworkModel accreditationframework);
        Task<CreationResponseModel<Int32>>UpdateAccreditationFrameworkForm(AccreditationFrameworkModel accreditationframework);
    }
}
