using Application.Modules.Role.Queries;
using Dapper;
using DTOs.Role;
using Entities.Models.Auth;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.Role;
using Interfaces;
using Microsoft.Data.SqlClient;
using Services;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class RoleRepository(DbContext context, UserInfo userInfo) : IRole
    {
        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET 

        public async Task<RoleDTO?> GetById(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<RoleDTO>(RoleSQLQuery.GetById, new { Id = id });
        }

        public async Task<IEnumerable<RoleDTO>> GetByIds(List<int> ids)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<RoleDTO>(RoleSQLQuery.GetByIds, new { Ids = ids });
        }

        public async Task<List<RoleModel>> GetRoleDropdown()
        {
            using var connection = _context.CreateConnection();
            return (await connection.QueryAsync<RoleModel>(RoleSQLQuery.GetRoleDropdown)).ToList();
        }

        public async Task<List<RoleModel>> GetAllRoles()
        {
            using var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<RoleModel>(RoleSQLQuery.GetAll);
            return result.ToList();
        }

        public async Task<RelatedRoleDataDto> GetRoleRelatedData(int roleId)
        {
            using var connection = _context.CreateConnection();

            var users = (await connection.QueryAsync<RoleLinkDto>(RoleSQLQuery.GetRoleUsers, new { roleId })).ToList();
            var formPermissions = (await connection.QueryAsync<RoleLinkDto>(RoleSQLQuery.GetRoleFormPermissions, new { roleId })).ToList();
            var menuPermissions = (await connection.QueryAsync<RoleLinkDto>(RoleSQLQuery.GetRoleMenuPermissions, new { roleId })).ToList();
            var reports = (await connection.QueryAsync<RoleLinkDto>(RoleSQLQuery.GetRoleReports, new { roleId })).ToList();

            List<RoleLinkDto> ProcessList(List<RoleLinkDto> list, int maxVisible = 3)
            {
                if (list.Count > maxVisible)
                {
                    int remaining = list.Count - maxVisible;
                    var visibleList = list.Take(maxVisible).ToList();
                    visibleList.Add(new RoleLinkDto
                    {
                        Name = $"+{remaining} more...",
                        Type = list.First().Type
                    });
                    return visibleList;
                }
                return list;
            }

            return new RelatedRoleDataDto
            {
                Users = ProcessList(users),
                FormPermissions = ProcessList(formPermissions),
                MenuPermissions = ProcessList(menuPermissions),
                Report = ProcessList(reports)
            };
        }

        /// Determines whether a Role with the given name already exists.
        public async Task<bool> IsRoleExistsAsync(string name, int id)
        {
            using var connection = _context.CreateConnection();

            int count = await connection.ExecuteScalarAsync<int>(RoleSQLQuery.CheckRoleExists, new { Name = name, Id = id });

            return count > 0;
        }

        #endregion

        #region POST & PUT

        public async Task<Response> GetPagedListAsync(Request request)
       {
            var fieldMappins = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["dashboardProfileName"] = "D.Name",
                ["name"] = "R.name"
            };
            string sql = GridQueryBuilder.BuildGetAllQuery(request, RoleSQLQuery.BaseQuery, RoleSQLQuery.CountQuery,orderBy:"R.Id",fieldMappings:fieldMappins);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<RoleGridDTO>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        public async Task<int> Create(RoleModel role)
        {
            using var connection = _context.CreateConnection();
            connection.Open(); 

            using var transaction = connection.BeginTransaction();
            try
            {
                role.CREATEDDATE = DateTime.UtcNow;
                role.CREATEDBY = _userInfo.UserId;

                var newRoleId = await connection.ExecuteScalarAsync<int>(
                    RoleSQLQuery.Create,
                    role,
                    transaction);

                if (newRoleId <= 0)
                    return 0;

                if (role.DashboardProfileId > 0)
                {
                    var sourceRoleId = await connection.ExecuteScalarAsync<int?>(
                     RoleSQLQuery.GetSourceRoleIdForDashboard,
                     new { role.DashboardProfileId },
                     transaction);


                    if (sourceRoleId.HasValue)
                    {
                        await connection.ExecuteAsync(
                            RoleSQLQuery.CloneTilesFromExistingRole,
                            new { NewRoleId = newRoleId, role.DashboardProfileId, SourceRoleId = sourceRoleId, CreatedBy = role.CREATEDBY },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(
                            RoleSQLQuery.CloneTilesFromBaseDashboard,
                            new { NewRoleId = newRoleId, role.DashboardProfileId, CreatedBy = role.CREATEDBY },
                            transaction);
                    }
                }

                transaction.Commit();
                return newRoleId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> Update(RoleModel role)
        {
            if (role.ID == 1)
            {
                role.Name = "SuperAdmin";
            }

            using var connection = (SqlConnection)_context.CreateConnection();
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                var currentRole = await connection.QueryFirstOrDefaultAsync<RoleModel>(
                    RoleSQLQuery.GetCurrentRoleDetails,
                    new { Id = role.ID },
                    transaction) ?? throw new ApplicationException("Role not found.");

                bool isAdminStatusChanging = currentRole.IsAdministrator && !role.IsAdministrator;
                bool isDashboardProfileChanged = currentRole.DashboardProfileId != role.DashboardProfileId;

                role.MODIFIEDDATE = DateTime.UtcNow;
                role.MODIFIEDBY = _userInfo.UserId;

                await connection.ExecuteAsync(
                    RoleSQLQuery.UpdateRoleInfo,
                    role,
                    transaction);

                //  OLD BEHAVIOR: ALWAYS DELETE & RECLONE
                if (isDashboardProfileChanged && role.DashboardProfileId > 0)
                {
                    await connection.ExecuteAsync(
                        RoleSQLQuery.DeleteTilesByRoleId,
                        new { RoleId = role.ID },
                        transaction);

                    var sourceRoleId = await connection.ExecuteScalarAsync<int?>(
                        RoleSQLQuery.GetSourceRoleIdForDashboard,
                        new { role.DashboardProfileId },
                        transaction);

                    if (sourceRoleId.HasValue)
                    {
                        await connection.ExecuteAsync(
                            RoleSQLQuery.CloneTilesFromExistingRole,
                            new
                            {
                                NewRoleId = role.ID,
                                role.DashboardProfileId,
                                SourceRoleId = sourceRoleId.Value,
                                CreatedBy = role.MODIFIEDBY
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(
                            RoleSQLQuery.CloneTilesFromBaseDashboard,
                            new
                            {
                                NewRoleId = role.ID,
                                role.DashboardProfileId,
                                CreatedBy = role.MODIFIEDBY
                            },
                            transaction);
                    }
                }

                if (role.IsAdministrator)
                {
                    await connection.ExecuteAsync(RoleSQLQuery.DeleteFormPermissions, new { RoleId = role.ID }, transaction);
                    await connection.ExecuteAsync(RoleSQLQuery.DeleteMenuPermissions, new { RoleId = role.ID }, transaction);
                }

                if (isAdminStatusChanging)
                {
                    await connection.ExecuteAsync(RoleSQLQuery.DeleteUserTokens, new { RoleId = role.ID }, transaction);
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }


        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();

            if (connection.State == System.Data.ConnectionState.Closed)
                connection.Open();

            using var transaction = connection.BeginTransaction();
            try
            {
                await connection.ExecuteAsync(
                    RoleSQLQuery.NullifyTileRole,
                    new { Id = id },
                    transaction);

                int res = await connection.ExecuteAsync(
                    RoleSQLQuery.DeleteRole,
                    new { Id = id },
                    transaction);

                transaction.Commit();

                return res > 0;
            }
            catch (Exception)
            {
                transaction.Rollback();
                return false;
            }
        }

        #endregion
    }
}

