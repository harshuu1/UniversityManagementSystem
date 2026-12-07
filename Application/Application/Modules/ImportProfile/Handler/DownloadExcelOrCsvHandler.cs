using ClosedXML.Excel;
using Entities.Enums;
using Entities.Models.ImportProfile;
using Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using static Application.Modules.ImportProfile.Commands.ImportProfileCommands;
using Microsoft.AspNetCore.Hosting;
using Telerik.Windows.Documents.Spreadsheet.FormatProviders.OpenXml.Xlsx;
using Telerik.Windows.Documents.Spreadsheet.Model;
using Telerik.Windows.Documents.Spreadsheet.Model.DataValidation;
using System.Data;
using Workbook = Telerik.Windows.Documents.Spreadsheet.Model.Workbook;




namespace Application.Modules.ImportProfile.Handler
{
    public class DownloadExcelOrCsvHandler : IRequestHandler<DownloadExcelorCsvCommand, IActionResult>
    {
        private readonly IImportProfile _repository;
        private readonly string _excelFolderPath;
        private readonly string _csvFolderPath;
        public DownloadExcelOrCsvHandler(IImportProfile repository, IHostingEnvironment hostingEnvironment)

        {
            _repository= repository;
            _excelFolderPath = Path.Combine(hostingEnvironment.WebRootPath, "ImportProfileExcelSheets");
            _csvFolderPath = Path.Combine(hostingEnvironment.WebRootPath, "ImportProfileCVSSheets");
            // Create directory if it doesn't exist
            if (!Directory.Exists(_excelFolderPath))
            {
                Directory.CreateDirectory(_excelFolderPath);
            }
            if (!Directory.Exists(_csvFolderPath))
            {
                Directory.CreateDirectory(_csvFolderPath);
            }
        }

        public async Task<IActionResult> Handle(DownloadExcelorCsvCommand request, CancellationToken cancellationToken)
        {
            if (request.fileType.ToLower() == "excel"|| request.fileType.ToLower() == "xlsx")
            {
                await GenerateExcelTemplate(request.profileId);
            }
            else
            {
                await GenerateCsvTemplate(request.profileId);
            }


            Console.WriteLine($"📥 profileName: '{request.profileName}', fileType: '{request.fileType}', type: '{request.type}'");

            var profile = await _repository.GetByName(request.profileName);


            if (profile == null)
                throw new KeyNotFoundException("Profile not found.");

            var fieldsList = await _repository.GetByProfileId(profile.Id);
            if (fieldsList == null || !fieldsList.Any())
                throw new KeyNotFoundException("No field mappings found for this profile.");

            var orderedFieldList = fieldsList
                .Where(f => !string.IsNullOrWhiteSpace(f.FieldName))
                .OrderBy(f => f.TabIndex)
                .ToList();

            // Add "ID" to list if not already included
            bool hasIdField = orderedFieldList.Any(f => f.FieldName!.Equals("ID", StringComparison.OrdinalIgnoreCase));
            if (!hasIdField)
            {
                orderedFieldList.Insert(0, new ImportProfileFieldModel { FieldName = "ID", TabIndex = 0 });
            }

            var fieldNames = orderedFieldList.Select(f => f.FieldName).ToList();

            string sanitizedName = string.Concat(request.profileName.Where(c => !Path.GetInvalidFileNameChars().Contains(c)));

            string folderName;
            string extension;
            string contentType;

            switch (request.fileType.ToLower())
            {
                case "excel":
                case "xlsx":
                    folderName = "ImportProfileExcelSheets";
                    extension = ".xlsx";
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    break;
                case "csv":
                    folderName = "ImportProfileCVSSheets";
                    extension = ".csv";
                    contentType = "text/csv";
                    break;
                default:
                    throw new NotSupportedException("Invalid file type. Use 'excel' or 'csv'.");
            }

            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderName, sanitizedName + extension);

            if (request.type.ToLower() == "insert")
            {
                if (!System.IO.File.Exists(filePath))
                    throw new FileNotFoundException("Template file not found.");

                byte[] templateBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                return new FileContentResult(templateBytes, contentType)
                {
                    FileDownloadName = sanitizedName + extension
                };
            }

            // Update type – fetch data from DB
            var rows = await _repository.GetDataFromTable(profile.TableId, orderedFieldList);

            byte[] generatedBytes;

            if (request.fileType.ToLower() == "excel" || request.fileType.ToLower() == "xlsx")
            {
                if (!System.IO.File.Exists(filePath))
                    throw new FileNotFoundException("Template Excel file not found.");

                using var templateStream = System.IO.File.OpenRead(filePath);
                using var workbook = new XLWorkbook(templateStream);
                var worksheet = workbook.Worksheet(1);

                // Get header row
                var headerRow = worksheet.FirstRowUsed();
                int headerCount = headerRow?.CellCount() ?? 0;
                var existingHeaders = headerRow?.Cells()
                    .Select(c => c.GetString().Trim())
                    .ToList() ?? new List<string>();


                // If "ID" is not in the headers, insert it at the beginning
                if (!existingHeaders.Any(h => h.Equals("ID", StringComparison.OrdinalIgnoreCase)))
                {
                    worksheet.Column(1).InsertColumnsBefore(1);
                    worksheet.Cell(1, 1).Value = "ID";
                }

                int startRow = (worksheet.LastRowUsed()?.RowNumber() ?? 0) + 1;


                if (fieldNames.Any(f => f == null))
                    throw new ArgumentException("Field names list contains nulls.");

                for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
                {
                    var row = worksheet.Row(startRow + rowIndex);
                    for (int colIndex = 0; colIndex < fieldNames.Count; colIndex++)
                    {
                        string key = fieldNames[colIndex]!; // null-forgiving operator
                        if (rows[rowIndex].TryGetValue(key, out var value))
                        {
                            row.Cell(colIndex + 1).Value = value?.ToString() ?? "";
                        }
                    }
                }


                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                generatedBytes = stream.ToArray();
            }
            else // CSV
            {
                if (!System.IO.File.Exists(filePath))
                    throw new FileNotFoundException("Template CSV file not found.");

                var lines = await System.IO.File.ReadAllLinesAsync(filePath);
                var sw = new StringWriter();

                if (lines.Length == 0)
                    throw new InvalidDataException("Template CSV has no headers.");

                var headers = lines[0].Split(',').Select(h => h.Trim()).ToList();

                if (!headers.Any(h => h.Equals("ID", StringComparison.OrdinalIgnoreCase)))
                    headers.Insert(0, "ID");

                sw.WriteLine(string.Join(",", headers));

                foreach (var row in rows)
                {
                    var values = fieldNames.Select(field =>
                    {
                        if (string.IsNullOrEmpty(field)) return "";

                        var val = row.ContainsKey(field) ? row[field]?.ToString() ?? "" : "";
                        return val.Contains(",") ? $"\"{val}\"" : val;
                    });
                    sw.WriteLine(string.Join(",", values)); // <-- FIXED LINE
                }

                generatedBytes = Encoding.UTF8.GetBytes(sw.ToString());
            }

            return new FileContentResult(generatedBytes, contentType)
            {
                FileDownloadName = sanitizedName + extension
            };
        }

        public async Task GenerateCsvTemplate(int profileId)
        {
            var profile = await _repository.GetById(profileId);
            if (profile == null || profile.ProfileFields == null || !profile.ProfileFields.Any())
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(profile.Name))
                throw new ArgumentException("Profile name cannot be null or empty.");

            string safeProfileName = profile.Name.Replace(" ", "_");

            string fileName = $"{safeProfileName}.csv";
            string filePath = Path.Combine(_csvFolderPath, fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            var csvContent = new StringBuilder();

            var headers = profile.ProfileFields
          .OrderBy(f => f.TabIndex)
          .Select(f => EscapeCsvField(f.FieldName ?? string.Empty))
          .ToArray();


            csvContent.AppendLine(string.Join(",", headers));

            var emptyRow = string.Join(",", headers.Select(h => ""));
            csvContent.AppendLine(emptyRow);

            await File.WriteAllTextAsync(filePath, csvContent.ToString(), Encoding.UTF8);
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return "";

            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }

            return field;
        }

        public async Task GenerateExcelTemplate(int profileId)
        {
            var profile = await _repository.GetById(profileId);
            if (profile == null || profile.ProfileFields == null || !profile.ProfileFields.Any())
            {
                return;
            }

            string safeProfileName = $"{profile.Name}".Replace(" ", "_");
            string fileName = $"{safeProfileName}.xlsx";
            string filePath = Path.Combine(_excelFolderPath, fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            var workbook = new Workbook();
            var worksheet = workbook.Worksheets.Add();
            worksheet.Name = $"Table_{profile.TableId}";

            var sortedFields = profile.ProfileFields.OrderBy(f => f.TabIndex).ToList();

            for (int col = 0; col < sortedFields.Count; col++)
            {
                var field = sortedFields[col];

                // Header
                var cell = worksheet.Cells[0, col];
                cell.SetValue(field.FieldName);
                worksheet.Cells[new CellRange(0, col, 0, col)].SetIsBold(true);
                // Auto‑fit columns
                worksheet.Columns[col].AutoFitWidth();
                // Validation Range
                var fullColumnRange = new CellRange(1, col, worksheet.Rows.Count - 1, col);

                // Validation Rules
                switch (field.FieldType!.Value)
                {
                    case FieldTypeEnum.Date:
                        {
                            var context = new NumberDataValidationRuleContext(worksheet, new CellIndex(1, col))
                            {
                                InputMessageContent = "Enter a valid date",
                                ShowErrorMessage = true,
                                ErrorAlertTitle = "Invalid Date",
                                ErrorAlertContent = "Please enter a valid data."
                            };
                            var rule = new DateDataValidationRule(context);
                            worksheet.Cells[fullColumnRange].SetDataValidationRule(rule);
                            worksheet.Cells[fullColumnRange].SetFormat(new CellValueFormat("yyyy-mm-dd"));
                            break;
                        }

                    case FieldTypeEnum.Int:
                    case FieldTypeEnum.Bigint:
                    case FieldTypeEnum.Smallint:
                    case FieldTypeEnum.Tinyint:
                        {
                            var context = new NumberDataValidationRuleContext(worksheet, new CellIndex(1, col))
                            {
                                InputMessageContent = "Enter a valid integer",
                                ShowErrorMessage = true,
                                ErrorAlertTitle = "Invalid Integer",
                                ErrorAlertContent = "Please enter a valid data."
                            };
                            var rule = new WholeNumberDataValidationRule(context);
                            worksheet.Cells[fullColumnRange].SetDataValidationRule(rule);
                            break;
                        }

                    case FieldTypeEnum.Decimal:
                        {
                            var context = new NumberDataValidationRuleContext(worksheet, new CellIndex(1, col))
                            {
                                InputMessageContent = "Enter a valid decimal number.",
                                ShowErrorMessage = true,
                                ErrorAlertTitle = "Invalid Decimal",
                                ErrorAlertContent = "Please enter a valid data."
                            };
                            var rule = new DecimalDataValidationRule(context);
                            worksheet.Cells[fullColumnRange].SetDataValidationRule(rule);
                            break;
                        }

                    //case FieldTypeEnum.Bit:
                    //    {
                    //        var context = new ListDataValidationRuleContext(worksheet, new CellIndex(1, col))
                    //        {
                    //            InputMessageContent = "Choose TRUE or FALSE",
                    //            ShowErrorMessage = true,
                    //            ErrorAlertTitle = "Invalid Boolean",
                    //            ErrorAlertContent = "Please select TRUE or FALSE.",
                    //            InCellDropdown = true,
                    //            Argument1 = "TRUE,FALSE"
                    //        };
                    //        var rule = new ListDataValidationRule(context);
                    //        worksheet.Cells[fullColumnRange].SetDataValidationRule(rule);
                    //        break;
                    //    }

                    //case FieldTypeEnum.DropDown:
                    //case FieldTypeEnum.Radiogroup:

                    //    {
                    //        var sourceQuery = $"SELECT {field.TextFieldName}, Id FROM {field.SourceTableName}";
                    //        List<(string Text, int Id)> listValues;
                    //        using (var connection = _context.CreateConnection())
                    //        {
                    //            listValues = (await connection.QueryAsync<(string, int)>(sourceQuery)).ToList();
                    //        }

                    //        var displayList = listValues
                    //            .Where(v => !string.IsNullOrWhiteSpace(v.Text))
                    //            .Select(v => v.Text.Trim())
                    //            .ToList();

                    //        if (!displayList.Any()) break;

                    //        string arg = string.Join(",", displayList);

                    //        var context = new ListDataValidationRuleContext(worksheet, new CellIndex(1, col))
                    //        {
                    //            InputMessageContent = "Select from list",
                    //            ShowErrorMessage = true,
                    //            ErrorAlertTitle = "Invalid selection",
                    //            ErrorAlertContent = "Please select a value from the list.",
                    //            InCellDropdown = true,
                    //            Argument1 = arg
                    //        };
                    //        var rule = new ListDataValidationRule(context);
                    //        worksheet.Cells[fullColumnRange].SetDataValidationRule(rule);
                    //        break;
                    //    }

                    default:
                        break;
                }
            }


            // Save
            var provider = new XlsxFormatProvider();
            using (var stream = File.Open(filePath, FileMode.Create, FileAccess.Write))
            {
                provider.Export(workbook, stream, null);
            }
        }///New Code]
    }
}
