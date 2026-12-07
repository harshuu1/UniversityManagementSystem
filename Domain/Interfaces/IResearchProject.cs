using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ResearchProject;
using DTOs.ResearchProject;

namespace Interfaces
    {
    public interface IResearchProject
    {
        Task<Response>GetResearchProject(Request request);
        Task<List<ResearchProjectModel>> GetAllResearchProject();
        Task<ResearchProjectModel?> GetResearchProjectById(Int32 id);
        Task<Response> GetResearchProject_ResearchProjectListProfile(Request request);
        Task<IEnumerable<ResearchProjectReferenceResponse>> GetResearchProjectReferencesAsync(Int32 researchprojectId);
        Task<CreationResponseModel<Int32>>CreateResearchProject(ResearchProjectModel researchproject);
        Task<CreationResponseModel<Int32>>UpdateResearchProject(ResearchProjectModel researchproject);
        Task<bool>DeleteResearchProject(Int32 id);
        Task<CreationResponseModel<Int32>>CreateResearchProjectForm(ResearchProjectModel researchproject);
        Task<CreationResponseModel<Int32>>UpdateResearchProjectForm(ResearchProjectModel researchproject);
    }
}
