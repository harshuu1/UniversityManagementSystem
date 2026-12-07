using ClientAdmin.Models.ExcelReportConfiguration;

public interface IExcelReportConfig
{
    Task<int> Create(ExcelReportConfigModel model);
    Task<bool> Update(ExcelReportConfigModel model);
    Task<bool> Delete(int id);
    Task<List<ExcelReportConfigModel>> GetAll();
    Task<ExcelReportConfigModel?> GetById(int id);
    Task<IEnumerable<ExcelReportConfigDto>> GetHeaderQueries();
    Task<IEnumerable<string>> GetQueryFields(int queryId);
    Task<bool> ValidateDuplicateReportName(string? reportName, int id);

}