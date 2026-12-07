using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.Department;
using DTOs.Department;
using Entities.Models.College;

namespace Interfaces
    {
    public interface IDepartment
    {
        Task<Response>GetDepartment(Request request);
        Task<List<DepartmentModel>> GetAllDepartment();
        Task<DepartmentModel?> GetDepartmentById(Int32 id);
        Task<Response> GetDepartment_DepartmentListProfile(Request request);
        Task<IEnumerable<DepartmentReferenceResponse>> GetDepartmentReferencesAsync(Int32 departmentId);
        Task<CreationResponseModel<Int32>>CreateDepartment(DepartmentModel department);
        Task<CreationResponseModel<Int32>>UpdateDepartment(DepartmentModel department);
        Task<bool>DeleteDepartment(Int32 id);
        Task<CreationResponseModel<Int32>>CreateDepartmentForm(DepartmentModel department);
        Task<CreationResponseModel<Int32>>UpdateDepartmentForm(DepartmentModel department);
   Task<IEnumerable<CollegeModel>>  GetCollegeByPlantId(Int32 PlantId);
    }
}
