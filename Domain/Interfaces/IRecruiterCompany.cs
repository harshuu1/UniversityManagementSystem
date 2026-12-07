using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.RecruiterCompany;
using DTOs.RecruiterCompany;

namespace Interfaces
    {
    public interface IRecruiterCompany
    {
        Task<Response>GetRecruiterCompany(Request request);
        Task<List<RecruiterCompanyModel>> GetAllRecruiterCompany();
        Task<RecruiterCompanyModel?> GetRecruiterCompanyById(Int32 id);
        Task<Response> GetRecruiterCompany_RecruiterCompanyListProfile(Request request);
        Task<IEnumerable<RecruiterCompanyReferenceResponse>> GetRecruiterCompanyReferencesAsync(Int32 recruitercompanyId);
        Task<CreationResponseModel<Int32>>CreateRecruiterCompany(RecruiterCompanyModel recruitercompany);
        Task<CreationResponseModel<Int32>>UpdateRecruiterCompany(RecruiterCompanyModel recruitercompany);
        Task<bool>DeleteRecruiterCompany(Int32 id);
        Task<CreationResponseModel<Int32>>CreateRecruiterCompanyForm(RecruiterCompanyModel recruitercompany);
        Task<CreationResponseModel<Int32>>UpdateRecruiterCompanyForm(RecruiterCompanyModel recruitercompany);
    }
}
