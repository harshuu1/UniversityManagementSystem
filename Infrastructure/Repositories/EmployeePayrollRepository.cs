using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.EmployeePayroll;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models.AppUser;
using Entities.Models.Request;
using Entities.Models.Response;
using static DapperDB.DapperDbContext;
using Interfaces;
using System.Text;
using Services;
using Application.Modules.EmployeePayroll.Queries;
using Entities.Models.Auth;

using DTOs.EmployeePayroll.List;
using Services.Helper;
namespace Repositories
{
    public class EmployeePayrollRepository(DbContext context, UserInfo userInfo) : IEmployeePayroll
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<EmployeePayrollModel?> GetEmployeePayrollById(Int32  employeepayroll)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(EmployeePayrollSQLQuery.GetById, "EmployeePayroll", userPlantId) : EmployeePayrollSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<EmployeePayrollModel?>(sqlById, new { Id = employeepayroll, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<EmployeePayrollModel>> GetAllEmployeePayroll()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(EmployeePayrollSQLQuery.Get, "EmployeePayroll", userPlantId) : EmployeePayrollSQLQuery.Get;
               var result= await connection.QueryAsync<EmployeePayrollModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetEmployeePayroll(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "EmployeePayroll.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["FacultyOrStaffId_FacultyMember"] = "FacultyMember_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[EmployeePayroll].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                EmployeePayrollSQLQuery.BaseQuery,
                EmployeePayrollSQLQuery.CountQuery,
                orderBy: "EmployeePayroll.Id",
                tableAlias: "EmployeePayroll",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<EmployeePayrollModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetEmployeePayroll_EmployeePayrollListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "EmployeePayroll.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["FacultyOrStaffId_FacultyMember"] = "FacultyMember_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[EmployeePayroll].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                EmployeePayrollSQLQuery.BaseQuery_EmployeePayrollListProfile,
                EmployeePayrollSQLQuery.CountQuery_EmployeePayrollListProfile,
                orderBy: "EmployeePayroll.Id",
                tableAlias: "EmployeePayroll",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<EmployeePayrollListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateEmployeePayroll(EmployeePayrollModel employeepayroll)
        {
            employeepayroll.CREATEDBY = _userInfo.UserId;
            employeepayroll.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(employeepayroll, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(EmployeePayrollSQLQuery.Create, employeepayroll);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create EmployeePayroll" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateEmployeePayroll(EmployeePayrollModel employeepayroll)
        {
            employeepayroll.MODIFIEDBY = _userInfo.UserId;
            employeepayroll.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(EmployeePayrollSQLQuery.GetById, "EmployeePayroll", userPlantId), new { Id = employeepayroll.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(employeepayroll, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(EmployeePayrollSQLQuery.Update, employeepayroll);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = employeepayroll.ID,
                    Message = "Updated and actions applied successfully"
                };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update the student. Please check if the ID is valid" };

            }
        }

        #endregion

        #region DELETE

        public async Task<bool> DeleteEmployeePayroll(Int32 employeepayroll)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(EmployeePayrollSQLQuery.Delete, "", userPlantId) : EmployeePayrollSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = employeepayroll, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for EmployeePayrollForm
        public async Task<CreationResponseModel<Int32>> CreateEmployeePayrollForm(EmployeePayrollModel employeepayroll)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(employeepayroll, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(EmployeePayrollSQLQuery.CreateEmployeePayrollForm, employeepayroll);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateEmployeePayrollForm(EmployeePayrollModel employeepayroll)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(EmployeePayrollSQLQuery.GetById, "EmployeePayroll", userPlantId), new { Id = employeepayroll.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(employeepayroll, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(EmployeePayrollSQLQuery.UpdateEmployeePayrollForm, employeepayroll);
             return new CreationResponseModel<Int32>{Id=employeepayroll.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<EmployeePayrollReferenceResponse>> GetEmployeePayrollReferencesAsync(Int32 employeepayrollId)
        {
            var allResponses = new List<EmployeePayrollReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
