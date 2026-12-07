using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.EmployeePayroll;
using DTOs.EmployeePayroll;

namespace Interfaces
    {
    public interface IEmployeePayroll
    {
        Task<Response>GetEmployeePayroll(Request request);
        Task<List<EmployeePayrollModel>> GetAllEmployeePayroll();
        Task<EmployeePayrollModel?> GetEmployeePayrollById(Int32 id);
        Task<Response> GetEmployeePayroll_EmployeePayrollListProfile(Request request);
        Task<IEnumerable<EmployeePayrollReferenceResponse>> GetEmployeePayrollReferencesAsync(Int32 employeepayrollId);
        Task<CreationResponseModel<Int32>>CreateEmployeePayroll(EmployeePayrollModel employeepayroll);
        Task<CreationResponseModel<Int32>>UpdateEmployeePayroll(EmployeePayrollModel employeepayroll);
        Task<bool>DeleteEmployeePayroll(Int32 id);
        Task<CreationResponseModel<Int32>>CreateEmployeePayrollForm(EmployeePayrollModel employeepayroll);
        Task<CreationResponseModel<Int32>>UpdateEmployeePayrollForm(EmployeePayrollModel employeepayroll);
    }
}
