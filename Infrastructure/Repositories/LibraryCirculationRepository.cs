using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.LibraryCirculation;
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
using Application.Modules.LibraryCirculation.Queries;
using Entities.Models.Auth;
using Entities.Models.LibraryBookCopy;

using DTOs.LibraryCirculation.List;
using Services.Helper;
namespace Repositories
{
    public class LibraryCirculationRepository(DbContext context, UserInfo userInfo) : ILibraryCirculation
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region LibraryBookCopyDropDown Method
        public async Task<IEnumerable<LibraryBookCopyModel>>  GetLibraryBookCopyByLibraryBookId(Int32 LibraryBookId)
        {

            using var connection = _context.CreateConnection();
                return await connection.QueryAsync<LibraryBookCopyModel>(LibraryCirculationSQLQuery.LibraryBookCopybyLibraryBook, new {LibraryBookId});
        }
            #endregion

        #region GET

        public async Task<LibraryCirculationModel?> GetLibraryCirculationById(Int32  librarycirculation)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<LibraryCirculationModel?>(LibraryCirculationSQLQuery.GetById, new { Id = librarycirculation });


                return result;
        }
        public async Task<List<LibraryCirculationModel>> GetAllLibraryCirculation()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<LibraryCirculationModel>(LibraryCirculationSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetLibraryCirculation(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "LibraryCirculation.Id",
                ["LibraryBookId_LibraryBook"] = "LibraryBook_alias1.BookTitle",
                ["BookCopyId_LibraryBookCopy"] = "LibraryBookCopy_alias2.AccessionNumber",
                ["StudentId_StudentProfile"] = "StudentProfile_alias3.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                LibraryCirculationSQLQuery.BaseQuery,
                LibraryCirculationSQLQuery.CountQuery,
                orderBy: "LibraryCirculation.Id",
                tableAlias: "LibraryCirculation",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<LibraryCirculationModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetLibraryCirculation_LibraryCirculationListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "LibraryCirculation.Id",
                ["LibraryBookId_LibraryBook"] = "LibraryBook_alias1.BookTitle",
                ["BookCopyId_LibraryBookCopy"] = "LibraryBookCopy_alias2.AccessionNumber",
                ["StudentId_StudentProfile"] = "StudentProfile_alias3.FullName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                LibraryCirculationSQLQuery.BaseQuery_LibraryCirculationListProfile,
                LibraryCirculationSQLQuery.CountQuery_LibraryCirculationListProfile,
                orderBy: "LibraryCirculation.Id",
                tableAlias: "LibraryCirculation",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<LibraryCirculationListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateLibraryCirculation(LibraryCirculationModel librarycirculation)
        {
            librarycirculation.CREATEDBY = _userInfo.UserId;
            librarycirculation.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(LibraryCirculationSQLQuery.Create, librarycirculation);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create LibraryCirculation" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateLibraryCirculation(LibraryCirculationModel librarycirculation)
        {
            librarycirculation.MODIFIEDBY = _userInfo.UserId;
            librarycirculation.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(LibraryCirculationSQLQuery.Update, librarycirculation);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = librarycirculation.ID,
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

        public async Task<bool> DeleteLibraryCirculation(Int32 librarycirculation)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(LibraryCirculationSQLQuery.Delete, new { Id = librarycirculation });
            return rows > 0;
        }

        #endregion

        #region Post & Put for LibraryCirculationForm
        public async Task<CreationResponseModel<Int32>> CreateLibraryCirculationForm(LibraryCirculationModel librarycirculation)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(LibraryCirculationSQLQuery.CreateLibraryCirculationForm, librarycirculation);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateLibraryCirculationForm(LibraryCirculationModel librarycirculation)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(LibraryCirculationSQLQuery.UpdateLibraryCirculationForm, librarycirculation);
             return new CreationResponseModel<Int32>{Id=librarycirculation.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<LibraryCirculationReferenceResponse>> GetLibraryCirculationAllControlReferencesAsync(Int32 librarycirculationId)
         {
             using var connection = _context.CreateConnection();
             var response = new LibraryCirculationReferenceResponse
             {
                LibraryCirculationId = librarycirculationId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("LibraryCirculation","BookCopyId","LibraryCirculation","LibraryBookId","Physical Copy (Cascades by Book)","LibraryCirculationForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @librarycirculationId";

               var values = (await connection.QueryAsync<string>(sql, new { librarycirculationId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @librarycirculationId";

               var values = (await connection.QueryAsync<string>(sql, new { librarycirculationId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<LibraryCirculationReferenceResponse> { response };
         }
         private static void InitResponseBuckets(LibraryCirculationReferenceResponse response,string formName,string uiLabel)
         {
             if (!response.ChildTableNames.Contains(formName))
               response.ChildTableNames.Add(formName);

             if (!response.ParentFieldByTable.ContainsKey(formName))
               response.ParentFieldByTable[formName] = new List<string>();

             if (!response.ParentFieldByTable[formName].Contains(uiLabel))
               response.ParentFieldByTable[formName].Add(uiLabel);

             if (!response.NamesByTable.ContainsKey(formName))
               response.NamesByTable[formName] = new List<string>();
         }
        public async Task<IEnumerable<LibraryCirculationReferenceResponse>> GetLibraryCirculationReferencesAsync(Int32 librarycirculationId)
        {
            var allResponses = new List<LibraryCirculationReferenceResponse>();

            var checkboxResponses = await GetLibraryCirculationAllControlReferencesAsync(librarycirculationId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetLibraryCirculationAllControlReferencesAsync(librarycirculationId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
