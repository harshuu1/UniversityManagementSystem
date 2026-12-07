using Application.AuditResolver;
using AutoMapper;
using Entities.Models.Department;

namespace Mappings.Department
{
    public class DepartmentProfile : Profile
    {
        public DepartmentProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.Department.CardView.DepartmentCardViewProfileDTO, DepartmentModel>()
                .AfterMap<AuditResolver<DTOs.Department.CardView.DepartmentCardViewProfileDTO, DepartmentModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<DepartmentModel, DTOs.Department.List.DepartmentListProfileDTO>();

            #endregion
        }
    }
}
