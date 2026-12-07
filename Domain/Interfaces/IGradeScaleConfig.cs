using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.GradeScaleConfig;
using DTOs.GradeScaleConfig;

namespace Interfaces
    {
    public interface IGradeScaleConfig
    {
        Task<Response>GetGradeScaleConfig(Request request);
        Task<List<GradeScaleConfigModel>> GetAllGradeScaleConfig();
        Task<GradeScaleConfigModel?> GetGradeScaleConfigById(Int32 id);
        Task<Response> GetGradeScaleConfig_GradeScaleConfigListProfile(Request request);
        Task<IEnumerable<GradeScaleConfigReferenceResponse>> GetGradeScaleConfigReferencesAsync(Int32 gradescaleconfigId);
        Task<CreationResponseModel<Int32>>CreateGradeScaleConfig(GradeScaleConfigModel gradescaleconfig);
        Task<CreationResponseModel<Int32>>UpdateGradeScaleConfig(GradeScaleConfigModel gradescaleconfig);
        Task<bool>DeleteGradeScaleConfig(Int32 id);
        Task<CreationResponseModel<Int32>>CreateGradeScaleConfigForm(GradeScaleConfigModel gradescaleconfig);
        Task<CreationResponseModel<Int32>>UpdateGradeScaleConfigForm(GradeScaleConfigModel gradescaleconfig);
    }
}
