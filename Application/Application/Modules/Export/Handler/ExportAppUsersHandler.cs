using System.Data;
using Interfaces;
using MediatR;
using Telerik.Windows.Documents.Spreadsheet.FormatProviders.OpenXml.Xlsx;
using Telerik.Windows.Documents.Spreadsheet.FormatProviders;
using Telerik.Windows.Documents.Spreadsheet.Model;
using static Application.Modules.Export.Queries.ExportAppUserQueries;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;


namespace Application.Modules.Export.Handler
{
    public class ExportAppUsersHandler(IAppUser _repository) : IRequestHandler<ExportAppUserQuery, FileContentResult>
    {
        #region Get
        public async Task<FileContentResult> Handle(ExportAppUserQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.GetAllAppUser();
            if (data == null || !data.Any())
                throw new KeyNotFoundException("No AppUser data found to export.");

            // Convert list to DataTable
            DataTable dataTable = ConvertListToDataTable(data.ToList());

            // Convert DataTable to Workbook
            DataTableFormatProvider provider = new DataTableFormatProvider();
            Workbook workbook = provider.Import(dataTable);

            // Export workbook to XLSX
            XlsxFormatProvider xlsx = new XlsxFormatProvider();
            using (var stream = new MemoryStream())
            {
                xlsx.Export(workbook, stream, timeout: null);
                stream.Position = 0;

                return new FileContentResult(
                    stream.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = $"AppUsers_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };
            }
        }
        #endregion
        #region EXPORT FUNCTION
        private static DataTable ConvertListToDataTable<T>(List<T> list)
        {
            DataTable table = new DataTable(typeof(T).Name);
            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in props)
            {
                var type = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                table.Columns.Add(prop.Name, type);
            }

            foreach (T item in list)
            {
                var values = new object[props.Length];
                for (int i = 0; i < props.Length; i++)
                    values[i] = props[i].GetValue(item) ?? DBNull.Value;

                table.Rows.Add(values);
            }

            return table;
        }
        #endregion
    }


}
