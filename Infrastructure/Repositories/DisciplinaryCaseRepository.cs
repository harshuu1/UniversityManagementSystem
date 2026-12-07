using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.DisciplinaryCase;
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
using Application.Modules.DisciplinaryCase.Queries;
using Entities.Models.Auth;

using DTOs.DisciplinaryCase.List;
using Services.Helper;
namespace Repositories
{
    public class DisciplinaryCaseRepository(DbContext context, UserInfo userInfo) : IDisciplinaryCase
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<DisciplinaryCaseModel?> GetDisciplinaryCaseById(Int32  disciplinarycase)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(DisciplinaryCaseSQLQuery.GetById, "DisciplinaryCase", userPlantId) : DisciplinaryCaseSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<DisciplinaryCaseModel?>(sqlById, new { Id = disciplinarycase, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<DisciplinaryCaseModel>> GetAllDisciplinaryCase()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(DisciplinaryCaseSQLQuery.Get, "DisciplinaryCase", userPlantId) : DisciplinaryCaseSQLQuery.Get;
               var result= await connection.QueryAsync<DisciplinaryCaseModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetDisciplinaryCase(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "DisciplinaryCase.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[DisciplinaryCase].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                DisciplinaryCaseSQLQuery.BaseQuery,
                DisciplinaryCaseSQLQuery.CountQuery,
                orderBy: "DisciplinaryCase.Id",
                tableAlias: "DisciplinaryCase",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<DisciplinaryCaseModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetDisciplinaryCase_DisciplinaryCaseListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "DisciplinaryCase.Id",
                ["PlantId_Campus"] = "Campus_alias1.CampusName",
                ["StudentId_StudentProfile"] = "StudentProfile_alias2.FullName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[DisciplinaryCase].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                DisciplinaryCaseSQLQuery.BaseQuery_DisciplinaryCaseListProfile,
                DisciplinaryCaseSQLQuery.CountQuery_DisciplinaryCaseListProfile,
                orderBy: "DisciplinaryCase.Id",
                tableAlias: "DisciplinaryCase",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<DisciplinaryCaseListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateDisciplinaryCase(DisciplinaryCaseModel disciplinarycase)
        {
            disciplinarycase.CREATEDBY = _userInfo.UserId;
            disciplinarycase.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(disciplinarycase, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(DisciplinaryCaseSQLQuery.Create, disciplinarycase);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create DisciplinaryCase" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateDisciplinaryCase(DisciplinaryCaseModel disciplinarycase)
        {
            disciplinarycase.MODIFIEDBY = _userInfo.UserId;
            disciplinarycase.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(DisciplinaryCaseSQLQuery.GetById, "DisciplinaryCase", userPlantId), new { Id = disciplinarycase.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(disciplinarycase, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(DisciplinaryCaseSQLQuery.Update, disciplinarycase);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = disciplinarycase.ID,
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

        public async Task<bool> DeleteDisciplinaryCase(Int32 disciplinarycase)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(DisciplinaryCaseSQLQuery.Delete, "", userPlantId) : DisciplinaryCaseSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = disciplinarycase, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for DisciplinaryCaseForm
        public async Task<CreationResponseModel<Int32>> CreateDisciplinaryCaseForm(DisciplinaryCaseModel disciplinarycase)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(disciplinarycase, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(DisciplinaryCaseSQLQuery.CreateDisciplinaryCaseForm, disciplinarycase);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateDisciplinaryCaseForm(DisciplinaryCaseModel disciplinarycase)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(DisciplinaryCaseSQLQuery.GetById, "DisciplinaryCase", userPlantId), new { Id = disciplinarycase.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(disciplinarycase, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(DisciplinaryCaseSQLQuery.UpdateDisciplinaryCaseForm, disciplinarycase);
             return new CreationResponseModel<Int32>{Id=disciplinarycase.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<DisciplinaryCaseReferenceResponse>> GetDisciplinaryCaseReferencesAsync(Int32 disciplinarycaseId)
        {
            var allResponses = new List<DisciplinaryCaseReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
