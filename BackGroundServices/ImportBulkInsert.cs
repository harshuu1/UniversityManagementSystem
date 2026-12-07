



//using ClosedXML.Excel;
//using Dapper;
//using DapperDbContext;
//using ExcelDataReader;
//using Microsoft.Extensions.Configuration;
//using Models;
//using Models.Enums;
//using System.Collections;
//using System.Data;
//using System.Diagnostics;
//using System.Reflection;
//using System.Text;
//using System.Text.RegularExpressions;
//using Z.Dapper.Plus;
//namespace BackGroundServices
//{
//    class ImportBulkInsert
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("Starting Excel/CSV to SQL Server Import Process for Student Data...");
//            var stopwatch = Stopwatch.StartNew();

//            try
//            {
//                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

//                // ✅ Step 1: Build the configuration object from appsettings.json
//                IConfiguration configuration = new ConfigurationBuilder()
//                    .SetBasePath(Directory.GetCurrentDirectory())
//                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
//                    .Build();

//                // ✅ Step 2: Create context using that configuration
//                var dbContext = new DbContext(configuration);
//                var importer = new Import(dbContext);
//                importer.ImportData();
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error occurred: {ex.Message}");
//                Console.WriteLine(ex.StackTrace);
//            }

//            stopwatch.Stop();
//            Console.WriteLine($"Process completed in {stopwatch.Elapsed.TotalSeconds:F2} seconds. Press any key to exit.");
//            Console.ReadKey();
//        }


//    }
//    public class Import
//    {
//        private readonly DbContext _context;


//        public Import(DbContext context)
//        {
//            _context = context;

//        }
//        public void ImportData()
//        {
//            using var connection = _context.CreateConnection();

//            var importData = connection.Query<ImportMetadata>(@"
//        SELECT 
//    imp.Id AS ImporterId,
//    imp.ProfileId,
//    imp.FileName,
//    imp.FileContent,
//    prof.TableId,
//    td.Name AS TableName,
//    field.FieldName,
//    fd.DisplayName,
//	std.Name As SourceTableName,
//      ft.Name AS FieldType,     
//	  textFd.Name As SourceTextFieldName,
//      fd.Length,
//	  fd.Scale,
//	  fd.Precision,
//  fd.IsSwitch,
//	  fd.SwitchLabel1,
//	  fd.SwitchLabel2,
// fd.IsRangeSlider,
// fd.MinValue,
//	  fd.MaxValue,
//fd.Mandatory
//FROM Importer imp
//INNER JOIN ImportProfile prof ON imp.ProfileId = prof.ID
//INNER JOIN ImportProfileField field ON field.ProfileId = prof.ID
//INNER JOIN TableDefination td ON td.ID = prof.TableId

//LEFT JOIN FieldDefination fd ON fd.ID = field.FieldId
//LEFT JOIN FieldType ft ON ft.ID = fd.TypeId
//LEFT JOIN TableDefination std ON std.ID = fd.SourceTableId
//LEFT JOIN FieldDefination textFd ON textFd.ID = fd.TextFieldId
//WHERE imp.StatusId = '1'
//ORDER BY imp.Id;
//    ").ToList();

//            if (!importData.Any())
//            {
//                Console.WriteLine("No pending import records found.");
//                return;
//            }

//            var groupedImports = importData.GroupBy(x => x.ImporterId);





//            foreach (var importGroup in groupedImports)
//            {
//                var importer = importGroup.First();
//                connection.Execute("UPDATE Importer SET StatusId = '2', StartDate = GETDATE() WHERE Id = @Id", new { Id = importer.ImporterId });

//                string tableName = importer.TableName;

//                Console.WriteLine($"\n▶ Processing Importer ID {importer.ImporterId}, Table: {tableName}, File: {importer.FileName}");

//                var modelType = GetModelTypeByTableName(tableName);
//                if (modelType == null)
//                {
//                    Console.WriteLine($"❌ Model class '{tableName}' not found.");
//                    continue;
//                }

//                string tempFilePath = Path.Combine(@"C:\Users\Admin\Downloads", importer.FileName);
//                File.WriteAllBytes(tempFilePath, importer.FileContent);
//                // Extract dropdown display names for later use in Excel mapping
//                var dropdownFields = importData
//                    .Where(x => x.FieldType?.Equals("DropDown", StringComparison.OrdinalIgnoreCase) == true)
//                    .Select(x => x.DisplayName?.Trim())
//                    .Distinct()
//                    .ToList();
//                var radioFields = importData
//             .Where(x => x.FieldType?.Equals("radiogroup", StringComparison.OrdinalIgnoreCase) == true)
//             .Select(x => x.DisplayName?.Trim())
//             .Distinct()
//             .ToList();
//                string fileExtension = Path.GetExtension(importer.FileName).ToLowerInvariant();
//                var dropdownLookups = new Dictionary<string, Dictionary<string, int>>();

//                if (fileExtension == ".csv")
//                {
//                    foreach (var field in importData.Where(f =>
//                        f.FieldType.Equals("dropdown", StringComparison.OrdinalIgnoreCase) ||
//                        f.FieldType.Equals("radiogroup", StringComparison.OrdinalIgnoreCase)))
//                    {
//                        string sql = $"SELECT Id, [{field.SourceTextFieldName}] AS Name FROM [{field.SourceTableName}]";
//                        var records = connection.Query<(int Id, string Name)>(sql);

//                        var lookup = records
//                            .Where(r => !string.IsNullOrWhiteSpace(r.Name))
//                            .ToDictionary(r => r.Name.Trim().ToLower(), r => r.Id);

//                        dropdownLookups[field.FieldName] = lookup;
//                    }
//                }

//                // For checkboxgroup - regardless of file type
//                foreach (var field in importData.Where(f =>
//                    f.FieldType.Equals("checkboxgroup", StringComparison.OrdinalIgnoreCase)))
//                {
//                    string sql = $"SELECT Id, [{field.SourceTextFieldName}] AS Name FROM [{field.SourceTableName}]";
//                    var records = connection.Query<(int Id, string Name)>(sql);

//                    var lookup = records
//                        .Where(r => !string.IsNullOrWhiteSpace(r.Name))
//                        .ToDictionary(r => r.Name.Trim().ToLower(), r => r.Id);

//                    dropdownLookups[field.FieldName] = lookup;
//                }
//                List<DataRow> importedRows = ReadFile(tempFilePath, dropdownFields, radioFields);
//                if (importedRows == null || importedRows.Count == 0)
//                {
//                    Console.WriteLine("⚠ No data found in file.");
//                    continue;
//                }

//                var headerMap = new Dictionary<string, int>();

//                var dataTable = importedRows[0].Table;
//                for (int col = 0; col < dataTable.Columns.Count; col++)
//                {
//                    var header = dataTable.Columns[col].ColumnName?.Trim();
//                    if (!string.IsNullOrWhiteSpace(header))
//                        headerMap[header] = col;
//                }

//                var fieldMappings = importGroup.ToList();

//                // ✅ Check for missing mandatory headers
//                var missingMandatoryHeaders = fieldMappings
//                    .Where(f =>
//                        f.Mandatory &&
//                        !string.IsNullOrWhiteSpace(f.DisplayName) &&
//                        !headerMap.ContainsKey(f.DisplayName.Trim()))
//                    .Select(f => f.DisplayName)
//                    .ToList();

//                if (missingMandatoryHeaders.Any())
//                {
//                    Console.WriteLine("❌ Missing mandatory columns in Excel: " + string.Join(", ", missingMandatoryHeaders));

//                    connection.Execute(@"
//                UPDATE Importer 
//                SET StatusId = '4', EndDate = GETDATE() 
//                WHERE Id = @Id", new { Id = importer.ImporterId });

//                    continue; // Skip to next importer
//                }
//                bool hasIdColumn = headerMap.ContainsKey("ID");

//                // 🚫 Check if any row has missing/null/zero ID
//                if (hasIdColumn)
//                {
//                    bool anyInvalidId = importedRows.Any(row =>
//                    {
//                        var val = row[headerMap["ID"]];
//                        return val == null || val == DBNull.Value || string.IsNullOrWhiteSpace(val.ToString()) || val.ToString().Trim() == "0";
//                    });

//                    if (anyInvalidId)
//                    {
//                        Console.WriteLine($"❌ Importer ID {importer.ImporterId} skipped: Contains empty or invalid ID values.");

//                        connection.Execute(@"
//            UPDATE Importer 
//            SET StatusId = '4', EndDate = GETDATE() 
//            WHERE Id = @Id", new { Id = importer.ImporterId });

//                        continue; // Skip to next importer
//                    }
//                }
//                var successRows = CreateTypedList(modelType);
//                var failedRows = new List<(int RowIndex, List<string> Errors)>();
//                int rowIndex = 1;
//                var tempcheckboxGroupSelections = new Dictionary<string, (string SourceTableName, List<(object Instance, List<int> Ids)> Selections)>();
//                var checkboxGroupSelections = new Dictionary<string, (string SourceTableName, List<(object Instance, List<int> Ids)> Selections)>();


//                foreach (var row in importedRows)
//                {
//                    var instance = Activator.CreateInstance(modelType);
//                    var props = modelType.GetProperties();
//                    bool isValidRow = true;
//                    var rowErrors = new List<string>();

//                    // 🧩 Map all DisplayName fields (from ImportProfileField)
//                    foreach (var field in fieldMappings)
//                    {
//                        string propertyName;

//                        if (field.FieldType == "checkboxgroup")
//                        {
//                            // Assuming you have SourceTableName available
//                            propertyName = $"{field.FieldName}_{field.SourceTableName}Ids";
//                        }
//                        else
//                        {
//                            propertyName = field.FieldName;
//                        }

//                        var prop = props.FirstOrDefault(p =>
//                            p.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase));

//                        if (prop != null)
//                        {
//                            try
//                            {
//                                bool isDropdown = field.FieldType?.Equals("dropdown", StringComparison.OrdinalIgnoreCase) == true;
//                                bool isradiobutton = field.FieldType?.Equals("radiogroup", StringComparison.OrdinalIgnoreCase) == true;
//                                bool isCsvFile = fileExtension.Equals(".csv", StringComparison.OrdinalIgnoreCase);
//                                bool isCheckboxGroup = field.FieldType?.Equals("checkboxgroup", StringComparison.OrdinalIgnoreCase) == true;

//                                // If it's a CSV and dropdown field, look for {SourceTableName}Name in Excel
//                                //string effectiveDisplayName = (isCsvFile && isDropdown && !string.IsNullOrWhiteSpace(field.SourceTableName))
//                                //    ? $"{field.SourceTableName}Name"
//                                //    : field.DisplayName?.Trim();

//                                if (!string.IsNullOrWhiteSpace(field.DisplayName) && headerMap.TryGetValue(field.DisplayName, out int columnIndex))
//                                {
//                                    var rawValue = row[columnIndex];
//                                    var rawString = rawValue?.ToString()?.Trim();
//                                    object finalValue;

//                                    if (field.Mandatory && (rawValue == DBNull.Value || string.IsNullOrWhiteSpace(rawString)))
//                                    {
//                                        isValidRow = false;
//                                        rowErrors.Add($"Field '{field.FieldName}': mandatory and missing in row");
//                                    }
//                                    else if (rawValue != DBNull.Value && !string.IsNullOrWhiteSpace(rawString))
//                                    {
//                                        // ✅ Data type-based validation
//                                        switch (field.FieldType?.ToLower())
//                                        {
//                                            case "nvarchar":
//                                            case "varchar":
//                                                if (field.Length > 0 && rawString.Length > field.Length)
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': value '{rawString}' exceeds max length {field.Length}.");
//                                                    // continue;
//                                                }
//                                                break;

//                                            case "smallint":
//                                                if (!short.TryParse(rawString, out short smallVal))
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid SMALLINT (-32,768 to 32,767).");
//                                                    // continue;
//                                                }
//                                                break;

//                                            case "int":
//                                            case "rating":
//                                                if (!int.TryParse(rawString, out int intVal))
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid INT (-2,147,483,648 to 2,147,483,647).");
//                                                    // continue;
//                                                }
//                                                break;

//                                            case "bigint":
//                                                if (!long.TryParse(rawString, out long bigVal))
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid BIGINT.");
//                                                    // continue;
//                                                }
//                                                break;

//                                            case "decimal":
//                                            case "numeric":
//                                                if (!decimal.TryParse(rawString, out decimal decVal))
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid DECIMAL/NUMERIC.");
//                                                    // continue;
//                                                }

//                                                // ✅ SQL Precision/Scale check
//                                                var parts = rawString.Replace("-", "").Split('.');
//                                                int digitsBeforeDecimal = parts[0].TrimStart('0').Length; // ignore leading zeros
//                                                int digitsAfterDecimal = (parts.Length > 1) ? parts[1].Length : 0;

//                                                if (digitsBeforeDecimal + digitsAfterDecimal > field.Precision || digitsAfterDecimal > field.Scale)
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add(
//                                                        $"Field '{field.FieldName}': '{rawString}' exceeds DECIMAL({field.Precision},{field.Scale}) range."
//                                                    );
//                                                    // continue;
//                                                }
//                                                break;

//                                            case "float":

//                                                if (!double.TryParse(rawString, out double floatVal))
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid FLOAT.");
//                                                    // continue;
//                                                }
//                                                break;
//                                            case "slider":
//                                                if (field.IsRangeSlider)
//                                                {
//                                                    var parts1 = rawString.Split(',');
//                                                    if (parts1.Length != 2 ||
//                                                        !double.TryParse(parts1[0], out double startVal) ||
//                                                        !double.TryParse(parts1[1], out double endVal))
//                                                    {
//                                                        isValidRow = false;
//                                                        rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid range (expected 'min,max').");
//                                                        break;
//                                                    }

//                                                    // ✅ Range checks
//                                                    if (field.MinValue != null)
//                                                    {
//                                                        if (startVal < field.MinValue || endVal < field.MinValue)
//                                                        {
//                                                            isValidRow = false;
//                                                            rowErrors.Add($"Field '{field.FieldName}': range values must be >= {field.MinValue}.");
//                                                        }
//                                                    }

//                                                    if (field.MaxValue != null)
//                                                    {
//                                                        if (startVal > field.MaxValue || endVal > field.MaxValue)
//                                                        {
//                                                            isValidRow = false;
//                                                            rowErrors.Add($"Field '{field.FieldName}': range values must be <= {field.MaxValue}.");
//                                                        }
//                                                    }

//                                                    // ✅ Optional: ensure logical order
//                                                    if (startVal > endVal)
//                                                    {
//                                                        isValidRow = false;
//                                                        rowErrors.Add($"Field '{field.FieldName}': start value {startVal} is greater than end value {endVal}.");
//                                                    }

//                                                    // ✅ Store normalized string (e.g. "20,70")
//                                                    finalValue = $"{startVal},{endVal}";
//                                                }
//                                                else
//                                                {
//                                                    if (!double.TryParse(rawString, out double floatVal1))
//                                                    {
//                                                        isValidRow = false;
//                                                        rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid FLOAT.");
//                                                        break;
//                                                    }

//                                                    // ✅ Range check
//                                                    if (field.MinValue != null && floatVal1 < field.MinValue)
//                                                    {
//                                                        isValidRow = false;
//                                                        rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is less than minimum {field.MinValue}.");
//                                                    }

//                                                    if (field.MaxValue != null && floatVal1 > field.MaxValue)
//                                                    {
//                                                        isValidRow = false;
//                                                        rowErrors.Add($"Field '{field.FieldName}': '{rawString}' exceeds maximum {field.MaxValue}.");
//                                                    }

//                                                    finalValue = floatVal1; // store validated value


//                                                }
//                                                break;
//                                            case "date":
//                                                if (!DateTime.TryParse(rawString, out DateTime dateVal))
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid DATE.");
//                                                    //continue;
//                                                }
//                                                if (dateVal.TimeOfDay.TotalSeconds != 0)
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': DATE value '{rawString}' contains a time part.");
//                                                    //continue;
//                                                }
//                                                break;
//                                            //case "rangeslider":
//                                            //    var parts1 = rawString.Split(',');
//                                            //    if (parts1.Length != 2 ||
//                                            //        !double.TryParse(parts1[0], out double startVal) ||
//                                            //        !double.TryParse(parts1[1], out double endVal))
//                                            //    {
//                                            //        isValidRow = false;
//                                            //        rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid range (expected 'min,max').");
//                                            //        break;
//                                            //    }

//                                            //    // ✅ Range checks
//                                            //    if (field.MinValue != null)
//                                            //    {
//                                            //        if (startVal < field.MinValue || endVal < field.MinValue)
//                                            //        {
//                                            //            isValidRow = false;
//                                            //            rowErrors.Add($"Field '{field.FieldName}': range values must be >= {field.MinValue}.");
//                                            //        }
//                                            //    }

//                                            //    if (field.MaxValue != null)
//                                            //    {
//                                            //        if (startVal > field.MaxValue || endVal > field.MaxValue)
//                                            //        {
//                                            //            isValidRow = false;
//                                            //            rowErrors.Add($"Field '{field.FieldName}': range values must be <= {field.MaxValue}.");
//                                            //        }
//                                            //    }

//                                            //    // ✅ Optional: ensure logical order
//                                            //    if (startVal > endVal)
//                                            //    {
//                                            //        isValidRow = false;
//                                            //        rowErrors.Add($"Field '{field.FieldName}': start value {startVal} is greater than end value {endVal}.");
//                                            //    }

//                                            //    // ✅ Store normalized string (e.g. "20,70")
//                                            //    finalValue = $"{startVal},{endVal}";
//                                            //    break;

//                                            case "datetime":
//                                            case "datetime2":
//                                            case "smalldatetime":
//                                                if (!DateTime.TryParse(rawString, out _))
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid DATETIME.");
//                                                    //continue;
//                                                }
//                                                break;

//                                            case "time":
//                                            case "timeduration":
//                                                TimeSpan timeVal;

//                                                // Try parse as TimeSpan
//                                                if (TimeSpan.TryParse(rawString, out timeVal)) { }
//                                                // If Excel gave DateTime -> take TimeOfDay
//                                                else if (DateTime.TryParse(rawString, out DateTime dt))
//                                                {
//                                                    timeVal = dt.TimeOfDay;
//                                                }
//                                                // If Excel gave number (OA date fraction)
//                                                else if (double.TryParse(rawString, out double oa))
//                                                {
//                                                    timeVal = TimeSpan.FromDays(oa);
//                                                }
//                                                else
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid TIME/TIMEDURATION.");
//                                                    break;
//                                                }

//                                                // ✅ Correct assignments
//                                                finalValue = timeVal;  // <-- goes into your model (TimeSpan)
//                                                rawValue = timeVal;


//                                                // Validation
//                                                if (timeVal.TotalHours > 23 || timeVal.TotalMinutes > (23 * 60 + 59))
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': time '{rawString}' exceeds 23:59 limit.");
//                                                }
//                                                break;

//                                            case "bit":
//                                                //if (field.IsSwitch) // ✅ Switch mode
//                                                //{
//                                                //    if (!(rawString.Equals(field.SwitchLabel1, StringComparison.OrdinalIgnoreCase) ||
//                                                //          rawString.Equals(field.SwitchLabel2, StringComparison.OrdinalIgnoreCase)))
//                                                //    {
//                                                //        isValidRow = false;
//                                                //        rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not valid. Expected '{field.SwitchLabel1}' or '{field.SwitchLabel2}'.");
//                                                //    }
//                                                //}
//                                                //else
//                                                //{
//                                                if (!(rawString.Equals("0") || rawString.Equals("1") ||
//                                                      rawString.Equals("true", StringComparison.OrdinalIgnoreCase) ||
//                                                      rawString.Equals("false", StringComparison.OrdinalIgnoreCase)))
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid BIT (0/1/true/false).");
//                                                    //continue;
//                                                }
//                                                //}
//                                                break;
//                                            case "money":
//                                                if (!decimal.TryParse(rawString, out decimal moneyVal))
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid MONEY value.");
//                                                    //  continue;
//                                                }
//                                                if (moneyVal < -922337203685477.5808m || moneyVal > 922337203685477.5807m)
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' exceeds MONEY range.");
//                                                    //  continue;
//                                                }
//                                                break;
//                                            case "nvarchar(max)":
//                                            case "captcha":
//                                            case "richtexteditor":
//                                                // No length limit for nvarchar(max)
//                                                break;

//                                            case "varchar(max)":
//                                            case "hyperlink":

//                                                // No length limit for varchar(max)
//                                                break;

//                                            case "colorpicker":
//                                                if (rawString.Length > 50)
//                                                {
//                                                    isValidRow = false;
//                                                    rowErrors.Add($"Field '{field.FieldName}': color value exceeds NVARCHAR(50) limit.");
//                                                    // continue;
//                                                }
//                                                break;

//                                            case "varbinary(max)":
//                                            case "signature":
//                                            case "varbinary":
//                                            case "image":
//                                            case "imageupload":
//                                                // Normally we would check byte[] length, but here rawString likely represents file name/path.
//                                                // You could add actual byte length validation if you convert file to byte[].
//                                                break;



//                                        }

//                                        //                              if ((field.FieldType?.Equals("nvarchar", StringComparison.OrdinalIgnoreCase) == true ||
//                                        // field.FieldType?.Equals("varchar", StringComparison.OrdinalIgnoreCase) == true)
//                                        //&& field.Length > 0)
//                                        //                              {
//                                        //                                  if (rawString.Length > field.Length)
//                                        //                                  {
//                                        //                                      isValidRow = false;
//                                        //                                      rowErrors.Add($"Field '{field.FieldName}': value '{rawString}' exceeds max length {field.Length}.");
//                                        //                                     // continue; // Skip assignment
//                                        //                                  }
//                                        //                              }


//                                        if ((isDropdown || isradiobutton) && isCsvFile)
//                                        {
//                                            var lookupKey = rawString.ToLower();
//                                            if (dropdownLookups.TryGetValue(field.FieldName, out var lookupMap) &&
//                                                lookupMap.TryGetValue(lookupKey, out int id))
//                                            {
//                                                finalValue = id;
//                                            }
//                                            else
//                                            {
//                                                isValidRow = false;
//                                                rowErrors.Add($"Field '{field.FieldName}': lookup value '{rawString}' not found.");
//                                                finalValue = null;
//                                                //continue;
//                                            }
//                                        }
//                                        else if (isCheckboxGroup)
//                                        {
//                                            rawString = rawString.Replace("\\n", "\n");
//                                            var selectedOptions = rawString
//    .Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
//    .Select(v => v.Trim().ToLower())
//    .ToList();

//                                            var ids = new List<int>();

//                                            if (dropdownLookups.TryGetValue(field.FieldName, out var lookupMap))
//                                            {
//                                                foreach (var opt in selectedOptions)
//                                                {
//                                                    if (lookupMap.TryGetValue(opt, out int id))
//                                                    {
//                                                        ids.Add(id);
//                                                    }
//                                                    else
//                                                    {
//                                                        isValidRow = false;
//                                                        rowErrors.Add($"Field '{field.FieldName}': lookup value '{opt}' not found.");
//                                                    }
//                                                }
//                                            }

//                                            // Store for later mapping table insert
//                                            if (!tempcheckboxGroupSelections.ContainsKey(field.FieldName))
//                                                tempcheckboxGroupSelections[field.FieldName] = (field.SourceTableName, new List<(object Instance, List<int> Ids)>());

//                                            tempcheckboxGroupSelections[field.FieldName].Selections.Add((instance, ids));

//                                            // Also set {SourceTableName}Ids property if exists
//                                            var propName = $"{field.SourceTableName}Ids";
//                                            var idsProp = props.FirstOrDefault(p => p.Name.Equals(propName, StringComparison.OrdinalIgnoreCase));
//                                            if (idsProp != null && idsProp.CanWrite)
//                                            {
//                                                idsProp.SetValue(instance, string.Join(",", ids));
//                                            }

//                                            continue; // Skip normal assignment
//                                        }
//                                        else
//                                        {
//                                            finalValue = Convert.ChangeType(
//                                                rawValue,
//                                                Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType
//                                            );
//                                        }
//                                        if (finalValue != null)
//                                            prop.SetValue(instance, finalValue);
//                                    }

//                                }
//                                else
//                                {
//                                    isValidRow = false;
//                                    rowErrors.Add($"Field '{field.FieldName}': column '{field.DisplayName}' not found in Excel");
//                                }
//                            }
//                            catch (Exception ex)
//                            {
//                                isValidRow = false;
//                                rowErrors.Add($"Field '{field.FieldName}': {ex.Message}");
//                            }
//                        }
//                        else
//                        {
//                            isValidRow = false;
//                            rowErrors.Add($"Field '{field.FieldName}' not found in model '{modelType.Name}'");
//                        }
//                    }


//                    // 🆔 Manually map 'Id' from Excel if it exists (even though not in fieldMappings)
//                    var idProp = props.FirstOrDefault(p => p.Name.Equals("ID", StringComparison.OrdinalIgnoreCase));
//                    if (idProp != null && headerMap.TryGetValue("ID", out int idColumnIndex))
//                    {
//                        try
//                        {
//                            var idRaw = row[idColumnIndex];
//                            var idValue = idRaw?.ToString()?.Trim();

//                            if (!string.IsNullOrWhiteSpace(idValue) && idRaw != DBNull.Value)
//                            {
//                                var safeId = Convert.ChangeType(
//                                    idRaw,
//                                    Nullable.GetUnderlyingType(idProp.PropertyType) ?? idProp.PropertyType
//                                );
//                                idProp.SetValue(instance, safeId);
//                            }
//                        }
//                        catch (Exception ex)
//                        {
//                            isValidRow = false;
//                            rowErrors.Add($"Field 'Id': {ex.Message}");
//                        }
//                    }

//                    // ✅ Run table-level validations
//                    var validations = RunPerRecordValidation(tableName, instance);
//                    if (validations != null)
//                    {
//                        var failedValidations = validations
//                            .Where(v => fieldMappings.Any(f =>
//                                f.FieldName.Equals(v.FieldName, StringComparison.OrdinalIgnoreCase) &&
//                                headerMap.ContainsKey(f.DisplayName?.Trim() ?? ""))
//                            ).ToList();

//                        if (failedValidations.Any())
//                        {
//                            isValidRow = false;
//                            foreach (var failure in failedValidations)
//                            {
//                                rowErrors.Add($"Field '{failure.FieldName}': {failure.FailMessage}");
//                            }
//                        }
//                    }
//                    if (isValidRow)
//                    {
//                        successRows.Add(instance!);
//                        foreach (var kvp in tempcheckboxGroupSelections)
//                        {
//                            var fieldName = kvp.Key;
//                            var list = kvp.Value.Selections;

//                            if (!checkboxGroupSelections.ContainsKey(fieldName))
//                            {
//                                checkboxGroupSelections[fieldName] = (kvp.Value.SourceTableName, new List<(object Instance, List<int> Ids)>());
//                            }

//                            checkboxGroupSelections[fieldName].Selections.AddRange(list);
//                        }
//                    }
//                    else
//                    {
//                        failedRows.Add((rowIndex, rowErrors));
//                    }
//                    tempcheckboxGroupSelections.Clear();
//                    rowIndex++;
//                }

//                int insertedCount = 0;



//                if (successRows.Count > 0)
//                {
//                    BulkInsertOrUpdateValidRecords(connection, successRows.Cast<object>().ToList(), modelType, tableName, hasIdColumn, checkboxGroupSelections);

//                    insertedCount = successRows.Count;
//                    Console.WriteLine($"✅ Inserted {insertedCount} valid records into table '{tableName}'.");

//                    connection.Execute("UPDATE Importer SET StatusId = '5', EndDate = GETDATE() WHERE Id = @Id", new { Id = importer.ImporterId });
//                }
//                else
//                {
//                    Console.WriteLine("⚠ No valid rows to insert.");
//                }

//                if (failedRows.Any())
//                {
//                    Console.WriteLine("❌ Rows failed validation:");
//                    foreach (var (idx, errors) in failedRows)
//                    {
//                        Console.WriteLine($"  • Row {idx}:");
//                        errors.ForEach(err => Console.WriteLine($"    - {err}"));
//                    }

//                    string profileName = importer.FileName;
//                    var (rejectedFileBytes, rejectedFileName) = GenerateRejectedFile(failedRows, importedRows, fieldMappings, profileName, hasIdColumn);

//                    connection.Execute(
//                        "UPDATE Importer SET RejectFileContent = @RejectedFile WHERE Id = @Id",
//                        new { RejectedFile = rejectedFileBytes, Id = importer.ImporterId });

//                    connection.Execute("UPDATE Importer SET StatusId = '3', EndDate = GETDATE() WHERE Id = @Id", new { Id = importer.ImporterId });

//                    Console.WriteLine($"❌ Rejection file '{rejectedFileName}' stored in database for Importer ID {importer.ImporterId}");
//                }
//            }
//        }


//        //public void BulkInsertOrUpdateValidRecords(IDbConnection connection, List<object> successRows, Type modelType, string tableName,bool hasIdColumn)
//        //{
//        //    if (successRows == null || successRows.Count == 0)
//        //        return;

//        //    // Register the entity mapping
//        //    DapperPlusManager.Entity(modelType).Table(tableName);

//        //    var listType = typeof(List<>).MakeGenericType(modelType);
//        //    var insertList = (IList)Activator.CreateInstance(listType)!;
//        //    var updateList = (IList)Activator.CreateInstance(listType)!;

//        //    DateTime sqlMinDate = new DateTime(1753, 1, 1);

//        //    PropertyInfo? idProp = modelType.GetProperty("ID");

//        //    foreach (var item in successRows)
//        //    {
//        //        foreach (var prop in modelType.GetProperties())
//        //        {
//        //            if (prop.PropertyType == typeof(DateTime?) || prop.PropertyType == typeof(DateTime))
//        //            {
//        //                var value = prop.GetValue(item);
//        //                if (value is DateTime dt && dt < sqlMinDate)
//        //                {
//        //                    if (prop.PropertyType == typeof(DateTime?))
//        //                        prop.SetValue(item, null);
//        //                    else
//        //                        prop.SetValue(item, sqlMinDate);
//        //                }
//        //            }
//        //        }

//        //        bool isUpdate = false;

//        //        if (idProp != null)
//        //        {
//        //            var idValue = idProp.GetValue(item);
//        //            if (idValue is int intId && intId > 0)
//        //                isUpdate = true;
//        //            else if (idValue is long longId && longId > 0)
//        //                isUpdate = true;
//        //        }

//        //        if (isUpdate)
//        //            updateList.Add(item);
//        //        else
//        //            insertList.Add(item);
//        //    }

//        //    try
//        //    {
//        //        if (insertList.Count > 0)
//        //        {
//        //            var insertArray = listType.GetMethod("ToArray")!.Invoke(insertList, null);

//        //            var bulkInsertMethod = typeof(DapperPlusExtensions)
//        //                .GetMethods()
//        //                .First(m => m.Name == "BulkInsert"
//        //                            && m.IsGenericMethod
//        //                            && m.GetParameters().Length == 2
//        //                            && m.GetParameters()[1].ParameterType.IsArray)
//        //                .MakeGenericMethod(modelType);

//        //            bulkInsertMethod.Invoke(null, new object[] { connection, insertArray });
//        //        }

//        //        if (updateList.Count > 0)
//        //        {
//        //            var updateArray = listType.GetMethod("ToArray")!.Invoke(updateList, null);

//        //            var bulkUpdateMethod = typeof(DapperPlusExtensions)
//        //                .GetMethods()
//        //                .First(m => m.Name == "BulkUpdate"
//        //                            && m.IsGenericMethod
//        //                            && m.GetParameters().Length == 2
//        //                            && m.GetParameters()[1].ParameterType.IsArray)
//        //                .MakeGenericMethod(modelType);

//        //            bulkUpdateMethod.Invoke(null, new object[] { connection, updateArray });
//        //        }
//        //    }
//        //    catch (TargetInvocationException ex)
//        //    {
//        //        Console.WriteLine("💥 BulkInsert/Update failed:");
//        //        Console.WriteLine("Message: " + ex.InnerException?.Message);
//        //        Console.WriteLine("StackTrace: " + ex.InnerException?.StackTrace);
//        //        throw;
//        //    }
//        //}

//        public void BulkInsertOrUpdateValidRecords(IDbConnection connection, List<object> successRows, Type modelType, string tableName, bool hasIdColumn, Dictionary<string, (string SourceTableName, List<(object Instance, List<int> Ids)> Selections)> checkboxGroupSelections)
//        {
//            if (successRows == null || successRows.Count == 0)
//                return;

//            // Register the entity mapping
//            DapperPlusManager.Entity(modelType).Table(tableName);

//            DateTime sqlMinDate = new DateTime(1753, 1, 1);
//            var props = modelType.GetProperties();
//            int minYear = 1700;  // Define a realistic lower bound
//            int maxYear = DateTime.Now.Year + 10; // Optional: limit future years
//            // Normalize DateTime values
//            foreach (var item in successRows)
//            {
//                foreach (var prop in props)
//                {
//                    if (prop.PropertyType == typeof(DateTime?) || prop.PropertyType == typeof(DateTime))
//                    {
//                        var value = prop.GetValue(item);
//                        if (value is DateTime dt && dt < sqlMinDate)
//                        {
//                            if (prop.PropertyType == typeof(DateTime?))
//                                prop.SetValue(item, null);
//                            else
//                                prop.SetValue(item, sqlMinDate);
//                        }
//                    }

//                }
//            }

//            try
//            {

//                bool isNewInsert = !hasIdColumn || successRows.All(r => modelType.GetProperty("ID")!.GetValue(r) == null);

//                if (isNewInsert)
//                {
//                    DapperPlusManager.Entity(modelType)
//                        .Table(tableName)
//                        .Identity("ID"); // fetch generated IDs for new records
//                } // <-- This tells Dapper Plus to fetch generated IDs
//                var listType = typeof(List<>).MakeGenericType(modelType);
//                var typedList = (IList)Activator.CreateInstance(listType)!;

//                foreach (var item in successRows)
//                    typedList.Add(item);

//                var array = listType.GetMethod("ToArray")!.Invoke(typedList, null);
//                var methodName = hasIdColumn ? "BulkUpdate" : "BulkInsert";

//                var bulkMethod = typeof(DapperPlusExtensions)
//                    .GetMethods()
//                    .First(m => m.Name == methodName
//                                && m.IsGenericMethod
//                                && m.GetParameters().Length == 2
//                                && m.GetParameters()[1].ParameterType.IsArray)
//                    .MakeGenericMethod(modelType);

//                bulkMethod.Invoke(null, new object[] { connection, array });

//                if (hasIdColumn)
//                {
//                    var mainIds = successRows
//                        .Select(r => modelType.GetProperty("ID")!.GetValue(r))
//                        .Where(id => id != null)
//                        .Distinct()
//                        .ToList();

//                    foreach (var fieldName in checkboxGroupSelections.Keys)
//                    {
//                        string mappingTableName = $"{tableName}_{fieldName}";
//                        string mainTableIdColumn = $"{tableName}ID";

//                        var deleteSql = $"DELETE FROM {mappingTableName} WHERE {mainTableIdColumn} IN @Ids";
//                        connection.ExecuteAsync(deleteSql, new { Ids = mainIds });
//                    }
//                }


//                foreach (var kvp in checkboxGroupSelections)
//                {
//                    var fieldName = kvp.Key;                       // checkbox field name (string)
//                    var sourceTableName = kvp.Value.SourceTableName;  // source table name (string)
//                    var mappings = kvp.Value.Selections;
//                    // list of (instance, ids)

//                    string mappingTableName = $"{tableName}_{fieldName}";
//                    string mainTableIdColumn = $"{tableName}ID";
//                    string sourceTableIdColumn = $"{sourceTableName}ID";



//                    // Get mapping type from existing class
//                    var mappingType = Type.GetType($"Models.{mappingTableName}, Models");

//                    if (mappingType == null)
//                        throw new InvalidOperationException($"Type {mappingTableName} not found in namespace.");

//                    // Configure Dapper Plus
//                    DapperPlusManager.Entity(mappingType).Table(mappingTableName);

//                    var mappingListType = typeof(List<>).MakeGenericType(mappingType);
//                    var mappingList = (IList)Activator.CreateInstance(mappingListType)!;

//                    foreach (var (instance, ids) in mappings)
//                    {
//                        var mainId = modelType.GetProperty("ID")!.GetValue(instance);
//                        foreach (var sourceId in ids)
//                        {
//                            var mappingInstance = Activator.CreateInstance(mappingType)!;
//                            mappingType.GetProperty(mainTableIdColumn)!.SetValue(mappingInstance, mainId);
//                            mappingType.GetProperty(sourceTableIdColumn)!.SetValue(mappingInstance, sourceId);
//                            mappingList.Add(mappingInstance);
//                        }
//                    }

//                    var mappingArray = mappingListType.GetMethod("ToArray")!.Invoke(mappingList, null);
//                    var bulkInsertMethod = typeof(DapperPlusExtensions)
//                        .GetMethods()
//                        .First(m => m.Name == "BulkInsert"
//                                    && m.IsGenericMethod
//                                    && m.GetParameters().Length == 2
//                                    && m.GetParameters()[1].ParameterType.IsArray)
//                        .MakeGenericMethod(mappingType);

//                    bulkInsertMethod.Invoke(null, new object[] { connection, mappingArray });
//                }

//            }
//            catch (TargetInvocationException ex)
//            {
//                Console.WriteLine("💥 Bulk operation failed:");
//                Console.WriteLine("Message: " + ex.InnerException?.Message);
//                Console.WriteLine("StackTrace: " + ex.InnerException?.StackTrace);
//                throw;
//            }
//        }





//        private static List<Validation> RunPerRecordValidation(string tableName, object record)
//        {
//            string methodName = $"ValidateTable_{tableName}";
//            string ruleClassName = $"{tableName}Rule";
//            string fullClassName = $"Infrastructure.{ruleClassName}, Infrastructure";

//            Type validatorType = Type.GetType(fullClassName);

//            if (validatorType == null)
//            {
//              //  throw new Exception($"Validator class '{ruleClassName}' not found.");

//                return null;
//            }

//            var method = validatorType.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance);
//            if (method == null)
//            {
//                //throw new Exception($"Validation method '{methodName}' not found in '{ruleClassName}'.");

//                return null;
//            }

//            var validatorInstance = Activator.CreateInstance(validatorType);
//            var task = method.Invoke(validatorInstance, new object[] { record }) as Task<List<Validation>>;
//            if (task == null)
//            {
//                throw new Exception("The validation method did not return Task<List<Validation>>.");
//            }

//            var result = task.Result; // or await task if this method is async
//            return result ?? new List<Validation>();


//        }

//        private static IList CreateTypedList(Type modelType)
//        {
//            var listType = typeof(List<>).MakeGenericType(modelType);
//            return (IList)Activator.CreateInstance(listType)!;
//        }
//        private Type? GetModelTypeByTableName(string tableName)
//        {

//            var assembly = AppDomain.CurrentDomain.GetAssemblies()
//                .FirstOrDefault(a => a.GetName().Name == "Models"); // replace with actual name

//            if (assembly == null)
//                return null;

//            return assembly.GetTypes()
//                .FirstOrDefault(t => t.IsClass &&
//                                     t.Name.Equals(tableName, StringComparison.OrdinalIgnoreCase));
//        }
//        private (byte[] FileBytes, string FileName) GenerateRejectedFile(
//      List<(int RowIndex, List<string> Errors)> failedRows,
//      List<DataRow> allRows,
//      List<ImportMetadata> fieldMappings,
//      string profileNameWithExtension, bool hasIdColumn)
//        {
//            var extension = Path.GetExtension(profileNameWithExtension)?.ToLower();
//            string originalPath = $@"C:\Users\Admin\Downloads\{profileNameWithExtension}";
//            return extension switch
//            {
//                ".csv" => GenerateRejectedCsv(failedRows, allRows, fieldMappings, profileNameWithExtension, hasIdColumn),
//                ".xls" or ".xlsx" => OverwriteWithFailedRowsExcel(originalPath, allRows, failedRows, fieldMappings),
//                _ => throw new NotSupportedException($"Unsupported file type: {extension}")
//            };
//        }


//        private (byte[] FileBytes, string FileName) GenerateRejectedExcel(
//      List<(int RowIndex, List<string> Errors)> failedRows,
//      List<DataRow> allRows,
//      List<ImportMetadata> fieldMappings,
//      string profileName, bool hasIdColumn)
//        {
//            using var workbook = new XLWorkbook();
//            var worksheet = workbook.Worksheets.Add("Rejected Records");

//            // Use only distinct DisplayNames
//            var displayNameToFieldMap = fieldMappings
//                .Where(f => !string.IsNullOrWhiteSpace(f.DisplayName))
//                .GroupBy(f => f.DisplayName.Trim())
//                .ToDictionary(g => g.Key, g => g.First());

//            var displayNames = displayNameToFieldMap.Keys.ToList();

//            // If hasIdColumn is true, insert "Id" as the first column
//            int colOffset = hasIdColumn ? 1 : 0;

//            // Write headers
//            if (hasIdColumn)
//            {
//                worksheet.Cell(1, 1).Value = "ID";
//                worksheet.Cell(1, 1).Style.Font.Bold = true;
//            }

//            for (int i = 0; i < displayNames.Count; i++)
//            {
//                worksheet.Cell(1, i + 1 + colOffset).Value = displayNames[i];
//                worksheet.Cell(1, i + 1 + colOffset).Style.Font.Bold = true;
//            }

//            int newRow = 2;
//            foreach (var (rowIndex, errors) in failedRows)
//            {
//                var dataRow = allRows[rowIndex - 1]; // Excel row is 1-based

//                // Dictionary of FieldName → List of error messages
//                var errorDict = new Dictionary<string, List<string>>();
//                foreach (var error in errors)
//                {
//                    var match = Regex.Match(error, @"Field '(.+?)': (.+)");
//                    if (match.Success)
//                    {
//                        var fieldName = match.Groups[1].Value;
//                        var message = match.Groups[2].Value;

//                        if (!errorDict.ContainsKey(fieldName))
//                            errorDict[fieldName] = new List<string>();

//                        errorDict[fieldName].Add(message);
//                    }
//                }

//                int currentCol = 1;

//                // Write Id column if enabled
//                if (hasIdColumn && dataRow.Table.Columns.Contains("ID"))
//                {
//                    var idValue = dataRow["ID"]?.ToString();
//                    worksheet.Cell(newRow, currentCol).SetValue(idValue);
//                    currentCol++;
//                }

//                // Write other columns
//                for (int i = 0; i < displayNames.Count; i++)
//                {
//                    var displayName = displayNames[i];
//                    var field = displayNameToFieldMap[displayName];

//                    int colIndex = dataRow.Table.Columns.IndexOf(displayName);
//                    object? value = (colIndex >= 0 && colIndex < dataRow.ItemArray.Length)
//                        ? dataRow[colIndex]
//                        : null;

//                    var cell = worksheet.Cell(newRow, currentCol);
//                    cell.SetValue(value?.ToString());

//                    if (errorDict.TryGetValue(field.FieldName, out var comments))
//                    {
//                        string fullComment = string.Join(", ", comments);
//                        cell.GetComment().AddText(fullComment);
//                        cell.Style.Fill.BackgroundColor = XLColor.LightPink;
//                    }

//                    currentCol++;
//                }

//                newRow++;
//            }

//            worksheet.Columns().AdjustToContents();

//            using var ms = new MemoryStream();
//            workbook.SaveAs(ms);

//            string safeProfileName = Regex.Replace(profileName, @"[^\w\-]", "_");
//            string fileName = $"{safeProfileName}_Rejected.xlsx";

//            return (ms.ToArray(), fileName);
//        }




//        //private (byte[] FileBytes, string FileName) OverwriteWithRejectedRows(
//        //string originalFilePath,
//        //List<(int RowIndex, List<string> Errors)> failedRows,
//        //List<DataRow> allRows,
//        //List<ImportMetadata> fieldMappings,
//        //string profileName,
//        //bool hasIdColumn)
//        //{
//        //    using var workbook = new XLWorkbook(originalFilePath);
//        //    var worksheet = workbook.Worksheets.First();

//        //    // Clear everything except header
//        //    foreach (var r in worksheet.RowsUsed().Skip(1))
//        //    {
//        //        r.Clear();
//        //    }

//        //    // Build DisplayName → Field mapping
//        //    var displayNameToFieldMap = fieldMappings
//        //        .Where(f => !string.IsNullOrWhiteSpace(f.DisplayName))
//        //        .GroupBy(f => f.DisplayName.Trim())
//        //        .ToDictionary(g => g.Key, g => g.First());

//        //    var displayNames = displayNameToFieldMap.Keys.ToList();
//        //    int colOffset = hasIdColumn ? 1 : 0;

//        //    // Write headers again (to ensure fresh formatting)
//        //    if (hasIdColumn)
//        //    {
//        //        worksheet.Cell(1, 1).Value = "ID";
//        //        worksheet.Cell(1, 1).Style.Font.Bold = true;
//        //    }

//        //    for (int i = 0; i < displayNames.Count; i++)
//        //    {
//        //        worksheet.Cell(1, i + 1 + colOffset).Value = displayNames[i];
//        //        worksheet.Cell(1, i + 1 + colOffset).Style.Font.Bold = true;
//        //    }

//        //    // Write only failed rows
//        //    int newRow = 2;
//        //    foreach (var (rowIndex, errors) in failedRows)
//        //    {
//        //        var dataRow = allRows[rowIndex - 1];

//        //        var errorDict = new Dictionary<string, List<string>>();
//        //        foreach (var error in errors)
//        //        {
//        //            var match = Regex.Match(error, @"Field '(.+?)': (.+)");
//        //            if (match.Success)
//        //            {
//        //                var fieldName = match.Groups[1].Value;
//        //                var message = match.Groups[2].Value;

//        //                if (!errorDict.ContainsKey(fieldName))
//        //                    errorDict[fieldName] = new List<string>();

//        //                errorDict[fieldName].Add(message);
//        //            }
//        //        }

//        //        int currentCol = 1;

//        //        // Write ID column if enabled
//        //        if (hasIdColumn && dataRow.Table.Columns.Contains("ID"))
//        //        {
//        //            worksheet.Cell(newRow, currentCol).Value = dataRow["ID"]?.ToString();
//        //            currentCol++;
//        //        }

//        //        // Write other columns
//        //        for (int i = 0; i < displayNames.Count; i++)
//        //        {
//        //            var displayName = displayNames[i];
//        //            var field = displayNameToFieldMap[displayName];

//        //            int colIndex = dataRow.Table.Columns.IndexOf(displayName);
//        //            object? value = (colIndex >= 0 && colIndex < dataRow.ItemArray.Length)
//        //                ? dataRow[colIndex]
//        //                : null;

//        //            var cell = worksheet.Cell(newRow, currentCol);
//        //            cell.Value = value?.ToString();

//        //            if (errorDict.TryGetValue(field.FieldName, out var comments))
//        //            {
//        //                string fullComment = string.Join(", ", comments);
//        //                cell.GetComment().AddText(fullComment);
//        //                cell.Style.Fill.BackgroundColor = XLColor.LightPink;
//        //            }

//        //            currentCol++;
//        //        }

//        //        newRow++;
//        //    }

//        //    worksheet.Columns().AdjustToContents();

//        //    // Overwrite original file
//        //    workbook.SaveAs(originalFilePath);

//        //    // Also return as bytes + filename
//        //    using var ms = new MemoryStream();
//        //    workbook.SaveAs(ms);

//        //    string safeProfileName = Regex.Replace(profileName, @"[^\w\-]", "_");
//        //    string fileName = $"{safeProfileName}_Rejected.xlsx";

//        //    return (ms.ToArray(), fileName);
//        //}


//        private (byte[] FileBytes, string FileName) OverwriteWithFailedRowsExcel(
//            string originalPath,
//            List<DataRow> allRows,
//            List<(int RowIndex, List<string> Errors)> failedRows,
//            List<ImportMetadata> fieldMappings)
//        {
//            using var workbook = new XLWorkbook(originalPath);
//            var worksheet = workbook.Worksheets.First();

//            // Map DisplayName -> Field metadata
//            var displayNameToFieldMap = fieldMappings
//                .Where(f => !string.IsNullOrWhiteSpace(f.DisplayName))
//                .ToDictionary(f => f.DisplayName.Trim(), f => f, StringComparer.OrdinalIgnoreCase);

//            // --- Collect failed row indexes as Excel rows ---
//            var failedExcelRows = new HashSet<int>();
//            foreach (var (rowIndex, errors) in failedRows)
//            {
//                int excelRow = rowIndex + 1;  // +2 because header is row 1
//                failedExcelRows.Add(excelRow);

//                var xlRow = worksheet.Row(excelRow);
//                var fieldErrors = new Dictionary<string, List<string>>();

//                foreach (var error in errors)
//                {
//                    var m = Regex.Match(error, @"Field '(.+?)': (.+)");
//                    if (!m.Success) continue;

//                    string fieldName = m.Groups[1].Value;
//                    string message = m.Groups[2].Value;

//                    if (!fieldErrors.TryGetValue(fieldName, out var list))
//                    {
//                        list = new List<string>();
//                        fieldErrors[fieldName] = list;
//                    }
//                    list.Add(message);
//                }

//                int lastCol = worksheet.LastColumnUsed()?.ColumnNumber() ?? 1;
//                for (int col = 1; col <= lastCol; col++)
//                {
//                    string header = worksheet.Cell(1, col).GetString().Trim();
//                    if (string.IsNullOrEmpty(header)) continue;
//                    if (!displayNameToFieldMap.TryGetValue(header, out var meta)) continue;

//                    if (fieldErrors.TryGetValue(meta.FieldName, out var comments))
//                    {
//                        var cell = xlRow.Cell(col);
//                        string fullComment = string.Join(", ", comments);

//                        var comment = cell.GetComment();
//                        comment.ClearText();
//                        comment.AddText(fullComment);

//                        cell.Style.Fill.BackgroundColor = XLColor.LightPink;
//                    }
//                }
//            }

//            // --- Delete all non-failed rows safely ---
//            int lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 1;
//            for (int r = lastRow; r >= 2; r--)
//            {
//                if (!failedExcelRows.Contains(r))
//                    worksheet.Row(r).Delete();
//            }

//            workbook.SaveAs(originalPath);
//            return (File.ReadAllBytes(originalPath), Path.GetFileName(originalPath));
//        }













//        private (byte[] FileBytes, string FileName) GenerateRejectedCsv(
//      List<(int RowIndex, List<string> Errors)> failedRows,
//      List<DataRow> allRows,
//      List<ImportMetadata> fieldMappings,
//      string profileName, bool hasIdColumn)
//        {
//            var displayNameToFieldMap = fieldMappings
//                .Where(f => !string.IsNullOrWhiteSpace(f.DisplayName))
//                .GroupBy(f => f.DisplayName.Trim())
//                .ToDictionary(g => g.Key, g => g.First());

//            var displayNames = displayNameToFieldMap.Keys.ToList();
//            var errorSummaryCol = "Error Summary";

//            using var ms = new MemoryStream();
//            using var writer = new StreamWriter(ms, Encoding.UTF8);

//            // Build header row
//            var headerParts = new List<string>();
//            if (hasIdColumn)
//                headerParts.Add("Id");

//            headerParts.AddRange(displayNames.Select(EscapeCsvValue));
//            headerParts.Add(EscapeCsvValue(errorSummaryCol));
//            writer.WriteLine(string.Join(",", headerParts));

//            foreach (var (rowIndex, errors) in failedRows)
//            {
//                var dataRow = allRows[rowIndex - 1]; // Excel row is 1-based

//                // Dictionary of FieldName → List of error messages
//                var errorDict = new Dictionary<string, List<string>>();
//                foreach (var error in errors)
//                {
//                    var match = Regex.Match(error, @"Field '(.+?)': (.+)");
//                    if (match.Success)
//                    {
//                        var fieldName = match.Groups[1].Value;
//                        var message = match.Groups[2].Value;

//                        if (!errorDict.ContainsKey(fieldName))
//                            errorDict[fieldName] = new List<string>();

//                        errorDict[fieldName].Add(message);
//                    }
//                }

//                string errorSummary = "";
//                var values = new List<string>();

//                // Write Id value if required
//                if (hasIdColumn)
//                {
//                    string? idValue = dataRow.Table.Columns.Contains("Id") ? dataRow["Id"]?.ToString() : "";
//                    values.Add(EscapeCsvValue(idValue));
//                }

//                foreach (var displayName in displayNames)
//                {
//                    var field = displayNameToFieldMap[displayName];
//                    int colIndex = dataRow.Table.Columns.IndexOf(displayName);
//                    object? value = (colIndex >= 0 && colIndex < dataRow.ItemArray.Length)
//                        ? dataRow[colIndex]
//                        : "";

//                    if (errorDict.TryGetValue(field.FieldName, out var comments))
//                    {
//                        string fullComment = string.Join(" | ", comments);
//                        errorSummary += $"{displayName}: {fullComment}; ";
//                    }

//                    values.Add(EscapeCsvValue(value?.ToString()));
//                }

//                values.Add(EscapeCsvValue(errorSummary.Trim()));
//                writer.WriteLine(string.Join(",", values));
//            }

//            writer.Flush();
//            var resultBytes = ms.ToArray();

//            string safeProfileName = Regex.Replace(profileName, @"[^\w\-]", "_");
//            string fileName = $"{safeProfileName}_Rejected.csv";

//            return (resultBytes, fileName);
//        }


//        private string EscapeCsvValue(string? value)
//        {
//            if (string.IsNullOrEmpty(value))
//                return "";

//            value = value.Replace("\"", "\"\"");
//            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
//                return $"\"{value}\"";

//            return value;
//        }





//        private static List<DataRow> ReadFile(string filePath, List<string> dropdownFields, List<string> radiofields)
//        {
//            string extension = Path.GetExtension(filePath).ToLower();

//            if (extension == ".csv")
//            {
//                return ReadCsvFile(filePath);
//            }
//            else if (extension == ".xls" || extension == ".xlsx")
//            {
//                return ReadExcelFile(filePath, dropdownFields, radiofields);
//            }
//            else
//            {
//                Console.WriteLine($"Unsupported file format: {extension}. Please use .csv, .xls, or .xlsx files.");
//                return null;
//            }
//        }

//        private static List<DataRow> ReadExcelFile(string filePath, List<string> dropdownFields, List<string> radiofields)
//        {
//            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

//            using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
//            using var reader = ExcelReaderFactory.CreateReader(stream);

//            var conf = new ExcelDataSetConfiguration
//            {
//                ConfigureDataTable = _ => new ExcelDataTableConfiguration
//                {
//                    UseHeaderRow = true // For main table
//                }
//            };

//            var dataSet = reader.AsDataSet(conf);

//            if (dataSet.Tables.Count == 0)
//            {
//                Console.WriteLine("No worksheets found in the Excel file.");
//                return new List<DataRow>();
//            }

//            var mainTable = dataSet.Tables[0];
//            var result = mainTable.AsEnumerable().ToList();

//            // 🔁 Re-open stream to read HiddenData with UseHeaderRow = false
//            using var stream2 = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
//            using var reader2 = ExcelReaderFactory.CreateReader(stream2);

//            var hiddenConf = new ExcelDataSetConfiguration
//            {
//                ConfigureDataTable = _ => new ExcelDataTableConfiguration
//                {
//                    UseHeaderRow = false // To preserve Asset1 etc.
//                }
//            };

//            var hiddenDataSet = reader2.AsDataSet(hiddenConf);
//            var hiddenData = hiddenDataSet.Tables.Cast<DataTable>().FirstOrDefault(t => t.TableName == "HiddenData");

//            if (hiddenData == null)
//            {
//                Console.WriteLine("No 'HiddenData' sheet found. Skipping dropdown/radiobutton mapping.");
//                return result;
//            }

//            // 🗺️ Build display → ID mappings from HiddenData sheet
//            var mappings = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

//            for (int col = 0; col < hiddenData.Columns.Count; col += 2)
//            {
//                var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

//                for (int row = 0; row < hiddenData.Rows.Count; row++)
//                {
//                    var display = hiddenData.Rows[row][col]?.ToString();
//                    var id = (col + 1 < hiddenData.Columns.Count) ? hiddenData.Rows[row][col + 1]?.ToString() : null;

//                    if (!string.IsNullOrEmpty(display) && !string.IsNullOrEmpty(id))
//                        map[display.Trim()] = id.Trim();
//                }

//                // Dynamically name mapping group using first value
//                string headerKey = hiddenData.Rows[0][col]?.ToString() ?? $"List_{col}";
//                headerKey = System.Text.RegularExpressions.Regex.Replace(headerKey, @"\d+$", "").Trim(); // Remove trailing numbers
//                if (map.Count > 0)
//                    mappings[headerKey] = map;
//            }

//            // ✅ Merge both dropdown and radio fields
//            var fieldsToMap = dropdownFields.Concat(radiofields).Distinct(StringComparer.OrdinalIgnoreCase);

//            // 🔁 Replace display text with IDs in both dropdown & radio fields
//            foreach (var row in result)
//            {
//                foreach (var field in fieldsToMap)
//                {
//                    if (!mainTable.Columns.Contains(field))
//                        continue;

//                    var displayValue = row[field]?.ToString();
//                    if (string.IsNullOrWhiteSpace(displayValue))
//                        continue;

//                    // Try all mappings to find a match
//                    foreach (var map in mappings.Values)
//                    {
//                        if (map.TryGetValue(displayValue, out var id))
//                        {
//                            row[field] = id;
//                            break;
//                        }
//                    }
//                }
//            }

//            Console.WriteLine($"✅ Successfully read and mapped {result.Count} rows from Excel.");
//            return result;
//        }






//        private static List<DataRow> ReadCsvFile(string filePath)
//        {
//            try
//            {
//                DataTable dataTable = new DataTable();
//                string[] headers = File.ReadLines(filePath).First().Split(',');

//                foreach (string header in headers)
//                {
//                    dataTable.Columns.Add(header.Trim('"').Trim());
//                }

//                bool isFirstLine = true;
//                foreach (string line in File.ReadLines(filePath))
//                {
//                    if (isFirstLine)
//                    {
//                        isFirstLine = false;
//                        continue;
//                    }

//                    List<string> fields = ParseCsvLine(line);
//                    if (fields.Count != headers.Length)
//                    {
//                        Console.WriteLine($"Warning: Line skipped due to incorrect field count: {line}");
//                        continue;
//                    }

//                    DataRow row = dataTable.NewRow();
//                    for (int i = 0; i < headers.Length; i++)
//                    {
//                        row[i] = fields[i];
//                    }
//                    dataTable.Rows.Add(row);
//                }

//                return dataTable.AsEnumerable().ToList();
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error reading CSV file: {ex.Message}");
//                return null;
//            }
//        }

//        private static List<string> ParseCsvLine(string line)
//        {
//            List<string> result = new List<string>();
//            bool inQuotes = false;
//            StringBuilder field = new StringBuilder();

//            for (int i = 0; i < line.Length; i++)
//            {
//                char c = line[i];

//                if (c == '"')
//                {
//                    if (i + 1 < line.Length && line[i + 1] == '"')
//                    {
//                        field.Append('"');
//                        i++;
//                    }
//                    else
//                    {
//                        inQuotes = !inQuotes;
//                    }
//                }
//                else if (c == ',' && !inQuotes)
//                {
//                    result.Add(field.ToString());
//                    field.Clear();
//                }
//                else
//                {
//                    field.Append(c);
//                }
//            }

//            result.Add(field.ToString());
//            return result;
//        }



//    }
//}

//public class ImportMetadata
//{
//    public int ImporterId { get; set; }
//    public int ProfileId { get; set; }
//    public bool IsSwitch { get; set; }
//    public string? SwitchLabel1 { get; set; }
//    public string? SwitchLabel2 { get; set; }
//    public int? Length { get; set; }
//    public int? Precision { get; set; }
//    public int? MinValue { get; set; }
//    public int? MaxValue { get; set; }
//    public int? Scale { get; set; }
//    public string SourceTableName { get; set; }
//    public string SourceTextFieldName { get; set; }

//    public string FileName { get; set; }
//    public string FieldType { get; set; }
//    public string DisplayName { get; set; }
//    public byte[] FileContent { get; set; }
//    public int TableId { get; set; }
//    public bool Mandatory { get; set; }
//    public bool IsRangeSlider { get; set; }
//    public string TableName { get; set; } // New
//    public string FieldName { get; set; }
//    public int TabIndex { get; set; }

//}






using ClosedXML.Excel;
using Dapper;
using Entities.Enums;
using Entities.Models.RuleCriteria;



//using DocumentFormat.OpenXml.Spreadsheet;

using Microsoft.Extensions.Configuration;

using Serilog;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Telerik.Windows.Documents.Spreadsheet.FormatProviders.OpenXml.Xlsx;
using Telerik.Windows.Documents.Spreadsheet.Model;

using Z.Dapper.Plus;
using static DapperDB.DapperDbContext;
namespace BackGroundServices
{
    class ImportBulkInsert
    {
        //static void Main(string[] args)
        //{
        //    Console.WriteLine("Starting Excel/CSV to SQL Server Import Process for Student Data...");
        //    var stopwatch = Stopwatch.StartNew();

        //    try
        //    {
        //        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        //        // ✅ Step 1: Build the configuration object from appsettings.json
        //        IConfiguration configuration = new ConfigurationBuilder()
        //            .SetBasePath(Directory.GetCurrentDirectory())
        //            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        //            .Build();

        //        // ✅ Step 2: Create context using that configuration
        //        var dbContext = new DbContext(configuration);
        //        var importer = new Import(dbContext);
        //        importer.ImportData();
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error occurred: {ex.Message}");
        //        Console.WriteLine(ex.StackTrace);
        //    }

        //    stopwatch.Stop();
        //    Console.WriteLine($"Process completed in {stopwatch.Elapsed.TotalSeconds:F2} seconds. Press any key to exit.");
        //    Console.ReadKey();
        //}
        public static void Run(string[] args)
        {  // Initialize Serilog logger
            string basePath = Directory.GetCurrentDirectory();
            if (basePath.Contains(@"\bin\"))
            {
                basePath = basePath.Substring(0, basePath.IndexOf(@"\bin\"));
            }

            // Final log folder path
            string logPath = Path.Combine(basePath, "logs");

            // ✅ Create the "logs" folder if it doesn't exist
            if (!Directory.Exists(logPath))
            {
                Directory.CreateDirectory(logPath);
                Console.WriteLine($"Created folder: {logPath}");
            }

     

            // ✅ Create a unique log file for each program run
            string logFileName = $"app_{DateTime.Now:yyyyMMdd_HHmmss}.log";
            string fullLogPath = Path.Combine(logPath, logFileName);

            // ✅ Initialize Serilog
            Serilog.Log.Logger = new LoggerConfiguration()
                 .WriteTo.Console()
                 .WriteTo.File(
                     fullLogPath,
                     rollingInterval: RollingInterval.Infinite, // no daily roll — one file per run
                     shared: true)
                 .CreateLogger();

            Console.WriteLine("Starting Excel/CSV to SQL Server Import Process for  Data...");
            var stopwatch = Stopwatch.StartNew();

            // Generate a unique RequestId for this execution (like TraceIdentifier in API)
            string requestId = Guid.NewGuid().ToString();


            try
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                // ✅ Step 1: Build the configuration object from appsettings.json
                IConfiguration configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                // ✅ Step 2: Create context using that configuration
                var dbContext = new DbContext(configuration);
                var importer = new Import(dbContext);
                Log.Information("Starting import process | {Method} | RequestId: {RequestId}",
               MethodBase.GetCurrentMethod()?.Name ?? "UnknownMethod", requestId);

                importer.ImportData(); // Your import logic here

                Log.Information("Import process completed successfully | {Method} | RequestId: {RequestId}",
                    MethodBase.GetCurrentMethod()?.Name ?? "UnknownMethod", requestId);

            }
            catch (Exception ex)
            {
                string GetFullExceptionMessage(Exception ex)
                {
                    if (ex == null) return string.Empty;
                    return ex.Message + (ex.InnerException != null ? " --> " + GetFullExceptionMessage(ex.InnerException) : "");
                }

                Log.Error(ex, "Exception in {Method} | RequestId: {RequestId} | Full Exception: {FullException}",
                    MethodBase.GetCurrentMethod()?.Name ?? "UnknownMethod",
                    requestId,
                    GetFullExceptionMessage(ex));
                Console.WriteLine($"Error occurred: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
            finally
            {
                stopwatch.Stop();
                Console.WriteLine($"Process completed in {stopwatch.Elapsed.TotalSeconds:F2} seconds. Press any key to exit.");

                Log.Information("Process completed in {ElapsedSeconds} seconds | {Method} | RequestId: {RequestId}",
                    stopwatch.Elapsed.TotalSeconds, MethodBase.GetCurrentMethod()?.Name ?? "UnknownMethod", requestId);

                Log.CloseAndFlush();
            }


           // Console.ReadKey();
        }


    }
    public class Import
    {
        private readonly DbContext _context;


        public Import(DbContext context)
        {
            _context = context;

        }
        public void ImportData()
        {
            using var connection = _context.CreateConnection();

            var importData = connection.Query<ImportMetadata>(@"
        SELECT 
    imp.Id AS ImporterId,
    imp.ProfileId,
    imp.FileName,
    imp.FileContent,
    prof.TableId,
    td.Name AS TableName,
    field.FieldName,
    fd.DisplayName,
	std.Name As SourceTableName,
      ft.Name AS FieldType,     
	  textFd.Name As SourceTextFieldName,
      fd.Length,
	  fd.Scale,
	  fd.Precision,
	pkt.Name As PrimaryKeyName,
	pkt.Type As PrimaryKeyType,
 fd.RangeSlider,
 fd.MinValue,
	  fd.MaxValue,
fd.Mandatory
FROM Importer imp
INNER JOIN ImportProfile prof ON imp.ProfileId = prof.ID
INNER JOIN ImportProfileField field ON field.ProfileId = prof.ID
INNER JOIN TableDefination td ON td.ID = prof.TableId

LEFT JOIN FieldDefination fd ON fd.ID = field.FieldId
LEFT JOIN FieldType ft ON ft.ID = fd.TypeId
LEFT JOIN TableDefination std ON std.ID = fd.SourceTableId
LEFT JOIN FieldDefination textFd ON textFd.ID = fd.TextFieldId
LEFT JOIN PrimaryKeyType pkt ON pkt.ID =  prof.TableId
WHERE imp.StatusId = '1'
ORDER BY imp.Id;
    ").ToList();

            if (!importData.Any())
            {
                Console.WriteLine("No pending import records found.");
                return;
            }

            var groupedImports = importData.GroupBy(x => x.ImporterId);





            foreach (var importGroup in groupedImports)
            {
                var importer = importGroup.First();
                connection.Execute("UPDATE Importer SET StatusId = '2', StartDate = GETDATE() WHERE Id = @Id", new { Id = importer.ImporterId });

                string tableName = importer.TableName;

                Console.WriteLine($"\n▶ Processing Importer ID {importer.ImporterId}, Table: {tableName}, File: {importer.FileName}");

                var modelType = GetModelTypeByTableName(tableName);
                if (modelType == null)
                {
                    Console.WriteLine($"❌ Model class '{tableName}' not found.");
                    continue;
                }

                string tempFilePath = Path.Combine(@"C:\Users\Admin\Downloads", importer.FileName);
                File.WriteAllBytes(tempFilePath, importer.FileContent);
                // Extract dropdown display names for later use in Excel mapping
                //        var datetimeFields = importData
                //            .Where(x => x.FieldType?.Equals("datetime", StringComparison.OrdinalIgnoreCase) == true)
                //            .Select(x => x.DisplayName?.Trim())
                //            .Distinct()
                //            .ToList();
                //        var timeFields = importData
                //     .Where(x => x.FieldType?.Equals("timespan", StringComparison.OrdinalIgnoreCase) == true)
                //     .Select(x => x.DisplayName?.Trim())
                //     .Distinct()
                //     .ToList();
                //        var dateFields = importData
                //.Where(x => x.FieldType?.Equals("date", StringComparison.OrdinalIgnoreCase) == true)
                //.Select(x => x.DisplayName?.Trim())
                //.Distinct()
                //.ToList();
                var datetimeFields = importData
            .Where(x => x.FieldType == FieldTypeEnum.Datetime)
            .Select(x => x.DisplayName?.Trim())
            .Where(name => !string.IsNullOrEmpty(name))
            .Distinct()
            .ToList();

                var timeFields = importData
                    .Where(x => x.FieldType == FieldTypeEnum.Timeduration)
                    .Select(x => x.DisplayName?.Trim())
                    .Where(name => !string.IsNullOrEmpty(name))
                    .Distinct()
                    .ToList();

                var dateFields = importData
                    .Where(x => x.FieldType == FieldTypeEnum.Date)
                    .Select(x => x.DisplayName?.Trim())
                    .Where(name => !string.IsNullOrEmpty(name))
                    .Distinct()
                    .ToList();


                //            var dropdownLookups = new Dictionary<string, Dictionary<string, object>>();


                //                foreach (var field in importData.Where(f =>
                //f.FieldType.Equals("dropdown", StringComparison.OrdinalIgnoreCase) ||
                //f.FieldType.Equals("radiogroup", StringComparison.OrdinalIgnoreCase)))
                //                {
                //                    string sql = $"SELECT Id, [{field.SourceTextFieldName}] AS Name FROM [{field.SourceTableName}]";

                //                    // Use dynamic query to get IDs as object, e.g., object can be int, long, Guid, etc.
                //                    var records = connection.Query(sql);

                //                    // Convert records to dictionary<string, object>
                //                    var lookup = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

                //                    foreach (var rec in records)
                //                    {
                //                        var idValue = (object)rec.Id; // or rec.Id dynamically fetched
                //                        var nameValue = ((string)rec.Name)?.Trim().ToLower();

                //                        if (!string.IsNullOrWhiteSpace(nameValue) && !lookup.ContainsKey(nameValue))
                //                        {
                //                            lookup[nameValue] = idValue;
                //                        }
                //                    }

                //                    dropdownLookups[field.FieldName] = lookup;
                //                }



                //            // For checkboxgroup - regardless of file type
                //            foreach (var field in importData.Where(f =>
                //  f.FieldType.Equals("checkboxgroup", StringComparison.OrdinalIgnoreCase)))
                //            {
                //                string sql = $"SELECT Id, [{field.SourceTextFieldName}] AS Name FROM [{field.SourceTableName}]";

                //                var records = connection.Query(sql);

                //                var lookup = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

                //                foreach (var rec in records)
                //                {
                //                    var idValue = (object)rec.Id;
                //                    var nameValue = ((string)rec.Name)?.Trim().ToLower();

                //                    if (!string.IsNullOrWhiteSpace(nameValue) && !lookup.ContainsKey(nameValue))
                //                    {
                //                        lookup[nameValue] = idValue;
                //                    }
                //                }

                //                dropdownLookups[field.FieldName] = lookup;
                //            }
                //var dropdownLookups = importData
                //.Where(f => f.FieldType.Equals("dropdown", StringComparison.OrdinalIgnoreCase)
                //         || f.FieldType.Equals("radiogroup", StringComparison.OrdinalIgnoreCase)
                //         || f.FieldType.Equals("checkboxgroup", StringComparison.OrdinalIgnoreCase))
                //.ToDictionary(
                //    field => field.FieldName,
                //    field => connection.Query($"SELECT Id, [{field.SourceTextFieldName}] AS Name FROM [{field.SourceTableName}]")
                //        .Where(rec => !string.IsNullOrWhiteSpace(((string)rec.Name)?.Trim()))
                //        .GroupBy(rec => ((string)rec.Name).Trim().ToLower())
                //        .ToDictionary(
                //            g => g.Key,
                //            g => (object)g.First().Id,
                //            StringComparer.OrdinalIgnoreCase
                //        )
                //);
                var dropdownLookups = importData
    .Where(f => f.FieldType == FieldTypeEnum.DropDown
             || f.FieldType == FieldTypeEnum.Radiogroup
             || f.FieldType == FieldTypeEnum.Checkboxgroup)
    .ToDictionary(
        field => field.FieldName,
        field => connection.Query($"SELECT Id, [{field.SourceTextFieldName}] AS Name FROM [{field.SourceTableName}]")
            .Where(rec => !string.IsNullOrWhiteSpace(((string)rec.Name)?.Trim()))
            .GroupBy(rec => ((string)rec.Name).Trim().ToLower())
            .ToDictionary(
                g => g.Key,
                g => (object)g.First().Id,
                StringComparer.OrdinalIgnoreCase
            )
    );

                List<DataRow>? importedRows = ReadFile(tempFilePath, datetimeFields, timeFields, dateFields);
                if (importedRows == null || importedRows.Count == 0)
                {
                    Console.WriteLine("⚠ No data found in file.");
                    continue;
                }

                //var headerMap = new Dictionary<string, int>();

                var dataTable = importedRows[0].Table;
                //for (int col = 0; col < dataTable.Columns.Count; col++)
                //{
                //    var header = dataTable.Columns[col].ColumnName?.Trim();
                //    if (!string.IsNullOrWhiteSpace(header))
                //        headerMap[header] = col;
                //}
                var headerMap = dataTable.Columns
    .Cast<DataColumn>()
    .Where(c => !string.IsNullOrWhiteSpace(c.ColumnName?.Trim()))
    .ToDictionary(c => c.ColumnName.Trim(), c => dataTable.Columns.IndexOf(c));

                var fieldMappings = importGroup.ToList();

                // ✅ Check for missing mandatory headers
                var missingMandatoryHeaders = fieldMappings
                    .Where(f =>
                        f.Mandatory &&
                        !string.IsNullOrWhiteSpace(f.DisplayName) &&
                        !headerMap.ContainsKey(f.DisplayName.Trim()))
                    .Select(f => f.DisplayName)
                    .ToList();

                if (missingMandatoryHeaders.Any())
                {
                    Console.WriteLine("❌ Missing mandatory columns in Excel: " + string.Join(", ", missingMandatoryHeaders));

                    connection.Execute(@"
                UPDATE Importer 
                SET StatusId = '4', EndDate = GETDATE() 
                WHERE Id = @Id", new { Id = importer.ImporterId });

                    continue; // Skip to next importer
                }
                bool hasIdColumn = headerMap.ContainsKey("ID");

                // 🚫 Check if any row has missing/null/zero ID
                //    if (hasIdColumn)
                //    {
                //        bool anyInvalidId = importedRows.Any(row =>
                //        {
                //            var val = row[headerMap["ID"]];
                //            return val == null || val == DBNull.Value || string.IsNullOrWhiteSpace(val.ToString()) || val.ToString().Trim() == "0";
                //        });

                //        if (anyInvalidId)
                //        {
                //            Console.WriteLine($"❌ Importer ID {importer.ImporterId} skipped: Contains empty or invalid ID values.");

                //            connection.Execute(@"
                //UPDATE Importer 
                //SET StatusId = '4', EndDate = GETDATE() 
                //WHERE Id = @Id", new { Id = importer.ImporterId });

                //            continue; // Skip to next importer
                //        }
                //    }
                var successRows = CreateTypedList(modelType);
                var failedRows = new List<(int RowIndex, List<string> Errors)>();
                int rowIndex = 1;
                var tempcheckboxGroupSelections = new Dictionary<string, (string SourceTableName, List<(object? Instance, List<object>? Ids)> Selections)>();
                var checkboxGroupSelections = new Dictionary<string, (string SourceTableName, List<(object? Instance, List<object>? Ids)> Selections)>();


                foreach (var row in importedRows)
                {
                    var instance = Activator.CreateInstance(modelType);
                    var props = modelType.GetProperties();
                    bool isValidRow = true;
                    var rowErrors = new List<string>();
                    if (hasIdColumn)
                    {
                        var val = row[headerMap["ID"]];
                        string? idString = val == null || val == DBNull.Value ? null : val.ToString();
                        bool isInvalidId = string.IsNullOrWhiteSpace(idString) || idString.Trim() == "0";

                        //bool isInvalidId = val == null || val == DBNull.Value || string.IsNullOrWhiteSpace(val.ToString()) || val.ToString().Trim() == "0";

                        if (isInvalidId)
                        {
                            isValidRow = false;
                            rowErrors.Add("Field 'ID': Invalid or missing ID value.");
                        }
                    }

                    // 🧩 Map all DisplayName fields (from ImportProfileField)
                    foreach (var field in fieldMappings)
                    {
                        string propertyName;

                        if (field.FieldType == FieldTypeEnum.Checkboxgroup)
                        {
                            // Assuming you have SourceTableName available
                            propertyName = $"{field.FieldName}_{field.SourceTableName}Ids";
                        }
                        else
                        {
                            propertyName = field.FieldName;
                        }

                        var prop = props.FirstOrDefault(p =>
                            p.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase));

                        if (prop != null)
                        {
                            try
                            {
                                //bool isDropdown = field.FieldType?.Equals("dropdown", StringComparison.OrdinalIgnoreCase) == true;
                                //bool isradiobutton = field.FieldType?.Equals("radiogroup", StringComparison.OrdinalIgnoreCase) == true;

                                //bool isCheckboxGroup = field.FieldType?.Equals("checkboxgroup", StringComparison.OrdinalIgnoreCase) == true;
                                bool isDropdown = field.FieldType == FieldTypeEnum.DropDown;
                                bool isradiobutton = field.FieldType == FieldTypeEnum.Radiogroup;
                                bool isCheckboxGroup = field.FieldType == FieldTypeEnum.Checkboxgroup;

                                // If it's a CSV and dropdown field, look for {SourceTableName}Name in Excel
                                //string effectiveDisplayName = (isCsvFile && isDropdown && !string.IsNullOrWhiteSpace(field.SourceTableName))
                                //    ? $"{field.SourceTableName}Name"
                                //    : field.DisplayName?.Trim();

                                if (!string.IsNullOrWhiteSpace(field.DisplayName) && headerMap.TryGetValue(field.DisplayName, out int columnIndex))
                                {
                                    var rawValue = row[columnIndex];
                                    var rawString = rawValue?.ToString()?.Trim();
                                    object? finalValue;

                                    if (field.Mandatory && (rawValue == DBNull.Value || string.IsNullOrWhiteSpace(rawString)))
                                    {
                                        isValidRow = false;
                                        rowErrors.Add($"Field '{field.FieldName}': mandatory and missing in row");
                                    }
                                    else if (rawValue != DBNull.Value && !string.IsNullOrWhiteSpace(rawString))
                                    {
                                        // ✅ Data type-based validation
                                        switch (field.FieldType)
                                        {
                                            case FieldTypeEnum.Nvarchar:
                                            case FieldTypeEnum.Varchar:
                                                if (field.Length > 0 && rawString.Length > field.Length)
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': value '{rawString}' exceeds max length {field.Length}.");
                                                    // continue;
                                                }
                                                break;

                                            case FieldTypeEnum.Smallint:
                                                if (!short.TryParse(rawString, out short smallVal))
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid SMALLINT (-32,768 to 32,767).");
                                                    // continue;
                                                }
                                                break;

                                            case FieldTypeEnum.Int:
                                            //case FieldTypeEnum.Rating:
                                                if (!int.TryParse(rawString, out int intVal))
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid INT (-2,147,483,648 to 2,147,483,647).");
                                                    // continue;
                                                }
                                                break;

                                            case FieldTypeEnum.Rating:
                                                if (!int.TryParse(rawString, out int rateval) || rateval < 0 || rateval > 5)
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid rating between 0 and 5.");
                                                    // continue;
                                                }
                                                break;

                                            case FieldTypeEnum.Bigint:
                                                if (!long.TryParse(rawString, out long bigVal))
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid BIGINT.");
                                                    // continue;
                                                }
                                                break;

                                            case FieldTypeEnum.Decimal:
                                            case FieldTypeEnum.Numeric:
                                                if (!decimal.TryParse(rawString, out decimal decVal))
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid DECIMAL/NUMERIC.");
                                                    // continue;
                                                }

                                                // ✅ SQL Precision/Scale check
                                                var parts = rawString.Replace("-", "").Split('.');
                                                int digitsBeforeDecimal = parts[0].TrimStart('0').Length; // ignore leading zeros
                                                int digitsAfterDecimal = (parts.Length > 1) ? parts[1].Length : 0;

                                                if (digitsBeforeDecimal + digitsAfterDecimal > field.Precision || digitsAfterDecimal > field.Scale)
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add(
                                                        $"Field '{field.FieldName}': '{rawString}' exceeds DECIMAL({field.Precision},{field.Scale}) range."
                                                    );
                                                    // continue;
                                                }
                                                break;

                                            case FieldTypeEnum.Float:

                                                if (!double.TryParse(rawString, out double floatVal))
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid FLOAT.");
                                                    // continue;
                                                }
                                                break;
                                            case FieldTypeEnum.Slider:
                                                if (field.RangeSlider)
                                                {
                                                    var parts1 = rawString.Split(',');
                                                    if (parts1.Length != 2 ||
                                                        !double.TryParse(parts1[0], out double startVal) ||
                                                        !double.TryParse(parts1[1], out double endVal))
                                                    {
                                                        isValidRow = false;
                                                        rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid range (expected 'min,max').");
                                                        break;
                                                    }

                                                    // ✅ Range checks
                                                    if (field.MinValue != null)
                                                    {
                                                        if (startVal < field.MinValue || endVal < field.MinValue)
                                                        {
                                                            isValidRow = false;
                                                            rowErrors.Add($"Field '{field.FieldName}': range values must be >= {field.MinValue}.");
                                                        }
                                                    }

                                                    if (field.MaxValue != null)
                                                    {
                                                        if (startVal > field.MaxValue || endVal > field.MaxValue)
                                                        {
                                                            isValidRow = false;
                                                            rowErrors.Add($"Field '{field.FieldName}': range values must be <= {field.MaxValue}.");
                                                        }
                                                    }

                                                    // ✅ Optional: ensure logical order
                                                    if (startVal > endVal)
                                                    {
                                                        isValidRow = false;
                                                        rowErrors.Add($"Field '{field.FieldName}': start value {startVal} is greater than end value {endVal}.");
                                                    }

                                                    // ✅ Store normalized string (e.g. "20,70")
                                                    finalValue = $"{startVal},{endVal}";
                                                }
                                                else
                                                {
                                                    if (!double.TryParse(rawString, out double floatVal1))
                                                    {
                                                        isValidRow = false;
                                                        rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid FLOAT.");
                                                        break;
                                                    }

                                                    // ✅ Range check
                                                    if (field.MinValue != null && floatVal1 < field.MinValue)
                                                    {
                                                        isValidRow = false;
                                                        rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is less than minimum {field.MinValue}.");
                                                    }

                                                    if (field.MaxValue != null && floatVal1 > field.MaxValue)
                                                    {
                                                        isValidRow = false;
                                                        rowErrors.Add($"Field '{field.FieldName}': '{rawString}' exceeds maximum {field.MaxValue}.");
                                                    }

                                                    finalValue = floatVal1; // store validated value


                                                }
                                                break;
                                            case FieldTypeEnum.Date:
                                                DateTime sqlMinDate = new DateTime(1753, 1, 1);

                                                if (!DateTime.TryParse(rawString, out DateTime dateVal))
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid DATE.");
                                                    //continue;
                                                }
                                                if (dateVal.TimeOfDay.TotalSeconds != 0)
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': DATE value '{rawString}' contains a time part.");
                                                    //continue;
                                                }
                                                if (dateVal < sqlMinDate)
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': Date '{dateVal}' is earlier than SQL Server minimum allowed date {sqlMinDate.ToShortDateString()}.");
                                                }
                                                else
                                                {
                                                    // Strip time part by taking only the Date component
                                                    DateOnly dateOnlyVal = DateOnly.FromDateTime(dateVal);
                                                    rawValue = dateOnlyVal;  // assuming rawValue is of type DateOnly

                                                    // If you want to keep dateVal as DateTime without time for further processing:

                                                }




                                                break;
                                            //case "rangeslider":
                                            //    var parts1 = rawString.Split(',');
                                            //    if (parts1.Length != 2 ||
                                            //        !double.TryParse(parts1[0], out double startVal) ||
                                            //        !double.TryParse(parts1[1], out double endVal))
                                            //    {
                                            //        isValidRow = false;
                                            //        rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid range (expected 'min,max').");
                                            //        break;
                                            //    }

                                            //    // ✅ Range checks
                                            //    if (field.MinValue != null)
                                            //    {
                                            //        if (startVal < field.MinValue || endVal < field.MinValue)
                                            //        {
                                            //            isValidRow = false;
                                            //            rowErrors.Add($"Field '{field.FieldName}': range values must be >= {field.MinValue}.");
                                            //        }
                                            //    }

                                            //    if (field.MaxValue != null)
                                            //    {
                                            //        if (startVal > field.MaxValue || endVal > field.MaxValue)
                                            //        {
                                            //            isValidRow = false;
                                            //            rowErrors.Add($"Field '{field.FieldName}': range values must be <= {field.MaxValue}.");
                                            //        }
                                            //    }

                                            //    // ✅ Optional: ensure logical order
                                            //    if (startVal > endVal)
                                            //    {
                                            //        isValidRow = false;
                                            //        rowErrors.Add($"Field '{field.FieldName}': start value {startVal} is greater than end value {endVal}.");
                                            //    }

                                            //    // ✅ Store normalized string (e.g. "20,70")
                                            //    finalValue = $"{startVal},{endVal}";
                                            //    break;

                                            case FieldTypeEnum.Datetime:

                                                //if (!DateTime.TryParse(rawString, out _))
                                                //{
                                                //    isValidRow = false;
                                                //    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid DATETIME.");
                                                //    //continue;
                                                //}
                                                if (!DateTime.TryParse(rawString, out DateTime parsedDate))
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid DATETIME.");
                                                }
                                                else
                                                {
                                                    DateTime sqlMinDate1 = new DateTime(1753, 1, 1);
                                                    if (parsedDate < sqlMinDate1)
                                                    {
                                                        isValidRow = false;
                                                        rowErrors.Add($"Field '{field.FieldName}': Date '{parsedDate}' is earlier than SQL Server minimum allowed date {sqlMinDate1.ToShortDateString()}.");
                                                    }
                                                }
                                                break;


                                            case FieldTypeEnum.Timeduration:
                                                TimeSpan timeVal;

                                                // Try parse as TimeSpan
                                                if (TimeSpan.TryParse(rawString, out timeVal)) { }
                                                // If Excel gave DateTime -> take TimeOfDay
                                                else if (DateTime.TryParse(rawString, out DateTime dt))
                                                {
                                                    timeVal = dt.TimeOfDay;
                                                }
                                                // If Excel gave number (OA date fraction)
                                                else if (double.TryParse(rawString, out double oa))
                                                {
                                                    timeVal = TimeSpan.FromDays(oa);
                                                }
                                                else
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid TIME/TIMEDURATION.");
                                                    break;
                                                }

                                                // ✅ Correct assignments
                                                finalValue = timeVal;  // <-- goes into your model (TimeSpan)
                                                rawValue = timeVal;

                                                if (timeVal < TimeSpan.Zero || timeVal >= TimeSpan.FromDays(1)) // 24 hours
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': time '{rawString}' exceeds SQL TIME(7) range (00:00:00 to 23:59:59.9999999).");
                                                }
                                                break;
                                            case FieldTypeEnum.Tinyint:
                                                byte tinyVal;

                                                // Try parse as byte (0 to 255)
                                                if (byte.TryParse(rawString, out tinyVal))
                                                {
                                                    finalValue = tinyVal;  // Goes into your model
                                                    rawValue = tinyVal;
                                                }
                                                else if (int.TryParse(rawString, out int tinyIntCheck))
                                                {
                                                    // Handle overflow if input is numeric but outside byte range
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': value '{rawString}' is outside the valid range for TINYINT (0 to 255).");
                                                    break;
                                                }
                                                else
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid TINYINT.");
                                                    break;
                                                }

                                                break;

                                            case FieldTypeEnum.Bit:
                                                //if (field.IsSwitch) // ✅ Switch mode
                                                //{
                                                //    if (!(rawString.Equals(field.SwitchLabel1, StringComparison.OrdinalIgnoreCase) ||
                                                //          rawString.Equals(field.SwitchLabel2, StringComparison.OrdinalIgnoreCase)))
                                                //    {
                                                //        isValidRow = false;
                                                //        rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not valid. Expected '{field.SwitchLabel1}' or '{field.SwitchLabel2}'.");
                                                //    }
                                                //}
                                                //else
                                                //{
                                                if (!(rawString.Equals("0") || rawString.Equals("1") ||
                                                      rawString.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                                                      rawString.Equals("false", StringComparison.OrdinalIgnoreCase)))
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid BIT (0/1/true/false).");
                                                    //continue;
                                                }
                                                //}
                                                break;
                                            case FieldTypeEnum.Money:
                                                if (!decimal.TryParse(rawString, out decimal moneyVal))
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' is not a valid MONEY value.");
                                                    //  continue;
                                                }
                                                if (moneyVal < -922337203685477.5808m || moneyVal > 922337203685477.5807m)
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': '{rawString}' exceeds MONEY range.");
                                                    //  continue;
                                                }
                                                break;
                                            case FieldTypeEnum.Captcha:
                                            case FieldTypeEnum.Richtexteditor:

                                                // No length limit for nvarchar(max)
                                                break;

                                            case FieldTypeEnum.Hyperlink:


                                                // No length limit for varchar(max)
                                                break;

                                            case FieldTypeEnum.Colorpicker:
                                                if (rawString.Length > 50)
                                                {
                                                    isValidRow = false;
                                                    rowErrors.Add($"Field '{field.FieldName}': color value exceeds NVARCHAR(50) limit.");
                                                    // continue;
                                                }
                                                break;

                                            case FieldTypeEnum.Varbinary:
                                            case FieldTypeEnum.Signature:
                                            case FieldTypeEnum.Image:
                                            case FieldTypeEnum.ImageUpload:

                                                // Normally we would check byte[] length, but here rawString likely represents file name/path.
                                                // You could add actual byte length validation if you convert file to byte[].
                                                break;



                                        }

                                        //                              if ((field.FieldType?.Equals("nvarchar", StringComparison.OrdinalIgnoreCase) == true ||
                                        // field.FieldType?.Equals("varchar", StringComparison.OrdinalIgnoreCase) == true)
                                        //&& field.Length > 0)
                                        //                              {
                                        //                                  if (rawString.Length > field.Length)
                                        //                                  {
                                        //                                      isValidRow = false;
                                        //                                      rowErrors.Add($"Field '{field.FieldName}': value '{rawString}' exceeds max length {field.Length}.");
                                        //                                     // continue; // Skip assignment
                                        //                                  }
                                        //                              }


                                        if (isDropdown || isradiobutton)
                                        {
                                            var lookupKey = rawString.ToLower();
                                            if (dropdownLookups.TryGetValue(field.FieldName, out var lookupMap) &&
                                                lookupMap.TryGetValue(lookupKey, out object? idObj))
                                            {
                                                // Cast the object id to the correct type - here assuming int, long or Guid, etc.
                                                finalValue = idObj;
                                            }
                                            else
                                            {
                                                isValidRow = false;
                                                rowErrors.Add($"Field '{field.FieldName}': lookup value '{rawString}' not found.");
                                                finalValue = null;
                                                // continue if needed
                                            }
                                        }
                                        else if (isCheckboxGroup)
                                        {
                                            rawString = rawString.Replace("\\n", "\n");
                                            var selectedOptions = rawString
                                                .Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                                                .Select(v => v.Trim().ToLower())
                                                .ToList();

                                            var ids = new List<object>();

                                            if (dropdownLookups.TryGetValue(field.FieldName, out var lookupMap))
                                            {
                                                foreach (var opt in selectedOptions)
                                                {
                                                    if (lookupMap.TryGetValue(opt, out object? idObj))
                                                    {
                                                        ids.Add(idObj);
                                                    }
                                                    else
                                                    {
                                                        isValidRow = false;
                                                        rowErrors.Add($"Field '{field.FieldName}': lookup value '{opt}' not found.");
                                                    }
                                                }
                                            }

                                            // Store for later mapping table insert
                                            if (!tempcheckboxGroupSelections.ContainsKey(field.FieldName))
                                                tempcheckboxGroupSelections[field.FieldName] = (field.SourceTableName, new List<(object? Instance, List<object>? Ids)>());

                                            tempcheckboxGroupSelections[field.FieldName].Selections.Add((instance, ids));

                                            // Also set {SourceTableName}Ids property if exists
                                            var propName = $"{field.FieldName}_{field.SourceTableName}Ids";
                                            var idsProp = props.FirstOrDefault(p => p.Name.Equals(propName, StringComparison.OrdinalIgnoreCase));
                                            if (idsProp != null && idsProp.CanWrite)
                                            {
                                                idsProp.SetValue(instance, string.Join(",", ids));
                                            }

                                            continue; // Skip normal assignment
                                        }

                                        else
                                        {
                                            finalValue = Convert.ChangeType(
                                                rawValue,
                                                Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType
                                            );
                                        }
                                        if (finalValue != null)
                                            prop.SetValue(instance, finalValue);
                                    }

                                }
                                else
                                {
                                    isValidRow = false;
                                    rowErrors.Add($"Field '{field.FieldName}': column '{field.DisplayName}' not found in Excel");
                                }
                            }
                            catch (Exception ex)
                            {
                                isValidRow = false;
                                rowErrors.Add($"Field '{field.FieldName}': {ex.Message}");
                            }
                        }
                        else
                        {
                            isValidRow = false;
                            rowErrors.Add($"Field '{field.FieldName}' not found in model '{modelType.Name}'");
                        }
                    }


                    // 🆔 Manually map 'Id' from Excel if it exists (even though not in fieldMappings)
                    var idProp = props.FirstOrDefault(p => p.Name.Equals("ID", StringComparison.OrdinalIgnoreCase));
                    if (idProp != null && headerMap.TryGetValue("ID", out int idColumnIndex))
                    {
                        try
                        {
                            var idRaw = row[idColumnIndex];
                            var idValue = idRaw?.ToString()?.Trim();

                            if (!string.IsNullOrWhiteSpace(idValue) && idRaw != DBNull.Value)
                            {
                                var safeId = Convert.ChangeType(
                                    idRaw,
                                    Nullable.GetUnderlyingType(idProp.PropertyType) ?? idProp.PropertyType
                                );
                                idProp.SetValue(instance, safeId);
                            }
                        }
                        catch (Exception ex)
                        {
                            isValidRow = false;
                            rowErrors.Add($"Field 'Id': {ex.Message}");
                        }
                    }

                    // ✅ Run table-level validations
                    var validations = RunPerRecordValidation(tableName, instance);
                    if (validations != null)
                    {
                        var failedValidations = validations
                            .Where(v => fieldMappings.Any(f =>
                                f.FieldName.Equals(v.FieldName, StringComparison.OrdinalIgnoreCase) &&
                                headerMap.ContainsKey(f.DisplayName?.Trim() ?? ""))
                            ).ToList();

                        if (failedValidations.Any())
                        {
                            isValidRow = false;
                            foreach (var failure in failedValidations)
                            {
                                rowErrors.Add($"Field '{failure.FieldName}': {failure.FailMessage}");
                            }
                        }
                    }
                    if (isValidRow)
                    {
                        successRows.Add(instance!);
                        foreach (var kvp in tempcheckboxGroupSelections)
                        {
                            var fieldName = kvp.Key;
                            var list = kvp.Value.Selections;

                            if (!checkboxGroupSelections.ContainsKey(fieldName))
                            {
                                checkboxGroupSelections[fieldName] = (kvp.Value.SourceTableName, new List<(object? Instance, List<object>? Ids)>());
                            }

                            checkboxGroupSelections[fieldName].Selections.AddRange(list);
                        }
                    }
                    else
                    {
                        failedRows.Add((rowIndex, rowErrors));
                    }
                    tempcheckboxGroupSelections.Clear();
                      dropdownLookups.Clear();
                    rowIndex++;
                }

                int insertedCount = 0;



                if (successRows.Count > 0)
                {
                    BulkInsertOrUpdateValidRecords(connection, successRows.Cast<object>().ToList(), modelType, tableName, hasIdColumn, checkboxGroupSelections);

                    insertedCount = successRows.Count;
                    Console.WriteLine($"✅ Inserted {insertedCount} valid records into table '{tableName}'.");

                    connection.Execute("UPDATE Importer SET StatusId = '5', EndDate = GETDATE() WHERE Id = @Id", new { Id = importer.ImporterId });
                }
                else
                {
                    Console.WriteLine("⚠ No valid rows to insert.");
                }

                if (failedRows.Any())
                {
                    Console.WriteLine("❌ Rows failed validation:");
                    foreach (var (idx, errors) in failedRows)
                    {
                        Console.WriteLine($"  • Row {idx}:");
                        errors.ForEach(err => Console.WriteLine($"    - {err}"));
                    }

                    string profileName = importer.FileName;
                    var (rejectedFileBytes, rejectedFileName) = GenerateRejectedFile(failedRows, importedRows, fieldMappings, profileName, hasIdColumn);

                    connection.Execute(
                        "UPDATE Importer SET RejectFileContent = @RejectedFile WHERE Id = @Id",
                        new { RejectedFile = rejectedFileBytes, Id = importer.ImporterId });

                    connection.Execute("UPDATE Importer SET StatusId = '3', EndDate = GETDATE() WHERE Id = @Id", new { Id = importer.ImporterId });

                    Console.WriteLine($"❌ Rejection file '{rejectedFileName}' stored in database for Importer ID {importer.ImporterId}");
                }
            }
        }


        //public void BulkInsertOrUpdateValidRecords(IDbConnection connection, List<object> successRows, Type modelType, string tableName,bool hasIdColumn)
        //{
        //    if (successRows == null || successRows.Count == 0)
        //        return;

        //    // Register the entity mapping
        //    DapperPlusManager.Entity(modelType).Table(tableName);

        //    var listType = typeof(List<>).MakeGenericType(modelType);
        //    var insertList = (IList)Activator.CreateInstance(listType)!;
        //    var updateList = (IList)Activator.CreateInstance(listType)!;

        //    DateTime sqlMinDate = new DateTime(1753, 1, 1);

        //    PropertyInfo? idProp = modelType.GetProperty("ID");

        //    foreach (var item in successRows)
        //    {
        //        foreach (var prop in modelType.GetProperties())
        //        {
        //            if (prop.PropertyType == typeof(DateTime?) || prop.PropertyType == typeof(DateTime))
        //            {
        //                var value = prop.GetValue(item);
        //                if (value is DateTime dt && dt < sqlMinDate)
        //                {
        //                    if (prop.PropertyType == typeof(DateTime?))
        //                        prop.SetValue(item, null);
        //                    else
        //                        prop.SetValue(item, sqlMinDate);
        //                }
        //            }
        //        }

        //        bool isUpdate = false;

        //        if (idProp != null)
        //        {
        //            var idValue = idProp.GetValue(item);
        //            if (idValue is int intId && intId > 0)
        //                isUpdate = true;
        //            else if (idValue is long longId && longId > 0)
        //                isUpdate = true;
        //        }

        //        if (isUpdate)
        //            updateList.Add(item);
        //        else
        //            insertList.Add(item);
        //    }

        //    try
        //    {
        //        if (insertList.Count > 0)
        //        {
        //            var insertArray = listType.GetMethod("ToArray")!.Invoke(insertList, null);

        //            var bulkInsertMethod = typeof(DapperPlusExtensions)
        //                .GetMethods()
        //                .First(m => m.Name == "BulkInsert"
        //                            && m.IsGenericMethod
        //                            && m.GetParameters().Length == 2
        //                            && m.GetParameters()[1].ParameterType.IsArray)
        //                .MakeGenericMethod(modelType);

        //            bulkInsertMethod.Invoke(null, new object[] { connection, insertArray });
        //        }

        //        if (updateList.Count > 0)
        //        {
        //            var updateArray = listType.GetMethod("ToArray")!.Invoke(updateList, null);

        //            var bulkUpdateMethod = typeof(DapperPlusExtensions)
        //                .GetMethods()
        //                .First(m => m.Name == "BulkUpdate"
        //                            && m.IsGenericMethod
        //                            && m.GetParameters().Length == 2
        //                            && m.GetParameters()[1].ParameterType.IsArray)
        //                .MakeGenericMethod(modelType);

        //            bulkUpdateMethod.Invoke(null, new object[] { connection, updateArray });
        //        }
        //    }
        //    catch (TargetInvocationException ex)
        //    {
        //        Console.WriteLine("💥 BulkInsert/Update failed:");
        //        Console.WriteLine("Message: " + ex.InnerException?.Message);
        //        Console.WriteLine("StackTrace: " + ex.InnerException?.StackTrace);
        //        throw;
        //    }
        //}

        public void BulkInsertOrUpdateValidRecords(IDbConnection connection, List<object> successRows, Type modelType, string tableName, bool hasIdColumn, Dictionary<string, (string SourceTableName, List<(object? Instance, List<object>? Ids)> Selections)> checkboxGroupSelections)
        {
            if (successRows == null || successRows.Count == 0)
                return;

            // Register the entity mapping
            DapperPlusManager.Entity(modelType).Table(tableName);

            //DateTime sqlMinDate = new DateTime(1753, 1, 1);
            //var props = modelType.GetProperties();
            //int minYear = 1700;  // Define a realistic lower bound
            //int maxYear = DateTime.Now.Year + 10; // Optional: limit future years
            //// Normalize DateTime values
            //foreach (var item in successRows)
            //{
            //    foreach (var prop in props)
            //    {
            //        if (prop.PropertyType == typeof(DateTime?) || prop.PropertyType == typeof(DateTime))
            //        {
            //            var value = prop.GetValue(item);
            //            if (value is DateTime dt && dt < sqlMinDate)
            //            {
            //                if (prop.PropertyType == typeof(DateTime?))
            //                    prop.SetValue(item, null);
            //                else
            //                    prop.SetValue(item, sqlMinDate);
            //            }
            //        }

            //    }
            //}

            try
            {

                bool isNewInsert = !hasIdColumn || successRows.All(r => modelType.GetProperty("ID")!.GetValue(r) == null);

                if (isNewInsert)
                {
                    DapperPlusManager.Entity(modelType)
                        .Table(tableName)
                        .Identity("ID"); // fetch generated IDs for new records
                } // <-- This tells Dapper Plus to fetch generated IDs
                var listType = typeof(List<>).MakeGenericType(modelType);
                var typedList = (IList)Activator.CreateInstance(listType)!;

                foreach (var item in successRows)
                    typedList.Add(item);

                var array = listType.GetMethod("ToArray")!.Invoke(typedList, null);
                var methodName = hasIdColumn ? "BulkUpdate" : "BulkInsert";
                if (array == null)
                    throw new ArgumentNullException(nameof(array));
                var bulkMethod = typeof(DapperPlusExtensions)
                    .GetMethods()
                    .First(m => m.Name == methodName
                                && m.IsGenericMethod
                                && m.GetParameters().Length == 2
                                && m.GetParameters()[1].ParameterType.IsArray)
                    .MakeGenericMethod(modelType);

                bulkMethod.Invoke(null, new object[] { connection, array });

                if (hasIdColumn)
                {
                    var mainIds = successRows
                        .Select(r => modelType.GetProperty("ID")!.GetValue(r))
                        .Where(id => id != null)
                        .Distinct()
                        .ToList();

                    foreach (var fieldName in checkboxGroupSelections.Keys)
                    {
                        string mappingTableName = $"{tableName}_{fieldName}";
                        string mainTableIdColumn = $"{tableName}ID";

                        var deleteSql = $"DELETE FROM {mappingTableName} WHERE {mainTableIdColumn} IN @Ids";
                        connection.ExecuteAsync(deleteSql, new { Ids = mainIds });
                    }
                }


                foreach (var kvp in checkboxGroupSelections)
                {
                    var fieldName = kvp.Key;                       // checkbox field name (string)
                    var sourceTableName = kvp.Value.SourceTableName;  // source table name (string)
                    var mappings = kvp.Value.Selections;
                    // list of (instance, ids)

                    string mappingTableName = $"{tableName}_{fieldName}";
                    string mainTableIdColumn = $"{tableName}ID";
                    string sourceTableIdColumn = $"{sourceTableName}ID";



                    // Get mapping type from existing class
                    var mappingType = Type.GetType($"Models.{mappingTableName}, Models");

                    if (mappingType == null)
                        throw new InvalidOperationException($"Type {mappingTableName} not found in namespace.");

                    // Configure Dapper Plus
                    DapperPlusManager.Entity(mappingType).Table(mappingTableName);

                    var mappingListType = typeof(List<>).MakeGenericType(mappingType);
                    var mappingList = (IList)Activator.CreateInstance(mappingListType)!;

                    foreach (var (instance, ids) in mappings)
                    {
                        var mainId = modelType.GetProperty("ID")!.GetValue(instance);
                        foreach (var sourceId in ids ?? Enumerable.Empty<object>())
                        {
                            var mappingInstance = Activator.CreateInstance(mappingType)!;
                            mappingType.GetProperty(mainTableIdColumn)!.SetValue(mappingInstance, mainId);
                            mappingType.GetProperty(sourceTableIdColumn)!.SetValue(mappingInstance, sourceId);
                            mappingList.Add(mappingInstance);
                        }
                    }

                    var mappingArray = mappingListType.GetMethod("ToArray")!.Invoke(mappingList, null);
                    var bulkInsertMethod = typeof(DapperPlusExtensions)
                        .GetMethods()
                        .First(m => m.Name == "BulkInsert"
                                    && m.IsGenericMethod
                                    && m.GetParameters().Length == 2
                                    && m.GetParameters()[1].ParameterType.IsArray)
                        .MakeGenericMethod(mappingType);
                    if (mappingArray == null)
                        throw new ArgumentNullException(nameof(mappingArray));
                    bulkInsertMethod.Invoke(null, new object[] { connection, mappingArray });
                }

            }
            catch (TargetInvocationException ex)
            {
                Console.WriteLine("💥 Bulk operation failed:");
                Console.WriteLine("Message: " + ex.InnerException?.Message);
                Console.WriteLine("StackTrace: " + ex.InnerException?.StackTrace);
                throw;
            }
        }





        private static List<ValidationModel>? RunPerRecordValidation(string tableName, object? record)
        {
            string methodName = $"ValidateTable_{tableName}";
            string ruleClassName = $"{tableName}Rule";
            string fullClassName = $"Infrastructure.{ruleClassName}, Infrastructure";

            Type? validatorType = Type.GetType(fullClassName);

            if (validatorType == null)
            {
                //  throw new Exception($"Validator class '{ruleClassName}' not found.");

                return null;
            }

            var method = validatorType.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance);
            if (method == null)
            {
                //throw new Exception($"Validation method '{methodName}' not found in '{ruleClassName}'.");

                return null;
            }

            var validatorInstance = Activator.CreateInstance(validatorType);
            var task = method.Invoke(validatorInstance, new object[] { record! }) as Task<List<ValidationModel>>;
            if (task == null)
            {
                throw new Exception("The validation method did not return Task<List<Validation>>.");
            }

            var result = task.Result; // or await task if this method is async
            return result ?? new List<ValidationModel>();


        }

        private static IList CreateTypedList(Type modelType)
        {
            var listType = typeof(List<>).MakeGenericType(modelType);
            return (IList)Activator.CreateInstance(listType)!;
        }
        private Type? GetModelTypeByTableName(string tableName)
        {

            var assembly = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name == "Models"); // replace with actual name

            if (assembly == null)
                return null;

            return assembly.GetTypes()
                .FirstOrDefault(t => t.IsClass &&
                                     t.Name.Equals(tableName, StringComparison.OrdinalIgnoreCase));
        }
        private (byte[] FileBytes, string FileName) GenerateRejectedFile(
      List<(int RowIndex, List<string> Errors)> failedRows,
      List<DataRow> allRows,
      List<ImportMetadata> fieldMappings,
      string profileNameWithExtension, bool hasIdColumn)
        {
            var extension = Path.GetExtension(profileNameWithExtension)?.ToLower();
            string originalPath = $@"C:\Users\Admin\Downloads\{profileNameWithExtension}";
            return extension switch
            {
                ".csv" => GenerateRejectedCsv(failedRows, allRows, fieldMappings, profileNameWithExtension, hasIdColumn),
                ".xls" or ".xlsx" => OverwriteWithFailedRowsExcel(originalPath, allRows, failedRows, fieldMappings),
                _ => throw new NotSupportedException($"Unsupported file type: {extension}")
            };
        }


        private (byte[] FileBytes, string FileName) GenerateRejectedExcel(
      List<(int RowIndex, List<string> Errors)> failedRows,
      List<DataRow> allRows,
      List<ImportMetadata> fieldMappings,
      string profileName, bool hasIdColumn)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Rejected Records");

            // Use only distinct DisplayNames
            var displayNameToFieldMap = fieldMappings
                .Where(f => !string.IsNullOrWhiteSpace(f.DisplayName))
                .GroupBy(f => f.DisplayName.Trim())
                .ToDictionary(g => g.Key, g => g.First());

            var displayNames = displayNameToFieldMap.Keys.ToList();

            // If hasIdColumn is true, insert "Id" as the first column
            int colOffset = hasIdColumn ? 1 : 0;

            // Write headers
            if (hasIdColumn)
            {
                worksheet.Cell(1, 1).Value = "ID";
                worksheet.Cell(1, 1).Style.Font.Bold = true;
            }

            for (int i = 0; i < displayNames.Count; i++)
            {
                worksheet.Cell(1, i + 1 + colOffset).Value = displayNames[i];
                worksheet.Cell(1, i + 1 + colOffset).Style.Font.Bold = true;
            }

            int newRow = 2;
            foreach (var (rowIndex, errors) in failedRows)
            {
                var dataRow = allRows[rowIndex - 1]; // Excel row is 1-based

                // Dictionary of FieldName → List of error messages
                var errorDict = new Dictionary<string, List<string>>();
                foreach (var error in errors)
                {
                    var match = Regex.Match(error, @"Field '(.+?)': (.+)");
                    if (match.Success)
                    {
                        var fieldName = match.Groups[1].Value;
                        var message = match.Groups[2].Value;

                        if (!errorDict.ContainsKey(fieldName))
                            errorDict[fieldName] = new List<string>();

                        errorDict[fieldName].Add(message);
                    }
                }

                int currentCol = 1;

                // Write Id column if enabled
                if (hasIdColumn && dataRow.Table.Columns.Contains("ID"))
                {
                    var idValue = dataRow["ID"]?.ToString();
                    worksheet.Cell(newRow, currentCol).SetValue(idValue);
                    currentCol++;
                }

                // Write other columns
                for (int i = 0; i < displayNames.Count; i++)
                {
                    var displayName = displayNames[i];
                    var field = displayNameToFieldMap[displayName];

                    int colIndex = dataRow.Table.Columns.IndexOf(displayName);
                    object? value = (colIndex >= 0 && colIndex < dataRow.ItemArray.Length)
                        ? dataRow[colIndex]
                        : null;

                    var cell = worksheet.Cell(newRow, currentCol);
                    cell.SetValue(value?.ToString());

                    if (errorDict.TryGetValue(field.FieldName, out var comments))
                    {
                        string fullComment = string.Join(", ", comments);
                        cell.GetComment().AddText(fullComment);
                        cell.Style.Fill.BackgroundColor = XLColor.LightPink;
                    }

                    currentCol++;
                }

                newRow++;
            }

            worksheet.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);

            string safeProfileName = Regex.Replace(profileName, @"[^\w\-]", "_");
            string fileName = $"{safeProfileName}_Rejected.xlsx";

            return (ms.ToArray(), fileName);
        }






        //private (byte[] FileBytes, string FileName) OverwriteWithFailedRowsExcel(
        //    string originalPath,
        //    List<DataRow> allRows,
        //    List<(int RowIndex, List<string> Errors)> failedRows,
        //    List<ImportMetadata> fieldMappings)
        //{
        //    using var workbook = new XLWorkbook(originalPath);
        //    var worksheet = workbook.Worksheets.First();

        //    // Map DisplayName -> Field metadata
        //    var displayNameToFieldMap = fieldMappings
        //        .Where(f => !string.IsNullOrWhiteSpace(f.DisplayName))
        //        .ToDictionary(f => f.DisplayName.Trim(), f => f, StringComparer.OrdinalIgnoreCase);

        //    // --- Collect failed row indexes as Excel rows ---
        //    var failedExcelRows = new HashSet<int>();
        //    foreach (var (rowIndex, errors) in failedRows)
        //    {
        //        int excelRow = rowIndex + 1;  // +2 because header is row 1
        //        failedExcelRows.Add(excelRow);

        //        var xlRow = worksheet.Row(excelRow);
        //        var fieldErrors = new Dictionary<string, List<string>>();

        //        foreach (var error in errors)
        //        {
        //            var m = Regex.Match(error, @"Field '(.+?)': (.+)");
        //            if (!m.Success) continue;

        //            string fieldName = m.Groups[1].Value;
        //            string message = m.Groups[2].Value;

        //            if (!fieldErrors.TryGetValue(fieldName, out var list))
        //            {
        //                list = new List<string>();
        //                fieldErrors[fieldName] = list;
        //            }
        //            list.Add(message);
        //        }

        //        int lastCol = worksheet.LastColumnUsed()?.ColumnNumber() ?? 1;
        //        for (int col = 1; col <= lastCol; col++)
        //        {
        //            string header = worksheet.Cell(1, col).GetString().Trim();
        //            if (string.IsNullOrEmpty(header)) continue;
        //            if (!displayNameToFieldMap.TryGetValue(header, out var meta)) continue;

        //            if (fieldErrors.TryGetValue(meta.FieldName, out var comments))
        //            {
        //                var cell = xlRow.Cell(col);
        //                string fullComment = string.Join(", ", comments);

        //                var comment = cell.GetComment();
        //                comment.ClearText();
        //                comment.AddText(fullComment);

        //                cell.Style.Fill.BackgroundColor = XLColor.LightPink;
        //            }

        //        }
        //    }

        //    // --- Delete all non-failed rows safely ---
        //    int lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 1;
        //    for (int r = lastRow; r >= 2; r--)
        //    {
        //        if (!failedExcelRows.Contains(r))
        //            worksheet.Row(r).Delete();
        //    }

        //    workbook.SaveAs(originalPath);
        //    return (File.ReadAllBytes(originalPath), Path.GetFileName(originalPath));
        //}




        private (byte[] FileBytes, string FileName) OverwriteWithFailedRowsExcel(
    string originalPath,
    List<DataRow> allRows,
    List<(int RowIndex, List<string> Errors)> failedRows,
    List<ImportMetadata> fieldMappings)
        {
            using var workbook = new XLWorkbook(originalPath);
            var worksheet = workbook.Worksheets.First();

            // Map DisplayName -> Field metadata
            var displayNameToFieldMap = fieldMappings
                .Where(f => !string.IsNullOrWhiteSpace(f.DisplayName))
                .ToDictionary(f => f.DisplayName.Trim(), f => f, StringComparer.OrdinalIgnoreCase);

            // --- Collect failed row indexes as Excel rows ---
            var failedExcelRows = new HashSet<int>();
            foreach (var (rowIndex, errors) in failedRows)
            {
                int excelRow = rowIndex + 1;
                failedExcelRows.Add(excelRow);

                var xlRow = worksheet.Row(excelRow);
                var fieldErrors = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

                foreach (var error in errors)
                {
                    var m = Regex.Match(error, @"Field '(.+?)': (.+)");
                    if (!m.Success) continue;

                    string fieldName = m.Groups[1].Value;
                    string message = m.Groups[2].Value;

                    if (!fieldErrors.TryGetValue(fieldName, out var list))
                        fieldErrors[fieldName] = list = new List<string>();

                    list.Add(message);
                }

                int lastCol = worksheet.LastColumnUsed()?.ColumnNumber() ?? 1;

                for (int col = 1; col <= lastCol; col++)
                {
                    string header = worksheet.Cell(1, col).GetString().Trim();
                    if (string.IsNullOrEmpty(header)) continue;

                    // ✅ Check for ID column first
                    if (string.Equals(header, "ID", StringComparison.OrdinalIgnoreCase))
                    {
                        if (fieldErrors.TryGetValue("ID", out var idComments))
                        {
                            var cell = xlRow.Cell(col);
                            string fullComment = string.Join(", ", idComments);

                            var comment = cell.GetComment();
                            comment.ClearText();
                            comment.AddText(fullComment);

                            cell.Style.Fill.BackgroundColor = XLColor.LightPink;
                        }

                        continue; // Already handled ID column
                    }

                    // 🧩 Check other fields via DisplayName -> FieldName mapping
                    if (displayNameToFieldMap.TryGetValue(header, out var meta))
                    {
                        if (fieldErrors.TryGetValue(meta.FieldName, out var comments))
                        {
                            var cell = xlRow.Cell(col);
                            string fullComment = string.Join(", ", comments);

                            var comment = cell.GetComment();
                            comment.ClearText();
                            comment.AddText(fullComment);

                            cell.Style.Fill.BackgroundColor = XLColor.LightPink;
                        }
                    }
                }
            }

            // --- Delete all non-failed rows safely ---
            int lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 1;
            for (int r = lastRow; r >= 2; r--)
            {
                if (!failedExcelRows.Contains(r))
                    worksheet.Row(r).Delete();
            }

            workbook.SaveAs(originalPath);
            return (File.ReadAllBytes(originalPath), Path.GetFileName(originalPath));
        }









        private (byte[] FileBytes, string FileName) GenerateRejectedCsv(
      List<(int RowIndex, List<string> Errors)> failedRows,
      List<DataRow> allRows,
      List<ImportMetadata> fieldMappings,
      string profileName, bool hasIdColumn)
        {
            var displayNameToFieldMap = fieldMappings
                .Where(f => !string.IsNullOrWhiteSpace(f.DisplayName))
                .GroupBy(f => f.DisplayName.Trim())
                .ToDictionary(g => g.Key, g => g.First());

            var displayNames = displayNameToFieldMap.Keys.ToList();
            var errorSummaryCol = "Error Summary";

            using var ms = new MemoryStream();
            using var writer = new StreamWriter(ms, Encoding.UTF8);

            // Build header row
            var headerParts = new List<string>();
            if (hasIdColumn)
                headerParts.Add("ID");

            headerParts.AddRange(displayNames.Select(EscapeCsvValue));
            headerParts.Add(EscapeCsvValue(errorSummaryCol));
            writer.WriteLine(string.Join(",", headerParts));

            foreach (var (rowIndex, errors) in failedRows)
            {
                var dataRow = allRows[rowIndex - 1]; // Excel row is 1-based

                // Dictionary of FieldName → List of error messages
                var errorDict = new Dictionary<string, List<string>>();
                foreach (var error in errors)
                {
                    var match = Regex.Match(error, @"Field '(.+?)': (.+)");
                    if (match.Success)
                    {
                        var fieldName = match.Groups[1].Value;
                        var message = match.Groups[2].Value;

                        if (!errorDict.ContainsKey(fieldName))
                            errorDict[fieldName] = new List<string>();

                        errorDict[fieldName].Add(message);
                    }
                }

                string errorSummary = "";
                var values = new List<string>();

                // Write Id value if required
                if (hasIdColumn)
                {
                    string? idValue = dataRow.Table.Columns.Contains("ID") ? dataRow["ID"]?.ToString() : "";
                    values.Add(EscapeCsvValue(idValue));

                    if (errorDict.TryGetValue("ID", out var idErrors))
                    {
                        string fullComment = string.Join(" | ", idErrors);
                        errorSummary += $"ID: {fullComment}; ";
                    }
                }

                foreach (var displayName in displayNames)
                {
                    var field = displayNameToFieldMap[displayName];
                    int colIndex = dataRow.Table.Columns.IndexOf(displayName);
                    object? value = (colIndex >= 0 && colIndex < dataRow.ItemArray.Length)
                        ? dataRow[colIndex]
                        : "";

                    if (errorDict.TryGetValue(field.FieldName, out var comments))
                    {
                        string fullComment = string.Join(" | ", comments);
                        errorSummary += $"{displayName}: {fullComment}; ";
                    }

                    values.Add(EscapeCsvValue(value?.ToString()));
                }

                values.Add(EscapeCsvValue(errorSummary.Trim()));
                writer.WriteLine(string.Join(",", values));
            }

            writer.Flush();
            var resultBytes = ms.ToArray();

            string safeProfileName = Regex.Replace(profileName, @"[^\w\-]", "_");
            string fileName = $"{safeProfileName}_Rejected.csv";

            return (resultBytes, fileName);
        }


        private string EscapeCsvValue(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return "";

            value = value.Replace("\"", "\"\"");
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
                return $"\"{value}\"";

            return value;
        }





        private static List<DataRow>? ReadFile(string filePath, List<string?> datetime, List<string?> time, List<string?> date)
        {
            string extension = Path.GetExtension(filePath).ToLower();

            if (extension == ".csv")
            {
                return ReadCsvFile(filePath);
            }
            else if (extension == ".xls" || extension == ".xlsx")
            {
                // return ReadExcelFile(filePath, dropdownFields, radiofields);
                return ReadExcelFileWithTelerik(filePath, datetime, time, date);
            }
            else
            {
                Console.WriteLine($"Unsupported file format: {extension}. Please use .csv, .xls, or .xlsx files.");
                return null;
            }
        }

        //private static List<DataRow> ReadExcelFile(string filePath, List<string> dropdownFields, List<string> radiofields)
        //{
        //    Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        //    using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        //    using var reader = ExcelReaderFactory.CreateReader(stream);

        //    var conf = new ExcelDataSetConfiguration
        //    {
        //        ConfigureDataTable = _ => new ExcelDataTableConfiguration
        //        {
        //            UseHeaderRow = true // For main table
        //        }
        //    };

        //    var dataSet = reader.AsDataSet(conf);

        //    if (dataSet.Tables.Count == 0)
        //    {
        //        Console.WriteLine("No worksheets found in the Excel file.");
        //        return new List<DataRow>();
        //    }

        //    var mainTable = dataSet.Tables[0];
        //    var result = mainTable.AsEnumerable().ToList();

        //    // 🔁 Re-open stream to read HiddenData with UseHeaderRow = false
        //    using var stream2 = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        //    using var reader2 = ExcelReaderFactory.CreateReader(stream2);

        //    var hiddenConf = new ExcelDataSetConfiguration
        //    {
        //        ConfigureDataTable = _ => new ExcelDataTableConfiguration
        //        {
        //            UseHeaderRow = false // To preserve Asset1 etc.
        //        }
        //    };

        //    var hiddenDataSet = reader2.AsDataSet(hiddenConf);
        //    var hiddenData = hiddenDataSet.Tables.Cast<DataTable>().FirstOrDefault(t => t.TableName == "HiddenData");

        //    if (hiddenData == null)
        //    {
        //        Console.WriteLine("No 'HiddenData' sheet found. Skipping dropdown/radiobutton mapping.");
        //        return result;
        //    }

        //    // 🗺️ Build display → ID mappings from HiddenData sheet
        //    var mappings = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        //    for (int col = 0; col < hiddenData.Columns.Count; col += 2)
        //    {
        //        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        //        for (int row = 0; row < hiddenData.Rows.Count; row++)
        //        {
        //            var display = hiddenData.Rows[row][col]?.ToString();
        //            var id = (col + 1 < hiddenData.Columns.Count) ? hiddenData.Rows[row][col + 1]?.ToString() : null;

        //            if (!string.IsNullOrEmpty(display) && !string.IsNullOrEmpty(id))
        //                map[display.Trim()] = id.Trim();
        //        }

        //        // Dynamically name mapping group using first value
        //        string headerKey = hiddenData.Rows[0][col]?.ToString() ?? $"List_{col}";
        //        headerKey = System.Text.RegularExpressions.Regex.Replace(headerKey, @"\d+$", "").Trim(); // Remove trailing numbers
        //        if (map.Count > 0)
        //            mappings[headerKey] = map;
        //    }

        //    // ✅ Merge both dropdown and radio fields
        //    var fieldsToMap = dropdownFields.Concat(radiofields).Distinct(StringComparer.OrdinalIgnoreCase);

        //    // 🔁 Replace display text with IDs in both dropdown & radio fields
        //    foreach (var row in result)
        //    {
        //        foreach (var field in fieldsToMap)
        //        {
        //            if (!mainTable.Columns.Contains(field))
        //                continue;

        //            var displayValue = row[field]?.ToString();
        //            if (string.IsNullOrWhiteSpace(displayValue))
        //                continue;

        //            // Try all mappings to find a match
        //            foreach (var map in mappings.Values)
        //            {
        //                if (map.TryGetValue(displayValue, out var id))
        //                {
        //                    row[field] = id;
        //                    break;
        //                }
        //            }
        //        }
        //    }

        //    Console.WriteLine($"✅ Successfully read and mapped {result.Count} rows from Excel.");
        //    return result;
        //}


        //public static List<Dictionary<string, string>> ReadExcelFileWithTelerik(string filePath, List<string> dropdownFields, List<string> radioFields)
        //{
        //    var workbook = LoadWorkbook(filePath);
        //    if (workbook == null)
        //    {
        //        Console.WriteLine("❌ Failed to load Excel workbook.");
        //        return new List<Dictionary<string, string>>();
        //    }

        //    // 📄 Get the first worksheet (main data)
        //    var mainWorksheet = workbook.Worksheets[0];
        //    var mainData = ReadWorksheetWithHeader(mainWorksheet);

        //    // 📄 Get "HiddenData" sheet
        //    Worksheet hiddenWorksheet = null;
        //    foreach (var sheet in workbook.Worksheets)
        //    {
        //        if (sheet.Name.Equals("HiddenData", StringComparison.OrdinalIgnoreCase))
        //        {
        //            hiddenWorksheet = sheet;
        //            break;
        //        }
        //    }

        //    if (hiddenWorksheet == null)
        //    {
        //        Console.WriteLine("⚠️ No 'HiddenData' worksheet found. Skipping mapping.");
        //        return mainData;
        //    }

        //    var mappings = ReadMappingsFromHiddenData(hiddenWorksheet);

        //    // 🛠 Combine dropdown & radio fields
        //    var fieldsToMap = dropdownFields.Concat(radioFields).Distinct(StringComparer.OrdinalIgnoreCase);

        //    // 🔁 Replace display values with IDs
        //    foreach (var row in mainData)
        //    {
        //        foreach (var field in fieldsToMap)
        //        {
        //            if (!row.ContainsKey(field) || string.IsNullOrWhiteSpace(row[field]))
        //                continue;

        //            string displayValue = row[field].Trim();
        //            foreach (var map in mappings.Values)
        //            {
        //                if (map.TryGetValue(displayValue, out var id))
        //                {
        //                    row[field] = id;
        //                    break;
        //                }
        //            }
        //        }
        //    }

        //    Console.WriteLine($"✅ Successfully read and mapped {mainData.Count} rows from Excel.");
        //    return mainData;
        //}
        public static List<DataRow> ReadExcelFileWithTelerik(string filePath, List<string?> datetime, List<string?> time, List<string?> date)
        {
            var workbook = LoadWorkbook(filePath);
            if (workbook == null)
            {
                Console.WriteLine("❌ Failed to load Excel workbook.");
                return new List<DataRow>();
            }

            // 📄 Get the first worksheet (main data)
            var mainWorksheet = workbook.Worksheets[0];
            var dataTable = ReadWorksheetToDataTable(mainWorksheet, datetime, time, date);

            // 📄 Get "HiddenData" sheet
            Worksheet? hiddenWorksheet = workbook.Worksheets
                .FirstOrDefault(sheet => sheet.Name.Equals("HiddenData", StringComparison.OrdinalIgnoreCase));


            return dataTable.AsEnumerable().ToList();



        }

        private static Workbook LoadWorkbook(string filePath)
        {
            var formatProvider = new XlsxFormatProvider();
            using var input = File.OpenRead(filePath);

            // No timeout
            return formatProvider.Import(input, null);
        }
        private static DataTable ReadWorksheetToDataTable(Worksheet worksheet)
        {
            var dataTable = new DataTable();

            var usedCellRange = worksheet.UsedCellRange;
            var columnCount = usedCellRange.ColumnCount;
            var rowCount = usedCellRange.RowCount;

            if (rowCount == 0 || columnCount == 0)
                return dataTable;

            // Read headers
            for (int col = 0; col < columnCount; col++)
            {
                var headerCell = worksheet.Cells[usedCellRange.FromIndex.RowIndex, col].GetValue().Value;
                string columnName = "";

                if (headerCell is TextCellValue headerText)
                    columnName = headerText.Value?.Trim() ?? $"Column{col}";
                else if (headerCell is NumberCellValue headerNum)
                    columnName = headerNum.Value.ToString();
                else if (headerCell is BooleanCellValue headerBool)
                    columnName = headerBool.Value ? "TRUE" : "FALSE";


                else
                    columnName = $"Column{col}";

                if (!dataTable.Columns.Contains(columnName))
                {
                    dataTable.Columns.Add(columnName);
                }
                else
                {
                    // Prevent duplicate column names
                    dataTable.Columns.Add($"{columnName}_{col}");
                }
            }

            // Read data rows (starting from row 1)
            for (int row = 1; row < rowCount; row++)
            {
                var dataRow = dataTable.NewRow();
                for (int col = 0; col < columnCount; col++)
                {
                    var cell = worksheet.Cells[row + usedCellRange.FromIndex.RowIndex, col].GetValue().Value;

                    if (cell is TextCellValue textVal)
                        dataRow[col] = textVal.Value?.Trim() ?? string.Empty;
                    else if (cell is NumberCellValue numVal)
                        dataRow[col] = numVal.Value.ToString().Trim();
                    else if (cell is BooleanCellValue boolVal)
                        dataRow[col] = boolVal.Value ? "TRUE" : "FALSE";

                    else
                        dataRow[col] = string.Empty;
                }
                dataTable.Rows.Add(dataRow);
            }

            return dataTable;
        }
        private static DataTable ReadWorksheetToDataTable(
         Worksheet worksheet,
         // For date-only fields (no time)
         List<string?>? dateTimeFields = null,  // For datetime fields
         List<string?>? timeFields = null, List<string?>? dateFields = null)      // For time-only fields

        {
            var dataTable = new DataTable();

            var usedCellRange = worksheet.UsedCellRange;
            var columnCount = usedCellRange.ColumnCount;
            var rowCount = usedCellRange.RowCount;

            if (rowCount == 0 || columnCount == 0)
                return dataTable;

            dateFields ??= new List<string?>();
            dateTimeFields ??= new List<string?>();
            timeFields ??= new List<string?>();

            // Read headers and create columns with appropriate data types
            var columnNames = new List<string>();

            for (int col = 0; col < columnCount; col++)
            {
                var headerCell = worksheet.Cells[usedCellRange.FromIndex.RowIndex, col].GetValue().Value;
                string columnName;

                if (headerCell is TextCellValue headerText)
                    columnName = headerText.Value?.Trim() ?? $"Column{col}";
                else if (headerCell is NumberCellValue headerNum)
                    columnName = headerNum.Value.ToString();
                else if (headerCell is BooleanCellValue headerBool)
                    columnName = headerBool.Value ? "TRUE" : "FALSE";
                else
                    columnName = $"Column{col}";

                columnName = columnName.Trim();
                columnNames.Add(columnName);

                // Determine column data type
                Type columnType = typeof(string);  // default

                if (dateTimeFields.Contains(columnName, StringComparer.OrdinalIgnoreCase))
                    columnType = typeof(DateTime);
                else if (dateFields.Contains(columnName, StringComparer.OrdinalIgnoreCase))
                    columnType = typeof(DateTime);
                else if (timeFields.Contains(columnName, StringComparer.OrdinalIgnoreCase))
                    columnType = typeof(TimeSpan);

                if (!dataTable.Columns.Contains(columnName))
                    dataTable.Columns.Add(columnName, columnType);
                else
                    dataTable.Columns.Add($"{columnName}_{col}", columnType);
            }

            // Read data rows
            for (int row = 1; row < rowCount; row++)
            {
                var dataRow = dataTable.NewRow();

                for (int col = 0; col < columnCount; col++)
                {
                    var cell = worksheet.Cells[row + usedCellRange.FromIndex.RowIndex, col].GetValue().Value;
                    string currentColumn = columnNames[col];

                    if (cell is TextCellValue textVal)
                    {
                        var cellText = textVal.Value?.Trim() ?? "";

                        if (dateTimeFields.Contains(currentColumn, StringComparer.OrdinalIgnoreCase))
                        {
                            if (DateTime.TryParse(cellText, out var dt))
                                dataRow[col] = dt;
                            else
                                dataRow[col] = DBNull.Value;
                        }
                        else if (dateFields.Contains(currentColumn, StringComparer.OrdinalIgnoreCase))
                        {
                            if (DateTime.TryParse(cellText, out var dt))
                                dataRow[col] = dt.Date;  // strip time part
                            else
                                dataRow[col] = DBNull.Value;
                        }
                        else if (timeFields.Contains(currentColumn, StringComparer.OrdinalIgnoreCase))
                        {
                            if (TimeSpan.TryParse(cellText, out var ts))
                                dataRow[col] = ts;
                            else
                                dataRow[col] = DBNull.Value;
                        }
                        else
                        {
                            dataRow[col] = cellText;
                        }
                    }
                    else if (cell is NumberCellValue numVal)
                    {
                        if (dateTimeFields.Contains(currentColumn, StringComparer.OrdinalIgnoreCase))
                        {
                            dataRow[col] = DateTime.FromOADate(numVal.Value);
                        }
                        else if (dateFields.Contains(currentColumn, StringComparer.OrdinalIgnoreCase))
                        {
                            dataRow[col] = DateTime.FromOADate(numVal.Value).Date; // date only
                        }
                        else if (timeFields.Contains(currentColumn, StringComparer.OrdinalIgnoreCase))
                        {
                            dataRow[col] = TimeSpan.FromDays(numVal.Value);
                        }
                        else
                        {
                            dataRow[col] = numVal.Value.ToString().Trim();
                        }
                    }
                    else if (cell is BooleanCellValue boolVal)
                    {
                        dataRow[col] = boolVal.Value ? "TRUE" : "FALSE";
                    }
                    else
                    {
                        dataRow[col] = DBNull.Value;
                    }
                }

                dataTable.Rows.Add(dataRow);
            }

            return dataTable;
        }


        //private static DataTable ReadWorksheetToDataTable(Worksheet worksheet)
        //{
        //    var dataTable = new DataTable();
        //    var usedCellRange = worksheet.UsedCellRange;

        //    int startRow = usedCellRange.FromIndex.RowIndex;
        //    int startCol = usedCellRange.FromIndex.ColumnIndex;
        //    int endRow = usedCellRange.ToIndex.RowIndex;
        //    int endCol = usedCellRange.ToIndex.ColumnIndex;

        //    int columnCount = endCol - startCol + 1;
        //    int rowCount = endRow - startRow + 1;

        //    if (rowCount == 0 || columnCount == 0)
        //        return dataTable;

        //    // Read header row
        //    for (int col = startCol; col <= endCol; col++)
        //    {
        //        var cell = worksheet.Cells[startRow, col].GetValue().Value;
        //        string columnName = cell?.ToString()?.Trim() ?? $"Column{col}";

        //        // Avoid duplicate column names
        //        if (!dataTable.Columns.Contains(columnName))
        //            dataTable.Columns.Add(columnName);
        //        else
        //            dataTable.Columns.Add($"{columnName}_{col}");
        //    }

        //    // Read remaining rows
        //    for (int row = startRow + 1; row <= endRow; row++)
        //    {
        //        var dataRow = dataTable.NewRow();

        //        for (int col = startCol; col <= endCol; col++)
        //        {
        //            var cell = worksheet.Cells[row, col].GetValue().Value;
        //            dataRow[col - startCol] = cell?.ToString() ?? string.Empty;
        //        }

        //        dataTable.Rows.Add(dataRow);
        //    }

        //    return dataTable;
        //}


        //private static DataTable ReadWorksheetToDataTable(Worksheet worksheet)
        //{
        //    var dataTable = new DataTable();
        //    var usedCellRange = worksheet.UsedCellRange;

        //    int startRow = usedCellRange.FromIndex.RowIndex;
        //    int startCol = usedCellRange.FromIndex.ColumnIndex;
        //    int endRow = usedCellRange.ToIndex.RowIndex;
        //    int endCol = usedCellRange.ToIndex.ColumnIndex;

        //    if (endRow < startRow || endCol < startCol)
        //        return dataTable;

        //    // Read header row
        //    for (int col = startCol; col <= endCol; col++)
        //    {
        //        var cellValue = worksheet.Cells[startRow, col].GetValue().Value;
        //        string columnName = ExtractCellValueAsString(cellValue) ?? $"Column{col}";

        //        if (!dataTable.Columns.Contains(columnName))
        //            dataTable.Columns.Add(columnName);
        //        else
        //            dataTable.Columns.Add($"{columnName}_{col}");
        //    }

        //    // Read data rows
        //    for (int row = startRow + 1; row <= endRow; row++)
        //    {
        //        var dataRow = dataTable.NewRow();

        //        for (int col = startCol; col <= endCol; col++)
        //        {
        //            var cellValue = worksheet.Cells[row, col].GetValue().Value;
        //            dataRow[col - startCol] = ExtractCellValueAsString(cellValue) ?? string.Empty;
        //        }

        //        dataTable.Rows.Add(dataRow);
        //    }

        //    return dataTable;
        //}

        //private static string ExtractCellValueAsString(ICellValue cellValue)
        //{
        //    if (cellValue == null)
        //        return null;

        //    switch (cellValue)
        //    {
        //        case TextCellValue text:
        //            return text.Value;

        //        case NumberCellValue number:
        //            double val = number.Value;

        //            // 🔍 Try to detect date from Excel serial number
        //            if (val >= 1 && val <= 60000) // Roughly between year 1900 and ~2064
        //            {
        //                try
        //                {
        //                    DateTime asDate = DateTime.FromOADate(val);
        //                    return asDate.ToString("yyyy-MM-dd");  // Or your preferred format
        //                }
        //                catch
        //                {
        //                    // If it fails, fallback to raw number
        //                    return val.ToString();
        //                }
        //            }

        //            return val.ToString();

        //        case BooleanCellValue boolean:
        //            return boolean.Value ? "TRUE" : "FALSE";

        //        default:
        //            return cellValue.ToString(); // fallback
        //    }
        //}





        private static List<DataRow>? ReadCsvFile(string filePath)
        {
            try
            {
                DataTable dataTable = new DataTable();
                string[] headers = File.ReadLines(filePath).First().Split(',');

                foreach (string header in headers)
                {
                    dataTable.Columns.Add(header.Trim('"').Trim());
                }

                bool isFirstLine = true;
                foreach (string line in File.ReadLines(filePath))
                {
                    if (isFirstLine)
                    {
                        isFirstLine = false;
                        continue;
                    }

                    List<string> fields = ParseCsvLine(line);
                    if (fields.Count != headers.Length)
                    {
                        Console.WriteLine($"Warning: Line skipped due to incorrect field count: {line}");
                        continue;
                    }

                    DataRow row = dataTable.NewRow();
                    for (int i = 0; i < headers.Length; i++)
                    {
                        row[i] = fields[i];
                    }
                    dataTable.Rows.Add(row);
                }

                return dataTable.AsEnumerable().ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading CSV file: {ex.Message}");
                return null;
            }
        }

        private static List<string> ParseCsvLine(string line)
        {
            List<string> result = new List<string>();
            bool inQuotes = false;
            StringBuilder field = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(field.ToString());
                    field.Clear();
                }
                else
                {
                    field.Append(c);
                }
            }

            result.Add(field.ToString());
            return result;
        }



    }
}

public class ImportMetadata
{
    public int ImporterId { get; set; }
    public int ProfileId { get; set; }
    public bool IsSwitch { get; set; }
    public string? SwitchLabel1 { get; set; }
    public string? SwitchLabel2 { get; set; }
    public int? Length { get; set; }
    public int? Precision { get; set; }
    public int? MinValue { get; set; }
    public int? MaxValue { get; set; }
    public int? Scale { get; set; }
    public string SourceTableName { get; set; } = string.Empty;
    public string SourceTextFieldName { get; set; } = string.Empty;
    public string PrimaryKeyName { get; set; } = string.Empty;
    public string PrimaryKeyType { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;
    public FieldTypeEnum FieldType { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public byte[] FileContent { get; set; } = Array.Empty<byte>();

    public int TableId { get; set; }
    public bool Mandatory { get; set; }
    public bool RangeSlider { get; set; }
    public string TableName { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public int TabIndex { get; set; }

}


