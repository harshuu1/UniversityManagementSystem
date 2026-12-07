namespace Repositories;


using Application.Modules.ImportProfile.Queries;
using Dapper;
using DTOs.ImportProfile;
using Entities.Enums;
using Entities.Models.ImportProfile;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using System.Data;
using static DapperDB.DapperDbContext;

public class ImportProfileRepository : IImportProfile
{
    private readonly DbContext _context;
    string AdminSchema = DatabaseSchema.Admin.ToString();
    string AppSchema = DatabaseSchema.App.ToString();
    public ImportProfileRepository(DbContext context)

    {
        _context = context;
      
    }

    #region Get
    public async Task<IEnumerable<ImportProfileDTO>> GetProfilesByTableIdAsync(int tableId)
    {
        using (var connection = _context.CreateConnection())
        {
            return await connection.QueryAsync<ImportProfileDTO>(ImportProfileSQLQuery.GetByTableId, new { TableId = tableId });
        }
    }
    public async Task<IEnumerable<FieldDefinitionDTO>> GetFieldsByTableId(int tableId)
    {
        using (var connection = _context.CreateConnection())
        {
            var excludedTypes = Enum.GetNames(typeof(ExcludedFieldTypes)).Select(e => e.ToLowerInvariant()).ToList();

            return await connection.QueryAsync<FieldDefinitionDTO>(
                ImportProfileSQLQuery.GetFieldsByTableId,
                new { TableId = tableId, ExcludedTypes = excludedTypes }
            );
        }
    }
    public async Task<ImportProfileDTO?> GetById(int id)
    {
        using (var connection = _context.CreateConnection())
        {
            var importProfile = await connection.QuerySingleOrDefaultAsync<ImportProfileDTO>(ImportProfileSQLQuery.GetById, new { Id = id });
            if (importProfile != null)
            {
                var fields = await connection.QueryAsync<ImportProfileFieldModel>(
                    ImportProfileSQLQuery.GetProfileFields,
                    new { ProfileId = id }
                );

                importProfile.ProfileFields = fields.OrderBy(f => f.TabIndex)
                        .ToList(); ;
            }
            return importProfile;
        }
    }

    public async Task<ImportProfileDTO?> GetByIdAsync(int id)
    {
        using (var connection = _context.CreateConnection())
        {
            var profile = await connection.QueryFirstOrDefaultAsync<ImportProfileDTO>(
                ImportProfileSQLQuery.GetById, new { Id = id });
            return profile;
        }
    }

    public async Task<Response> GetImporter(Request request, int id)
    {
        var filterClause = "";
        var whereConditions = new List<string> { "Importer.ProfileId = @Id" };

        var parameters = new DynamicParameters();
        parameters.Add("Id", id);
        parameters.Add("Skip", request.Skip);
        parameters.Add("Take", request.Take);

        if (request.Filter != null)
        {
            filterClause = new Filter().BuildWhereClause(request.Filter);
            if (!string.IsNullOrWhiteSpace(filterClause))
                whereConditions.Add(filterClause);
        }
        var whereClause = whereConditions.Any() ? "WHERE " + string.Join(" AND ", whereConditions) : "";
        var totalCountQuery = $@"SELECT COUNT(*) FROM [{AdminSchema}].Importer {whereClause};";
        var orderByClause = (request.Sort != null && request.Sort.Any()) ? string.Join(", ", request.Sort.Select(s => $"{s.Field} {s.Dir}")) : "Importer.ProfileId";
        var baseQuery = $@"
           SELECT Importer.Id,Importer.ProfileId,Importer.StatusId,Importer.RejectFileContent,Importer.FileName,Importer.StartDate,Importer.EndDate,Importer.CreatedDate, Status.Name AS StatusName
            FROM [{AdminSchema}].Importer
            INNER JOIN [{AdminSchema}].Status ON Importer.StatusId = Status.Id
        {whereClause}
        ORDER BY {orderByClause}
        OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;";
        using (var connection = _context.CreateConnection())
        {
            var total = await connection.ExecuteScalarAsync<int>(totalCountQuery, parameters);
            var result = await connection.QueryAsync<ImporterModel>(baseQuery, parameters);
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;

            return new Response(result.ToList(), aggregates, total, isGrouped);
        }
    }


    // --------------------------------------------------------------
    // 📥 GET FIELD NAME from FieldDefinition
    // --------------------------------------------------------------
    public async Task<string?> GetFieldName(int fieldId, int tableId)
    {
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<string>(ImportProfileSQLQuery.GetFieldName, new
        {
            FieldId = fieldId,
            TableId = tableId
        });
    }

    // --------------------------------------------------------------
    // 📥 GET FIELD ID from FieldDefinition
    // --------------------------------------------------------------
    public async Task<int?> GetFieldId(string fieldName, int tableId)
    {
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<int?>(ImportProfileSQLQuery.GetFieldId, new
        {
            Name = fieldName,
            TableId = tableId
        });
    }


    public async Task<IEnumerable<ImportProfileFieldModel>> GetByProfileId(int profileId)
    {
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<ImportProfileFieldModel>(ImportProfileSQLQuery.GetByProfileId, new { ProfileID = profileId });
    }

    public async Task<List<Dictionary<string, object>>> GetDataFromTable(int tableID, IEnumerable<ImportProfileFieldModel> orderedFieldList)
    {
        
        using var connection = _context.CreateConnection();
        var tableName = await connection.QueryFirstOrDefaultAsync<string>(ImportProfileSQLQuery.getTablenameByID, new { tableID = tableID });

        var selectParts = new List<string>();
        var joinParts = new List<string>();

        int aliasCounter = 1; // to avoid alias conflicts
        foreach (var field in orderedFieldList)
        {
            if (field.FieldType == FieldTypeEnum.Checkboxgroup)
            {
                string mappingTable = $"{tableName}_{field.FieldName}";
                string mainIdCol = $"{tableName}ID";
                string sourceIdCol = $"{field.SourceTableName}ID";

                selectParts.Add($@"(
                SELECT STRING_AGG(src.[{field.TextFieldName}], ',')
                FROM [{AppSchema}].[{mappingTable}] map
                INNER JOIN [{AppSchema}].[{field.SourceTableName}] src
                    ON map.[{sourceIdCol}] = src.[ID]
                WHERE map.[{mainIdCol}] = main.[ID]
            ) AS [{field.FieldName}]");
            }
            else if (field.FieldType == FieldTypeEnum.DropDown || field.FieldType == FieldTypeEnum.Radiogroup)
            {
                string alias = $"t{aliasCounter++}";
                joinParts.Add($@"LEFT JOIN [{AppSchema}].[{field.SourceTableName}] {alias} 
                         ON {alias}.[ID] = main.[{field.FieldName}]");
                selectParts.Add($"{alias}.[{field.TextFieldName}] AS [{field.FieldName}]");
            }
            else
            {
                selectParts.Add($"main.[{field.FieldName}]");
            }
        }

        string sql = $"SELECT {string.Join(",", selectParts)} FROM [{AppSchema}].[{tableName}] main   {string.Join("\n", joinParts)}";
        using var conn = _context.CreateConnection();
        var result = await conn.QueryAsync(sql);

        return result
            .Select(row => (IDictionary<string, object>)row)
            .Select(dict => dict.ToDictionary(k => k.Key, v => v.Value))
            .ToList();
    }
    public async Task<ImportProfileModel?> GetByName(string profileName)
    {
        using (var connection = _context.CreateConnection())
        {
            var result = await connection.QueryFirstOrDefaultAsync<ImportProfileModel>(
                ImportProfileSQLQuery.GetByName, new { ImportProfileName = profileName });
            return result;
        }
    }
    #endregion


    #region Put & Post
    public async Task<int> InsertImporter(ImporterModel importProfileFieldMap)
    {
        using (var connection = _context.CreateConnection())
        {
            return await connection.ExecuteAsync(ImportProfileSQLQuery.InsertImporter, importProfileFieldMap);
        }
    }


    public async Task<bool> IsDuplicate(string name, int? id = null)
    {
        using var connection = _context.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>(ImportProfileSQLQuery.BuildDuplicateNameQuery(id), new { Name = name, Id = id });

        return count > 0;
    }

    // --------------------------------------------------------------
    // 📝 INSERT IMPORT PROFILE
    // --------------------------------------------------------------
    public async Task<int> Create(ImportProfileModel model)
    {
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(ImportProfileSQLQuery.Create, model);
    }

    // --------------------------------------------------------------
    // 📝 INSERT IMPORT PROFILE FIELD
    // --------------------------------------------------------------
    public async Task InsertImportProfileField(ImportProfileFieldModel model)
    {
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(ImportProfileSQLQuery.InsertImportProfileField, model);
    }


    public async Task<int> Update(ImportProfileModel model)
    {
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(ImportProfileSQLQuery.Update, model);

        return model.Id;
    }

    #endregion

    #region Delete

    public async Task DeleteImportProfileFields(int profileId)
    {


        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(ImportProfileSQLQuery.DeleteImportProfileFields, new { ProfileId = profileId });
    }

    public async Task<int> Delete(int id)
    {
        using (var connection = _context.CreateConnection())
        {
            await connection.ExecuteAsync(ImportProfileSQLQuery.DeleteImportProfile, new { Id = id });
        }
        return id;
    }

    #endregion



    #region Download File

    public async Task<ImporterModel?> DownloadFile(int id)
    {
        using (var connection = _context.CreateConnection())
        {
            var record = await connection.QueryFirstOrDefaultAsync<ImporterModel>(ImportProfileSQLQuery.GetRejectionormainfile, new { Id = id });
            return record;
        }
    }






    #endregion








    //public async Task GenerateExcelTemplate(int profileId)
    //{
    //    var profile = await GetImportProfileById(profileId);
    //    if (profile == null || profile.ProfileFields == null || !profile.ProfileFields.Any())
    //    {
    //        return;
    //    }

    //    string safeProfileName = $"{profile.Name}".Replace(" ", "_"); // Avoid spaces in filenames
    //    string fileName = $"{safeProfileName}.xlsx";
    //    string filePath = Path.Combine(_excelFolderPath, fileName);

    //    if (File.Exists(filePath))
    //    {
    //        File.Delete(filePath);
    //    }

    //    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    //    using (var package = new ExcelPackage())
    //    {
    //        var worksheet = package.Workbook.Worksheets.Add($"Table_{profile.TableId}");

    //        int col = 1;
    //        foreach (var field in profile.ProfileFields.OrderBy(f => f.TabIndex))
    //        {
    //            worksheet.Cells[1, col].Value = field.FieldName;
    //            worksheet.Cells[1, col].Style.Font.Bold = true;
    //            worksheet.Cells[1, col].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
    //            worksheet.Cells[1, col].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
    //            worksheet.Cells[1, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

    //            // Apply data validation based on field data type
    //            //var startRow = 2;

    //            // Get column letter 
    //            var columnLetter = ExcelCellAddress.GetColumnLetter(col);
    //            var columnRange = $"{columnLetter}:{columnLetter}"; // This creates "A:A" for column A

    //            switch (field.FieldType.Value)
    //            {
    //                case FieldTypeEnum.Date:
    //                    var dateValidationRange = worksheet.Cells[columnRange];
    //                    var dateValidation = worksheet.DataValidations.AddDateTimeValidation(dateValidationRange.Address);
    //                    dateValidation.ShowErrorMessage = true;
    //                    dateValidation.ShowInputMessage = true;
    //                    dateValidation.ErrorTitle = "Invalid Date";
    //                    dateValidation.Error = "Please enter a valid data.";
    //                    dateValidation.Prompt = "Enter a valid date";
    //                    dateValidation.Operator = ExcelDataValidationOperator.equal;

    //                    worksheet.Cells[columnRange].Style.Numberformat.Format = "MM/DD/YYYY";
    //                    break;

    //                case FieldTypeEnum.Int:
    //                    var intValidationRange = worksheet.Cells[columnRange];
    //                    var intValidation = worksheet.DataValidations.AddIntegerValidation(intValidationRange.Address);
    //                    intValidation.ShowErrorMessage = true;
    //                    intValidation.ShowInputMessage = true;
    //                    intValidation.ErrorTitle = "Invalid Integer";
    //                    intValidation.Error = "Please enter a valid data.";
    //                    intValidation.Prompt = "Enter a valid integer";  // Message shown
    //                    intValidation.Operator = ExcelDataValidationOperator.equal;
    //                    break;

    //                case FieldTypeEnum.Decimal:
    //                    var decimalValidationRange = worksheet.Cells[columnRange];
    //                    var decimalValidation = worksheet.DataValidations.AddDecimalValidation(decimalValidationRange.Address);
    //                    decimalValidation.ShowErrorMessage = true;
    //                    decimalValidation.ShowInputMessage = true;
    //                    decimalValidation.ErrorTitle = "Invalid Decimal";
    //                    decimalValidation.Error = "Please enter a valid data.";
    //                    decimalValidation.Prompt = "Enter a valid decimal number";
    //                    decimalValidation.Operator = ExcelDataValidationOperator.equal;
    //                    break;

    //                //Code for multiple dropdown with value and id 
    //                case FieldTypeEnum.DropDown:
    //                case FieldTypeEnum.Radiogroup:
    //                    {
    //                        var sourceQuery = $"SELECT {field.TextFieldName}, Id FROM {field.SourceTableName}";

    //                        List<(string TextFieldName, int Id)> listValues;
    //                        using (var connection = _context.CreateConnection())
    //                        {
    //                            listValues = (await connection.QueryAsync<(string, int)>(sourceQuery)).ToList();
    //                        }
    //                        // ❌ If no text values (all null/empty), skip validation & hidden sheet
    //                        // ✅ If no valid text values, skip dropdown creation but enforce blank cells
    //                        //if (!listValues.Any(v => !string.IsNullOrWhiteSpace(v.TextFieldName)))
    //                        //{
    //                        //    var blankValidationRange = worksheet.Cells[columnRange];
    //                        //    var blankValidation = worksheet.DataValidations.AddCustomValidation(blankValidationRange.Address);
    //                        //    blankValidation.Formula.ExcelFormula = "LEN(TRIM(A1))=0"; // A1 will auto-adjust per cell
    //                        //    blankValidation.ShowErrorMessage = true;
    //                        //    blankValidation.ErrorTitle = "Invalid Entry";
    //                        //    blankValidation.Error = "This field must be left blank.";
    //                        //    break;
    //                        //}
    //                        if (!listValues.Any(v => !string.IsNullOrWhiteSpace(v.TextFieldName)))
    //                        {
    //                            break; // Leave the column as normal
    //                        }

    //                        var hiddenSheet = package.Workbook.Worksheets.FirstOrDefault(s => s.Name == "HiddenData") ??
    //                                          package.Workbook.Worksheets.Add("HiddenData");
    //                        hiddenSheet.Hidden = eWorkSheetHidden.VeryHidden;

    //                        int columnIndex = 1;
    //                        int rowIndex = 1;
    //                        while (hiddenSheet.Cells[1, columnIndex].Value != null)
    //                        {
    //                            columnIndex++;
    //                        }

    //                        foreach (var value in listValues)
    //                        {
    //                            hiddenSheet.Cells[rowIndex++, columnIndex].Value = value.TextFieldName;
    //                        }

    //                        int idColumnIndex = columnIndex + 1;
    //                        rowIndex = 1;
    //                        foreach (var value in listValues)
    //                        {
    //                            hiddenSheet.Cells[rowIndex++, idColumnIndex].Value = value.Id;
    //                        }

    //                        string namedRange = $"{field.FieldType}List_{columnIndex}";

    //                        // ✅ Safe Excel column letter conversion
    //                        string colLetter = GetExcelColumnLetter(columnIndex);
    //                        string rangeAddress = $"HiddenData!${colLetter}$1:${colLetter}${listValues.Count}";
    //                        package.Workbook.Names.Add(namedRange, hiddenSheet.Cells[rangeAddress]);

    //                        var validationRange = worksheet.Cells[columnRange];  // columnRange assumed to be defined
    //                        var listValidation = worksheet.DataValidations.AddListValidation(validationRange.Address);
    //                        listValidation.Formula.ExcelFormula = namedRange;
    //                        listValidation.ShowErrorMessage = true;
    //                        listValidation.Error = "Please select a value from the list.";
    //                        listValidation.ErrorTitle = "Invalid selection";
    //                        break;
    //                    }
    //                case FieldTypeEnum.Bit:
    //                    {
    //                        var boolValidationRange = worksheet.Cells[columnRange];
    //                        var boolValidation = worksheet.DataValidations.AddListValidation(boolValidationRange.Address);
    //                        boolValidation.Formula.Values.Add("TRUE");
    //                        boolValidation.Formula.Values.Add("FALSE");
    //                        boolValidation.ShowErrorMessage = true;
    //                        boolValidation.Error = "Please select TRUE or FALSE.";
    //                        boolValidation.ErrorTitle = "Invalid Boolean Value";
    //                        boolValidation.ShowInputMessage = true;
    //                        boolValidation.Prompt = "Choose TRUE or FALSE";
    //                        break;
    //                    }
    //                default:
    //                    // ✅ Normal column (string, text, etc.)
    //                    var normalRange = worksheet.Cells[columnRange];
    //                    normalRange.Style.Numberformat.Format = "@"; // Treat as text
    //                    break;
    //            }
    //            col++;
    //        }

    //        // Auto fit columns based on content
    //        for (int i = 1; i <= profile.ProfileFields.Count; i++)
    //        {
    //            worksheet.Column(i).AutoFit();
    //        }

    //        // Add borders to the second row (data row)
    //        col = 1;
    //        foreach (var field in profile.ProfileFields.OrderBy(f => f.TabIndex))
    //        {
    //            worksheet.Cells[2, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
    //            col++;
    //        }

    //        // Save the Excel file
    //        package.SaveAs(new FileInfo(filePath));
    //    }
    //}
    //private string GetExcelColumnLetter(int columnNumber)
    //{
    //    columnNumber++; // 0-based to 1-based
    //    var columnLetter = string.Empty;
    //    while (columnNumber > 0)
    //    {
    //        int modulo = (columnNumber - 1) % 26;
    //        columnLetter = Convert.ToChar(65 + modulo) + columnLetter;
    //        columnNumber = (columnNumber - modulo) / 26;
    //    }
    //    return columnLetter;
    //}






}
