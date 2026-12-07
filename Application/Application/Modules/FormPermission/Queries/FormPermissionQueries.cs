using DTOs.FormPermission;
using Entities.Models.FormPermission;
using MediatR;

namespace Application.Modules.FormPermission.Queries
{
    public class FormPermissionQueries
    {
        // Get FormPermission by Role ID
        public sealed record GetFormPermissionByRoleIdQuery(int RoleId) : IRequest<List<FormPermissionDto>>;

        // Get FormPermission by Role and Form
        public sealed record GetFormPermissionByRoleAndFormQuery(int RoleId, int FormId) : IRequest<FormPermissionModel>;

        // Get All Forms
        public sealed record GetAllFormsQuery() : IRequest<List<FormPermissionModel>>;

        // Get All Form Permissions
        public sealed record GetAllFormPermissionsQuery() : IRequest<List<FormPermissionModel>>;
    }
}