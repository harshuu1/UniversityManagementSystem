using ClosedXML.Excel;
using Telerik.Windows.Documents.Spreadsheet.Model;
using Telerik.Windows.Documents.Spreadsheet.FormatProviders.OpenXml.Xlsx;

namespace ImporterIntegrationFrameworkApp
{
    public static class ExcelHelper
    {
        public static void AddOrUpdateComment(
            Workbook rejectedFile,
            string sheetName,
            int row,
            int col,
            string commentText,
            string savePath)
        {
            XlsxFormatProvider xlsxFormatProvider = new XlsxFormatProvider();

            using (var stream = new MemoryStream())
            {
                // Export Telerik workbook to stream
                xlsxFormatProvider.Export(rejectedFile, stream);
                stream.Position = 0;

                // Load with ClosedXML
                using (var xlWorkbook = new XLWorkbook(stream))
                {
                    var ws = xlWorkbook.Worksheet(sheetName);

                    // ClosedXML uses 1-based indexing
                    var cell = ws.Cell(row + 1, col + 1);

                    if (cell.HasComment)
                    {
                        cell.GetComment().ClearText();
                        cell.GetComment().AddText(commentText);
                    }
                    else
                    {
                        cell.GetComment().AddText(commentText);
                    }

                    // Save final file
                    xlWorkbook.SaveAs(savePath);
                }
            }
        }
    }
}
