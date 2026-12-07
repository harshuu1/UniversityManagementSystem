using System.Data;
using Application.Modules.PdfReportConfiguration.Queries;
using Dapper;
using DTOs.PdfReportConfiguration;
using Entities.Models.PdfReportConfiguration;
using Entities.Models.Request;
using Entities.Models.Response;
using iText.Forms;
using iText.Kernel.Pdf;
using Microsoft.AspNetCore.Hosting;
using Services;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class PdfReportConfigurationRepository(DbContext context, IWebHostEnvironment env, FileService fileService) : IPdfReportConfiguration
    {
        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IWebHostEnvironment _env = env;
        private readonly FileService _fileService = fileService;

        #endregion

        #region EXISTS

        public async Task<bool> ExistsByName(CheckDuplicatePRCDto PRC)
        {
            bool isUpdate = PRC.Id > 0;
            using var conn = _context.CreateConnection();
            string query = isUpdate
                ? PdfReportConfigurationSQLQuery.DuplicateCheck_Update
                : PdfReportConfigurationSQLQuery.ExistsByName;
            var count = await conn.ExecuteScalarAsync<int>(query, new { PRC.Name, PRC.Id });
            return count > 0;
        }

        #endregion

        #region GET

        public async Task<IEnumerable<PdfReportDto>> GetAll()
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<PdfReportDto>(PdfReportConfigurationSQLQuery.GetAll);
        }

        public async Task<PRCDto?> GetById(int id)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<PRCDto>(
                PdfReportConfigurationSQLQuery.GetById,
                new { id });
        }

        public async Task<Response> GetPagedListAsync(Request request)
        {
            var fieldMappings = new Dictionary<string, string>
            {
                ["id"] = "prc.ID",
                ["name"] = "prc.Name",
                ["uploadReportPath"] = "prc.UploadReport"
            };

            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PdfReportConfigurationSQLQuery.BaseQuery,
                PdfReportConfigurationSQLQuery.CountQuery,
                "prc.ID",
                "prc",
                fieldMappings);

            using var conn = _context.CreateConnection();
            using var multi = await conn.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<PRCGridDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        #endregion

        #region CREATE

        public async Task<int> Create(PdfReportConfigurationModel model)
        {
            using var conn = _context.CreateConnection();
            return await conn.QuerySingleAsync<int>(
                PdfReportConfigurationSQLQuery.InsertConfiguration,
                model);
        }

        #endregion

        #region UPDATE

        public async Task<bool> Update(PdfReportConfigurationModel model)
        {
            using var conn = _context.CreateConnection();
            var sql = string.IsNullOrWhiteSpace(model.UploadReportPath)
                ? PdfReportConfigurationSQLQuery.UpdateWithoutUpload
                : PdfReportConfigurationSQLQuery.UpdateWithUpload;
            return await conn.ExecuteAsync(sql, model) > 0;
        }

        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var conn = _context.CreateConnection();
            return await conn.ExecuteAsync(
                PdfReportConfigurationSQLQuery.DeleteConfiguration,
                new { id }) > 0;
        }

        #endregion

        #region CONTROL MAPPING
        public async Task<bool> SaveMapping(PRCDto dto)
        {
            using var conn = _context.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            await conn.ExecuteAsync(PdfReportConfigurationSQLQuery.InsertMapping, dto, tran);
            tran.Commit();
            return true;
        }
        public async Task<IEnumerable<PRCMappingDto>> GetMappings(int reportId)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<PRCMappingDto>(
                PdfReportConfigurationSQLQuery.GetMappingByReportId,
                new { ReportId = reportId });
        }

        public async Task<bool> DeleteMapping(int id)
        {
            using var conn = _context.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                await conn.ExecuteAsync(PdfReportConfigurationSQLQuery.DeleteFieldMappingsByReportId, new { ReportId = id }, tran);
                await conn.ExecuteAsync(PdfReportConfigurationSQLQuery.DeleteControlMappingByReportId, new { ReportId = id }, tran);
                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        #endregion

        #region FIELD MAPPING

        public async Task<int> SaveFieldMapping(PRCMappingDto dto)
        {
            using var conn = _context.CreateConnection();
            return await conn.QuerySingleAsync<int>(PdfReportConfigurationSQLQuery.InsertFieldMapping, dto);
        }

        public async Task<IEnumerable<PRCMappingDto>> GetFieldMappingsByTab(int reportId, int tabIndex, int? detailEntityId, int? detailQueryId)
        {
            using var conn = _context.CreateConnection();

            return await conn.QueryAsync<PRCMappingDto>(
                PdfReportConfigurationSQLQuery.GetFieldMappingByTab,
                new
                {
                    ReportId = reportId,
                    TabIndex = tabIndex,
                    DetailEntityId = detailEntityId,
                    DetailQueryId = detailQueryId
                });
        }

        public async Task<IEnumerable<PRCMappingDto>> GetAllFieldMappings(int reportId)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<PRCMappingDto>(
                PdfReportConfigurationSQLQuery.GetAllFieldMappings,
                new { ReportId = reportId });
        }

        public async Task<bool> DeleteFieldMapping(int id)
        {
            using var conn = _context.CreateConnection();
            return await conn.ExecuteAsync(
                PdfReportConfigurationSQLQuery.DeleteFieldMapping,
                new { Id = id }) > 0;
        }

        public async Task<Response> GetFieldMappingsPagedAsync(FieldMappingRequest request)
        {
            //  Map frontend field names to actual SQL column names
            var fieldMappings = new Dictionary<string, string>
            {
                ["pdfFieldName"] = "m.PdfFieldName",
                ["tableFieldName"] = "f.Name",           //  actual column not alias
                ["queryFieldName"] = "m.QueryFieldName"
            };

            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PdfReportConfigurationSQLQuery.FieldMappingBaseQuery,
                PdfReportConfigurationSQLQuery.FieldMappingCountQuery,
                "m.ID",
                "m",
                fieldMappings);   //  pass field mappings like GetPagedListAsync does

            using var conn = _context.CreateConnection();
            using var multi = await conn.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<PRCMappingDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        public async Task<IEnumerable<PdfFieldDto>> GetPdfFields(int reportId)
        {
            using var conn = _context.CreateConnection();

            //  Fetch BOTH paths
            var row = await conn.QueryFirstOrDefaultAsync(
                PdfReportConfigurationSQLQuery.GetPdfFilePaths,
                new { ReportId = reportId }
            );

            if (row == null)
                return Enumerable.Empty<PdfFieldDto>();

            //  Build list of both files
            var fileNames = new List<string>();

            string? uploadReport = row.UploadReport;
            string? continuationReport = row.ContinuationReportFilePath;

            if (!string.IsNullOrWhiteSpace(uploadReport))
                fileNames.Add(uploadReport);

            if (!string.IsNullOrWhiteSpace(continuationReport))
                fileNames.Add(continuationReport);

            if (!fileNames.Any())
                return Enumerable.Empty<PdfFieldDto>();

            var fields = new List<PdfFieldDto>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int index = 1;

            foreach (var fileName in fileNames)
            {
                var fullPath = _fileService.GetFullPath("Pdf Report", fileName);

                if (!File.Exists(fullPath))
                    continue; // skip missing

                try
                {
                    using var reader = new PdfReader(fullPath);
                    using var pdfDoc = new PdfDocument(reader);

                    var form = PdfAcroForm.GetAcroForm(pdfDoc, false);
                    var formFields = form?.GetAllFormFields();

                    if (formFields != null && formFields.Any())
                    {
                        foreach (var field in formFields)
                        {
                            if (seen.Add(field.Key))
                            {
                                fields.Add(new PdfFieldDto
                                {
                                    FieldId = index++,
                                    FieldName = field.Key,
                                    TableFieldName = field.Key
                                });
                            }
                        }
                    }
                    else
                    {
                        // Fallback - text extraction
                        var pdfBytes = await File.ReadAllBytesAsync(fullPath);
                        var pdfText = System.Text.Encoding.Latin1.GetString(pdfBytes);
                        var matches = System.Text.RegularExpressions.Regex.Matches(
                            pdfText, @"([A-Za-z0-9\s]{2,30})\s*:");

                        foreach (System.Text.RegularExpressions.Match match in matches)
                        {
                            var fieldName = match.Groups[1].Value.Trim();
                            if (!string.IsNullOrWhiteSpace(fieldName) && seen.Add(fieldName))
                            {
                                fields.Add(new PdfFieldDto
                                {
                                    FieldId = index++,
                                    FieldName = fieldName,
                                    TableFieldName = fieldName
                                });
                            }
                        }
                    }
                }
                catch { continue; }
            }

            return fields.OrderBy(f => f.FieldName);
        }

        #endregion

        #region TABLE FIELDS

        public async Task<IEnumerable<PdfFieldDto>> GetTableFields(int tableId)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<PdfFieldDto>(
                PdfReportConfigurationSQLQuery.GetTableFields,
                new { tableId });
        }

        #endregion

    }
}