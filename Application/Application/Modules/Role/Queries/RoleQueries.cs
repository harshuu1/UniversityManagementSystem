using DTOs.Role;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.Role;
using MediatR;

namespace Application.Modules.Role.Queries
{
    // Get Role By Id
    public sealed record GetRoleByIdQuery(int Id) : IRequest<RoleDTO?>;
    // Get Roles by multiple Ids
    public sealed record GetRolesByIdsQuery(List<int> Ids) : IRequest<List<RoleDTO>>;
    // Get All Role (Server Side Pagination) 
    public sealed record  GetRolesQuery(Request Request) : IRequest<Response>;
    // Get role dropdown list
    public sealed record GetRoleDropdownQuery() : IRequest<List<RoleModel>>;
    // Get all roles (without pagination)
    public sealed record GetAllRolesQuery() : IRequest<List<RoleModel>>;
    // Get related role data (permissions, users, etc..)
    public sealed record GetRelatedRoleDataQuery(int RoleId) : IRequest<RelatedRoleDataDto>;
    
}
