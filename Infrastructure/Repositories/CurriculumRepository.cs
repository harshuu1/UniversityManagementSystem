using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.Curriculum;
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
using Application.Modules.Curriculum.Queries;
using Entities.Models.Auth;

using DTOs.Curriculum.List;
using Services.Helper;
namespace Repositories
{
    public class CurriculumRepository(DbContext context, UserInfo userInfo) : ICurriculum
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<CurriculumModel?> GetCurriculumById(Int32  curriculum)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<CurriculumModel?>(CurriculumSQLQuery.GetById, new { Id = curriculum });


                return result;
        }
        public async Task<List<CurriculumModel>> GetAllCurriculum()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<CurriculumModel>(CurriculumSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetCurriculum(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "Curriculum.Id",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias1.ProgramName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CurriculumSQLQuery.BaseQuery,
                CurriculumSQLQuery.CountQuery,
                orderBy: "Curriculum.Id",
                tableAlias: "Curriculum",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<CurriculumModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetCurriculum_CurriculumListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "Curriculum.Id",
                ["ProgramId_AcademicProgram"] = "AcademicProgram_alias1.ProgramName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CurriculumSQLQuery.BaseQuery_CurriculumListProfile,
                CurriculumSQLQuery.CountQuery_CurriculumListProfile,
                orderBy: "Curriculum.Id",
                tableAlias: "Curriculum",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<CurriculumListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateCurriculum(CurriculumModel curriculum)
        {
            curriculum.CREATEDBY = _userInfo.UserId;
            curriculum.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(CurriculumSQLQuery.Create, curriculum);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create Curriculum" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateCurriculum(CurriculumModel curriculum)
        {
            curriculum.MODIFIEDBY = _userInfo.UserId;
            curriculum.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(CurriculumSQLQuery.Update, curriculum);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = curriculum.ID,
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

        public async Task<bool> DeleteCurriculum(Int32 curriculum)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(CurriculumSQLQuery.Delete, new { Id = curriculum });
            return rows > 0;
        }

        #endregion

        #region Post & Put for CurriculumForm
        public async Task<CreationResponseModel<Int32>> CreateCurriculumForm(CurriculumModel curriculum)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(CurriculumSQLQuery.CreateCurriculumForm, curriculum);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateCurriculumForm(CurriculumModel curriculum)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(CurriculumSQLQuery.UpdateCurriculumForm, curriculum);
             return new CreationResponseModel<Int32>{Id=curriculum.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<CurriculumReferenceResponse>> GetCurriculumReferencesAsync(Int32 curriculumId)
        {
            var allResponses = new List<CurriculumReferenceResponse>();

            var ParentchildReference = await  GetCurriculumParentChildReferencesAsync(curriculumId);
            if (ParentchildReference != null && ParentchildReference.Any())
            allResponses.AddRange(ParentchildReference);

            return allResponses;
        }

          private async Task<IEnumerable<CurriculumReferenceResponse>> GetCurriculumParentChildReferencesAsync(Int32 curriculumId,bool showAll = false) 
          {
               using var connection = _context.CreateConnection();

              var response = new CurriculumReferenceResponse()
              {
                  ParentIdColumn = curriculumId,
                   ChildTableNames = new List<string>(),
                   NamesByTable = new Dictionary<string, List<string>>(),
                   MoreCountByTable = new Dictionary<string, int>(),
                   DisplayColumnByTable = new Dictionary<string, string>(),
              };
               var childTableMappings = new List<(string TableName,string ForeignKey,string FormName,string DisplayColumn,string UiDisplayName)>
               {
               };
               foreach (var child in childTableMappings)
               {
                   string cleanFormName = new string(child.FormName.Where(c => !char.IsWhiteSpace(c)).ToArray());

                   string sql = $@"SELECT [{child.DisplayColumn}] FROM [app].[{child.TableName}] WHERE [{child.ForeignKey}] = @ParentIdColumn AND [{child.DisplayColumn}] IS NOT NULL";

                   var records = (await connection.QueryAsync<string>(sql,new { ParentIdColumn = curriculumId })).Where(v => !string.IsNullOrWhiteSpace(v)).ToList();

                   if (!records.Any())
                       continue;

                   response.HasChildReferences = true;
                   if (!response.ChildTableNames.Contains(cleanFormName))
                       response.ChildTableNames.Add(cleanFormName);

                   response.DisplayColumnByTable.TryAdd(cleanFormName, child.UiDisplayName);
                   response.NamesByTable.TryAdd(cleanFormName, new List<string>());
                   response.NamesByTable[cleanFormName].AddRange(records);

                   if (!showAll && response.NamesByTable[cleanFormName].Count > 3)
                   {
                      int remaining = response.NamesByTable[cleanFormName].Count - 3;
                      response.MoreCountByTable[cleanFormName] = remaining;
                      response.MoreCountByTable[cleanFormName] = remaining;

                      var visible = response.NamesByTable[cleanFormName].Take(3).ToList();
                      visible.Add($"+{remaining} more...");
                      response.NamesByTable[cleanFormName] = visible;
                   }
               }
         return new List<CurriculumReferenceResponse> { response };
      }

    #endregion
    }
}
