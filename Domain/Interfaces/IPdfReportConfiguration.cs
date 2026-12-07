using DTOs.PdfReportConfiguration;
using Entities.Models.PdfReportConfiguration;
using Entities.Models.Request;
using Entities.Models.Response;

public interface IPdfReportConfiguration
{
    // EXISTS
    Task<bool> ExistsByName(CheckDuplicatePRCDto PRC);
    // GET
    Task<PRCDto?> GetById(int id);
    Task<Response> GetPagedListAsync(Request req);
    // CREATE 
    Task<int>Create(PdfReportConfigurationModel model);
    // UPDATE
    Task<bool>Update(PdfReportConfigurationModel model);
    // DELETE
    Task<bool>Delete(int id);
    // CONTROL SaveMapping
    Task<bool> SaveMapping(PRCDto dto);
    //GetMappings
    Task<IEnumerable<PRCMappingDto>> GetMappings(int reportId);
    //DeleteMapping
    Task<bool> DeleteMapping(int id);
    // FIELD MAPPING
    Task<int> SaveFieldMapping(PRCMappingDto dto);
    // GetFieldMappingsByTab
    Task<IEnumerable<PRCMappingDto>> GetFieldMappingsByTab( int reportId, int tabIndex, int? detailEntityId,int? detailQueryId);
    //GetAllFieldMappings
    Task<IEnumerable<PRCMappingDto>> GetAllFieldMappings(int reportId);
    //DeleteFieldMapping
    Task<bool> DeleteFieldMapping(int id);
    //GetPdfFields
    Task<IEnumerable<PdfFieldDto>> GetPdfFields(int reportId);
    //filtration
    Task<Response> GetFieldMappingsPagedAsync(FieldMappingRequest request);
    // TABLE FIELDS
    Task<IEnumerable<PdfFieldDto>> GetTableFields(int tableId);
    //Get All
    Task<IEnumerable<PdfReportDto>> GetAll();
}