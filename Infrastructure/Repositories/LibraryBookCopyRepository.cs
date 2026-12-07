using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.LibraryBookCopy;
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
using Application.Modules.LibraryBookCopy.Queries;
using Entities.Models.Auth;

using DTOs.LibraryBookCopy.List;
using Services.Helper;
namespace Repositories
{
    public class LibraryBookCopyRepository(DbContext context, UserInfo userInfo) : ILibraryBookCopy
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<LibraryBookCopyModel?> GetLibraryBookCopyById(Int32  librarybookcopy)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<LibraryBookCopyModel?>(LibraryBookCopySQLQuery.GetById, new { Id = librarybookcopy });


                return result;
        }
        public async Task<List<LibraryBookCopyModel>> GetAllLibraryBookCopy()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<LibraryBookCopyModel>(LibraryBookCopySQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetLibraryBookCopy(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "LibraryBookCopy.Id",
                ["LibraryBookId_LibraryBook"] = "LibraryBook_alias1.BookTitle",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                LibraryBookCopySQLQuery.BaseQuery,
                LibraryBookCopySQLQuery.CountQuery,
                orderBy: "LibraryBookCopy.Id",
                tableAlias: "LibraryBookCopy",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<LibraryBookCopyModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetLibraryBookCopy_LibraryBookCopyListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "LibraryBookCopy.Id",
                ["LibraryBookId_LibraryBook"] = "LibraryBook_alias1.BookTitle",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                LibraryBookCopySQLQuery.BaseQuery_LibraryBookCopyListProfile,
                LibraryBookCopySQLQuery.CountQuery_LibraryBookCopyListProfile,
                orderBy: "LibraryBookCopy.Id",
                tableAlias: "LibraryBookCopy",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<LibraryBookCopyListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateLibraryBookCopy(LibraryBookCopyModel librarybookcopy)
        {
            librarybookcopy.CREATEDBY = _userInfo.UserId;
            librarybookcopy.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(LibraryBookCopySQLQuery.Create, librarybookcopy);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create LibraryBookCopy" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateLibraryBookCopy(LibraryBookCopyModel librarybookcopy)
        {
            librarybookcopy.MODIFIEDBY = _userInfo.UserId;
            librarybookcopy.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(LibraryBookCopySQLQuery.Update, librarybookcopy);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = librarybookcopy.ID,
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

        public async Task<bool> DeleteLibraryBookCopy(Int32 librarybookcopy)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(LibraryBookCopySQLQuery.Delete, new { Id = librarybookcopy });
            return rows > 0;
        }

        #endregion

        #region Post & Put for LibraryBookCopyForm
        public async Task<CreationResponseModel<Int32>> CreateLibraryBookCopyForm(LibraryBookCopyModel librarybookcopy)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(LibraryBookCopySQLQuery.CreateLibraryBookCopyForm, librarybookcopy);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateLibraryBookCopyForm(LibraryBookCopyModel librarybookcopy)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(LibraryBookCopySQLQuery.UpdateLibraryBookCopyForm, librarybookcopy);
             return new CreationResponseModel<Int32>{Id=librarybookcopy.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<LibraryBookCopyReferenceResponse>> GetLibraryBookCopyAllControlReferencesAsync(Int32 librarybookcopyId)
         {
             using var connection = _context.CreateConnection();
             var response = new LibraryBookCopyReferenceResponse
             {
                LibraryBookCopyId = librarybookcopyId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("LibraryCirculation","BookCopyId","LibraryBookCopy","AccessionNumber","Physical Copy (Cascades by Book)","LibraryCirculationForm"),
               ("LibraryCirculation","BookCopyId","LibraryBookCopy","LibraryBookId","Physical Copy (Cascades by Book)","LibraryCirculationForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @librarybookcopyId";

               var values = (await connection.QueryAsync<string>(sql, new { librarybookcopyId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @librarybookcopyId";

               var values = (await connection.QueryAsync<string>(sql, new { librarybookcopyId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<LibraryBookCopyReferenceResponse> { response };
         }
         private static void InitResponseBuckets(LibraryBookCopyReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<LibraryBookCopyReferenceResponse>> GetLibraryBookCopyReferencesAsync(Int32 librarybookcopyId)
        {
            var allResponses = new List<LibraryBookCopyReferenceResponse>();

            var checkboxResponses = await GetLibraryBookCopyAllControlReferencesAsync(librarybookcopyId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetLibraryBookCopyAllControlReferencesAsync(librarybookcopyId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
