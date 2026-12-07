using Application.AuditResolver;
using AutoMapper;
using Entities.Models.EmployeePayroll;

namespace Mappings.EmployeePayroll
{
    public class EmployeePayrollProfile : Profile
    {
        public EmployeePayrollProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.EmployeePayroll.CardView.EmployeePayrollCardViewProfileDTO, EmployeePayrollModel>()
                .AfterMap<AuditResolver<DTOs.EmployeePayroll.CardView.EmployeePayrollCardViewProfileDTO, EmployeePayrollModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<EmployeePayrollModel, DTOs.EmployeePayroll.List.EmployeePayrollListProfileDTO>();

            #endregion
        }
    }
}
