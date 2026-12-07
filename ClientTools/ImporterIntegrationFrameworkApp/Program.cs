using System.Data;
//using System.Data.SqlClient;
using System.Text;
using System.Text.RegularExpressions;
using ImporterIntegrationFrameworkApp.Classes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Telerik.Windows.Documents.Spreadsheet.Model;
using System.Reflection;
using Dapper;
using System.Diagnostics;
using Serilog;
using ClosedXML.Excel;
using Entities.Models.RuleCriteria;
using System.Dynamic;
using Z.Dapper.Plus;
using Microsoft.Data.SqlClient;
using Renci.SshNet;
using ImporterIntegrationFrameworkApp.Enums;
using Microsoft.Win32.TaskScheduler;
using Task = System.Threading.Tasks.Task;


namespace ImporterIntegrationFrameworkApp
{
    class Program
    {
        public enum EnumIntegrationType
        {
            File = 1,
            XmlFile = 2,
            RestPull = 4,
            RestPush = 8,
            Soap = 128,
        }

        static async Task Main(string[] args)
        {
            // 🔹 Debug: confirm args
            Console.WriteLine($"Args Count: {args.Length}");
            for (int i = 0; i < args.Length; i++)
                Console.WriteLine($"Arg[{i}] = {args[i]}");

            // 🔹 Load config
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var scheduledTasksConfig = config
                .GetSection("ScheduledTasks")
                .Get<ScheduledTasksConfig>();

            if (scheduledTasksConfig == null)
            {
                Console.WriteLine("❌ ScheduledTasks config missing");
                return;
            }

            string exePath = !string.IsNullOrEmpty(scheduledTasksConfig.ExecutablePath)
                ? scheduledTasksConfig.ExecutablePath
                : Process.GetCurrentProcess().MainModule!.FileName!;

            string workingDir = scheduledTasksConfig.WorkingDirectory;

            // =====================================================
            // 🔹 MODE 1: Scheduler creation
            // =====================================================
            if (args.Length > 0)
            {
                Console.WriteLine("🔧 Creating scheduled task...");

                switch (args[0])
                {
                    case "--schedule-File":
                        {
                            var fileIntegration = MapToSchedulerOptions(
                                scheduledTasksConfig.FileIntegration,
                                workingDir,
                                exePath,
                                "File 3"
                            );

                            SchedulerHelper.CreateTask(fileIntegration);
                            break;
                        }

                    case "--schedule-XmlFile":
                        {
                            var xmlFileIntegration = MapToSchedulerOptions(
                                scheduledTasksConfig.XmlFileIntegration,
                                workingDir,
                                exePath,
                                "XmlFile 3"
                            );

                            SchedulerHelper.CreateTask(xmlFileIntegration);
                            break;
                        }

                    case "--schedule-RestPull":
                        {
                            var restPullIntegration = MapToSchedulerOptions(
                                scheduledTasksConfig.RestPullIntegration,
                                workingDir,
                                exePath,
                                "RestPull 3"
                            );

                            SchedulerHelper.CreateTask(restPullIntegration);
                            break;
                        }

                    case "--schedule-RestPush":
                        {
                            var restPushIntegration = MapToSchedulerOptions(
                                scheduledTasksConfig.RestPushIntegration,
                                workingDir,
                                exePath,
                                "RestPush 3"
                            );

                            SchedulerHelper.CreateTask(restPushIntegration);
                            break;
                        }

                    case "File":
                    case "XmlFile":
                    case "RestPull":
                    case "RestPush":
                        Console.WriteLine("Running Importer...");
                        //await InvokeStaticRun("ImporterIntegrationFrameworkApp.Program");
                        break;

                    default:
                        Console.WriteLine("❌ Unknown integration type.");
                        break;
                }
            }



            // =====================================================
            // 🔹 MODE 2: Integration execution
            // =====================================================
            if (args.Length < 2)
            {
                Console.WriteLine("❌ Usage: <IntegrationType> <MaxParallelJobs>");
                return;
            }

            // 🔹 Serilog setup
            SetupLogging();

            string requestId = Guid.NewGuid().ToString();
            Log.Information("Application started | RequestId {RequestId}", requestId);

            var integrationType = Enum.Parse<IntegrationType>(args[0], true);
            int maxParallelJobs = int.Parse(args[1]);

            string connectionString = GetConnectionString();
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                Console.WriteLine("❌ Connection string missing");
                return;
            }

            if (JobsManager.IsAnyJobRunning(integrationType, maxParallelJobs, connectionString))
            {
                Log.Warning("Max parallel jobs already running for {Type}", integrationType);
                return;
            }

            var integrationIds = JobsManager.GetIntegrationsToExecute(
                integrationType,
                DateTime.Now,
                args,
                connectionString
            );

            JobsManager.ProcessIntegrations(
                integrationType,
                integrationIds,
                maxParallelJobs
            );

            Log.Information(
                "Integration completed | {Method} | RequestId {RequestId}",
                MethodBase.GetCurrentMethod()?.Name,
                requestId
            );
        }

        public bool processTemplateTableData(
        Worksheet objExcelWorksheet,
        int integrationID,
        DataTable dtTemp,
        //Dictionary<string, Dictionary<string, object>> mappings, // ✅ dictionary
        string strConnection,
        string strExtension,
        string strActualFileName,
        string strSFTPFolderPath,
        //string strActualFilePath,
        DataTable dtValuelist,
        Char DelimiterCharacter,
        List<List<string>> objCollectionForCsvFile,
        //int strFolderLocationType,
        int emailTemplateID,
        string qTransactionID,
        List<ErrorLog> errors,
        string templateTableKeyField,
        string tableName,
        DataTable dtHeaderData,
        string strSFTPFolder,
        byte[] existingFileBytes
        )
        {

            int rowIndex = 1;
            int failedRowCount = 0;

            var validRows = new List<Dictionary<string, object>>();
            var failedRows = new List<(int RowIndex, List<string> Errors, List<string> ErrorColumns)>();
            var tempCheckboxSelections = new Dictionary<string, (string SourceTableName, List<(object? Instance, List<object>? Ids)> Selections)>();

            // Preload model reflection data once
            var modelType = GetModelTypeByTableName($"{tableName}Model")!;
            var props = modelType.GetProperties();

            // Cache dropdown data
            var dropdownTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                               {
                                   "dropdown", "radiogroup", "checkboxgroup"
                               };

            var dropdownLookups = BuildDropdownLookups(dtTemp, dropdownTypes, strConnection);

            // Main SQL connection reused for final bulk insert
            using var connection = new SqlConnection(strConnection);
            connection.Open();

            for (int i = 0; i < dtValuelist.Rows.Count; i++)
            {
                DataRow excelRow = dtValuelist.Rows[i];
                var rowErrors = new List<string>();
                var rowErrorColumns = new List<string>();
                var rowData = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

                foreach (DataRow field in dtTemp.Rows)
                {
                    string fileFieldName = field["FileFieldName"]?.ToString()?.TrimEnd() ?? "";
                    string fieldName = field["FieldName"]?.ToString()?.TrimEnd() ?? "";
                    string fieldType = field["FieldType"]?.ToString()?.TrimEnd() ?? "";
                    int fieldTypeId = field["FieldTypeID"] != DBNull.Value ? Convert.ToInt32(field["FieldTypeID"]) : 0;
                    int length = field["Length"] != DBNull.Value ? Convert.ToInt32(field["Length"]) : 0;
                    bool mandatory = field["Mandatory"] != DBNull.Value && Convert.ToBoolean(field["Mandatory"]);
                    string sourceTable = field["SourceTableName"]?.ToString()?.TrimEnd() ?? "";
                    string sourceTextField = field["SourceTextFieldName"]?.ToString()?.TrimEnd() ?? "";

                    var rawValue = excelRow[fileFieldName];
                    string? rawString = rawValue == DBNull.Value ? null : rawValue.ToString()?.Trim();

                    if (mandatory && string.IsNullOrWhiteSpace(rawString))
                    {
                        rowErrors.Add($"Field '{fileFieldName}' (DB: {fieldName}) is mandatory and missing.");
                        continue;
                    }

                    object? finalValue = DBNull.Value;

                    try
                    {
                        if (dropdownTypes.Contains(fieldType))
                        {
                            var lookupKey = rawString?.Trim().ToLower() ?? "";

                            if (fieldType.Equals("checkboxgroup", StringComparison.OrdinalIgnoreCase))
                            {
                                var selectedOptions = (rawString ?? "")
                                    .Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                                    .Select(v => v.Trim().ToLower())
                                    .ToList();

                                if (dropdownLookups.TryGetValue(fieldName, out var lookupMap))
                                {
                                    var ids = selectedOptions
                                        .Where(opt => lookupMap.ContainsKey(opt))
                                        .Select(opt => lookupMap[opt])
                                        .ToList();

                                    if (!tempCheckboxSelections.ContainsKey(fieldName))
                                        tempCheckboxSelections[fieldName] = (sourceTable, new());

                                    tempCheckboxSelections[fieldName].Selections.Add((null, ids));

                                    string propName = $"{fieldName}_{sourceTable}Ids";
                                    var idsProp = props.FirstOrDefault(p => p.Name.Equals(propName, StringComparison.OrdinalIgnoreCase));
                                    if (idsProp != null)
                                        idsProp.SetValue(null, string.Join(",", ids));

                                    continue;
                                }
                            }
                            else if (dropdownLookups.TryGetValue(fieldName, out var lookupMap))
                            {
                                if (lookupMap.TryGetValue(lookupKey, out var id))
                                    finalValue = id;
                                else
                                    rowErrors.Add($"Invalid value '{rawString}' for dropdown '{fieldName}'.");
                            }
                        }
                        else
                        {
                            // Basic type parsing
                            var parseResult = ParseFieldValue(fileFieldName, fieldType, rawString, fieldName, fieldTypeId, length);

                            // parsed value
                            finalValue = parseResult.Value;

                            // collect errors (if any)
                            if (!parseResult.IsValid)


                            {
                                rowErrors.AddRange(parseResult.Errors);
                                rowErrorColumns.AddRange(parseResult.ErrorColumns);
                            }
                            //failedRows.Add((rowIndex, rowErrors, rowErrorColumns));
                        }
                        rowData[fieldName] = finalValue ?? DBNull.Value;
                    }
                    catch (Exception ex)
                    {
                        rowErrors.Add($"Field '{fileFieldName}' validation failed: {ex.Message}");
                    }
                }

                // Model validation
                var obj = MapRowDataToModel(tableName, rowData);
                var validations = RunPerRecordValidation(tableName, obj);

                if (validations != null && validations.Count > 0)
                {
                    foreach (var validation in validations)
                    {
                        string fileFieldName = dtTemp.AsEnumerable()
                            .FirstOrDefault(row => string.Equals(row.Field<string>("FieldName"), validation.FieldName, StringComparison.OrdinalIgnoreCase))
                            ?.Field<string>("FileFieldName") ?? string.Empty;
                        string failMessage = validation.FailMessage ?? "";

                        if (failMessage.Contains(":"))
                        {
                            var parts = failMessage.Split(new[] { ':' }, 2);
                            failMessage = $"{fileFieldName}: {parts[1].Trim()}";
                        }

                        rowErrors.Add(failMessage);
                        //rowErrors.Add(validation.FailMessage ?? "");
                        rowErrorColumns.Add(fileFieldName);
                    }

                    failedRows.Add((rowIndex, rowErrors, rowErrorColumns));
                }
                else if (rowErrors.Count > 0)
                {
                    failedRows.Add((rowIndex, rowErrors, rowErrorColumns));
                }
                else
                {
                    validRows.Add(rowData);
                }

                rowIndex++;
            }

            // ✅ Generate rejected file only once
            if (failedRows.Any())
            {
                failedRowCount = failedRows.Count;
                HandleRejectedFile(dtValuelist, failedRows, strActualFileName, strExtension, existingFileBytes, strConnection, dtHeaderData, integrationID);
            }

            // ✅ Bulk insert once
            BulkInsertOrUpdateValidRecords(connection, validRows, tableName, true, tempCheckboxSelections);

            Console.WriteLine($"✅ Inserted {validRows.Count} | ❌ Failed {failedRows.Count}");
            return failedRowCount == 0;

            #region working Code 
            //int rowIndex = 1;
            //var countforfailesrow = 0;
            //var validRows = new List<Dictionary<string, object>>();
            //var failedRows = new List<(int RowIndex, List<string> Errors, List<string> ErrorColumns)>();
            //var tempcheckboxGroupSelections = new Dictionary<string, (string SourceTableName, List<(object? Instance, List<object>? Ids)> Selections)>();
            //var checkboxGroupSelections = new Dictionary<string, (string SourceTableName, List<(object? Instance, List<object>? Ids)> Selections)>();


            //List<object> list = dtValuelist.AsEnumerable()
            //   .Select(row => (object)dtValuelist.Columns
            //   .Cast<DataColumn>()
            //   .ToDictionary(col => col.ColumnName, col => row[col]))
            //   .ToList();


            //foreach (DataRow excelRow in dtValuelist.Rows)
            //{
            //    string fileFieldName = "";
            //    var rowErrors = new List<string>();
            //    var rowErrorColumns = new List<string>();
            //    var rowData = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

            //    foreach (DataRow field in dtTemp.Rows)
            //    {
            //        fileFieldName = field["FileFieldName"]?.ToString()?.TrimEnd() ?? "";
            //        string fieldName = field["FieldName"]?.ToString()?.TrimEnd() ?? "";
            //        string fieldType = field["FieldType"]?.ToString()?.TrimEnd() ?? "";
            //        int length = field["Length"] != DBNull.Value ? Convert.ToInt32(field["Length"]) : 0;
            //        bool mandatory = field["Mandatory"] != DBNull.Value && Convert.ToBoolean(field["Mandatory"]);
            //        string SourceTableName = field["SourceTableName"]?.ToString()?.TrimEnd() ?? "";
            //        string SourceTextFieldName = field["SourceTextFieldName"]?.ToString()?.TrimEnd() ?? "";
            //        var modelType = GetModelTypeByTableName(tableName + "Model")!;
            //        var instance = Activator.CreateInstance(modelType);
            //        var props = modelType.GetProperties();
            //        var rawValue = excelRow[fileFieldName];
            //        string? rawString = rawValue == DBNull.Value ? null : rawValue.ToString()?.Trim();

            //        if (mandatory && string.IsNullOrWhiteSpace(rawString))
            //        {
            //            rowErrors.Add($"Field '{fileFieldName}' (DB: {fieldName}) is mandatory and missing.");
            //            continue;
            //        }

            //        object? finalValue = DBNull.Value;
            //        Dictionary<string, Dictionary<string, object>> dropdownLookups = new();


            //        if (fieldType== "dropdown" || fieldType == "radiogroup" || fieldType == "checkboxgroup")
            //        {
            //            using (var connection = new SqlConnection(strConnection))
            //            {
            //                connection.Open();
            //                dropdownLookups = dtTemp.AsEnumerable()
            //                            .Where(row =>
            //                                (row.Field<string>("FieldType") ?? "").Equals("dropdown", StringComparison.OrdinalIgnoreCase) ||
            //                                (row.Field<string>("FieldType") ?? "").Equals("radiogroup", StringComparison.OrdinalIgnoreCase) ||
            //                                (row.Field<string>("FieldType") ?? "").Equals("checkboxgroup", StringComparison.OrdinalIgnoreCase))
            //                            .ToDictionary(
            //                                row => row.Field<string>("FieldName") ?? string.Empty, // avoid null key
            //                                row =>
            //                                {
            //                                    string sourceTable = row.Field<string>("SourceTableName") ?? "";
            //                                    string sourceTextField = row.Field<string>("SourceTextFieldName") ?? "";

            //                                    if (string.IsNullOrWhiteSpace(sourceTable) || string.IsNullOrWhiteSpace(sourceTextField))
            //                                        return new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            //                                    var records = connection.Query(
            //                                        $"SELECT Id, [{sourceTextField}] AS Name FROM [{sourceTable}]"
            //                                    ).ToList();

            //                                    return records
            //                                        .Where(rec => !string.IsNullOrWhiteSpace((string?)rec.Name))
            //                                        .GroupBy(rec => ((string?)rec.Name)?.Trim().ToLower() ?? "")
            //                                        .ToDictionary(
            //                                            g => g.Key,
            //                                            g => (object)g.First().Id,
            //                                            StringComparer.OrdinalIgnoreCase
            //                                        );
            //                                }
            //                             );
            //            }
            //        }

            //        #region without null handlecode so give warning
            //        //dropdownLookups = dtTemp.AsEnumerable()
            //        //    .Where(row =>
            //        //        row.Field<string>("FieldType") == "dropdown" ||
            //        //        row.Field<string>("FieldType") == "radiogroup" ||
            //        //        row.Field<string>("FieldType") == "checkboxgroup")
            //        //    .ToDictionary(
            //        //        row => row.Field<string>("FieldName"),
            //        //        row =>
            //        //        {
            //        //            string sourceTable = row.Field<string>("SourceTableName");
            //        //            string sourceTextField = row.Field<string>("SourceTextFieldName");

            //        //            var records = connection.Query(
            //        //                $"SELECT Id, [{sourceTextField}] AS Name FROM [{sourceTable}]"
            //        //            ).ToList();

            //        //            return records
            //        //                .Where(rec => !string.IsNullOrWhiteSpace((string)rec.Name))
            //        //                .GroupBy(rec => ((string)rec.Name).Trim().ToLower())
            //        //                .ToDictionary(
            //        //                    g => g.Key,
            //        //                    g => (object)g.First().Id,
            //        //                    StringComparer.OrdinalIgnoreCase
            //        //                );
            //        //        }
            //        //    );
            //        #endregion
            //        if (!string.IsNullOrWhiteSpace(rawString))
            //        {
            //            try
            //            {
            //                switch (fieldType.ToLower())
            //                {
            //                    case "nvarchar":
            //                    case "varchar":
            //                        if (length > 0 && rawString.Length > length)
            //                        {
            //                            //rowErrors.Add($"Field '{fileFieldName}' exceeds max length {length}.");
            //                            Serilog.Log.Error("❌ Field '{FieldName}' exceeds max length {Length}. Value: {Value}", fileFieldName, length, rawString);
            //                        }
            //                        finalValue = rawString;
            //                        break;

            //                    case "int":
            //                        if (int.TryParse(rawString, out int intVal))
            //                            finalValue = intVal;
            //                        else
            //                        {
            //                            Serilog.Log.Error(new Exception("Must be int"),
            //                                "❌ Invalid data type | FieldName: {FieldName} | FieldType: {FieldType} | Value: {Value}",
            //                                fileFieldName, fieldType, rawString);
            //                            finalValue = DBNull.Value;
            //                        }
            //                        break;

            //                    case "bigint":
            //                        if (long.TryParse(rawString, out long bigVal))
            //                            finalValue = bigVal;
            //                        else
            //                        {
            //                            Serilog.Log.Error(new Exception("Must be bigint"),
            //                                "❌ Invalid data type | FieldName: {FieldName} | FieldType: {FieldType} | Value: {Value}",
            //                                fileFieldName, fieldType, rawString);
            //                            finalValue = DBNull.Value;
            //                        }
            //                        break;

            //                    case "decimal":
            //                    case "numeric":
            //                        if (decimal.TryParse(rawString, out decimal decVal))
            //                            finalValue = decVal;
            //                        else
            //                        {
            //                            Serilog.Log.Error(new Exception("Must be decimal"),
            //                                "❌ Invalid data type | FieldName: {FieldName} | FieldType: {FieldType} | Value: {Value}",
            //                                fileFieldName, fieldType, rawString);
            //                            finalValue = DBNull.Value;
            //                        }
            //                        break;

            //                    case "datetime":
            //                    case "date":
            //                        if (DateTime.TryParse(rawString, out DateTime dateVal))
            //                            finalValue = dateVal;
            //                        else
            //                        {
            //                            Serilog.Log.Error(new Exception("Must be date"),
            //                                "❌ Invalid data type | FieldName: {FieldName} | FieldType: {FieldType} | Value: {Value}",
            //                                fileFieldName, fieldType, rawString);
            //                            finalValue = DBNull.Value;
            //                        }
            //                        break;

            //                    case "bit":
            //                        if (rawString.Equals("1") || rawString.Equals("true", StringComparison.OrdinalIgnoreCase))
            //                            finalValue = true;
            //                        else if (rawString.Equals("0") || rawString.Equals("false", StringComparison.OrdinalIgnoreCase))
            //                            finalValue = false;
            //                        else
            //                        {
            //                            Serilog.Log.Error(new Exception("Must be 0/1 or true/false"),
            //                                "❌ Invalid data type | FieldName: {FieldName} | FieldType: {FieldType} | Value: {Value}",
            //                                fileFieldName, fieldType, rawString);
            //                            finalValue = DBNull.Value;
            //                        }
            //                        break;

            //                    // ✅ Dropdown / RadioGroup / CheckboxGroup handling
            //                    case "dropdown":
            //                    case "radiogroup":
            //                    case "checkboxgroup":
            //                        {
            //                            var lookupKey = rawString?.Trim().ToLower() ?? "";

            //                            if (fieldType.Equals("dropdown", StringComparison.OrdinalIgnoreCase) ||
            //                                fieldType.Equals("radiogroup", StringComparison.OrdinalIgnoreCase))
            //                            {
            //                                // 🔹 Single selection
            //                                if (dropdownLookups.TryGetValue(fieldName, out var lookupMap) &&
            //                                    lookupMap.TryGetValue(lookupKey, out object? idObj))
            //                                {
            //                                    finalValue = idObj;
            //                                }
            //                                else
            //                                {
            //                                    rowErrors.Add($"Field '{fieldName}': lookup value '{rawString}' not found.");
            //                                    finalValue = null;
            //                                }
            //                            }
            //                            else if (fieldType.Equals("checkboxgroup", StringComparison.OrdinalIgnoreCase))
            //                            {
            //                                // 🔹 Multiple selections
            //                                rawString = rawString.Replace("\\n", "\n");

            //                                var selectedOptions = rawString
            //                                    .Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
            //                                    .Select(v => v.Trim().ToLower())
            //                                    .ToList();

            //                                var ids = new List<object>();

            //                                if (dropdownLookups.TryGetValue(fieldName, out var lookupMap))
            //                                {
            //                                    foreach (var opt in selectedOptions)
            //                                    {
            //                                        if (lookupMap.TryGetValue(opt, out object? idObj))
            //                                            ids.Add(idObj);
            //                                        else
            //                                        {
            //                                            rowErrors.Add($"Field '{fieldName}': lookup value '{opt}' not found.");
            //                                        }
            //                                    }
            //                                }
            //                                // 🔹 Store for later mapping table insert
            //                                if (!tempcheckboxGroupSelections.ContainsKey(fieldName))
            //                                {
            //                                    tempcheckboxGroupSelections[fieldName] = (
            //                                       SourceTableName,
            //                                        new List<(object? Instance, List<object>? Ids)>()
            //                                    );
            //                                }

            //                                tempcheckboxGroupSelections[fieldName].Selections.Add((instance, ids));

            //                                // 🔹 Also set {FieldName}_{SourceTableName}Ids property if it exists
            //                                var propName = $"{fieldName}_{SourceTableName}Ids";
            //                                var idsProp = props.FirstOrDefault(p =>
            //                                    p.Name.Equals(propName, StringComparison.OrdinalIgnoreCase));

            //                                if (idsProp != null && idsProp.CanWrite)
            //                                {
            //                                    idsProp.SetValue(instance, string.Join(",", ids));
            //                                }

            //                                continue; // skip default assignment
            //                            }

            //                            break;
            //                        }
            //                    default:
            //                        finalValue = rawString;
            //                        break;
            //                }
            //                rowData[fieldName] = finalValue ?? DBNull.Value;
            //            }
            //            catch (Exception ex)
            //            {
            //                rowErrors.Add($"Field '{fileFieldName}' validation failed: {ex.Message}");
            //            }
            //        }
            //    }


            //    var obj = MapRowDataToModel(tableName, rowData);
            //    var validations = RunPerRecordValidation(tableName, obj);

            //    if (validations != null && validations.Count > 0)
            //    {
            //        // Loop through each validation result
            //        int rejectrow = 0;
            //        foreach (var validation in validations)
            //        {
            //            fileFieldName = dtTemp.AsEnumerable()
            //               .Where(row =>
            //                   string.Equals(row.Field<string>("FieldName"), validation.FieldName, StringComparison.OrdinalIgnoreCase))
            //               .Select(row => row.Field<string>("FileFieldName"))
            //               .FirstOrDefault() ?? string.Empty;

            //            rowErrors.Add(validation.FailMessage ?? "");

            //            // Safely add column name (avoid null)
            //            rowErrorColumns.Add(fileFieldName);

            //            rejectrow++;
            //        }

            //        failedRows.Add((rowIndex, rowErrors, rowErrorColumns));
            //        // Add the row index and its errors to failed rows
            //        // ✅ include third item
            //    }
            //    else
            //    {
            //        // If no validation errors, add to valid rows
            //        validRows.Add(rowData);
            //    }
            //    rowIndex++;

            //    if (failedRows.Any())
            //    {
            //        string fileFormat = strExtension.ToLower(); // "csv", "xlsx"
            //        byte[] rejectedFileBytes;
            //        string rejectedFileName;

            //        if (fileFormat.ToLower() == ".csv")
            //        {
            //            var result = GenerateRejectedCsv(
            //                dtValuelist,
            //                failedRows,
            //                strActualFileName,
            //                fileFormat
            //            );

            //            rejectedFileBytes = result.FileBytes;
            //            rejectedFileName = result.FileName;
            //        }
            //        else
            //        {
            //            var result = GenerateRejectedFile(
            //                       dtValuelist,
            //                       failedRows,
            //                       existingFileBytes,
            //                       strActualFileName,
            //                       fileFormat
            //                   );

            //            rejectedFileBytes = result.FileBytes;
            //            rejectedFileName = result.FileName;
            //        }


            //        IntegrationTask.SaveIntegrationTaskStatuswithFailureWithFileIntegration(strConnection, Convert.ToString(integrationID), DateTime.Now.Date, true, false, "File Integration", dtHeaderData.Rows[0]["IncrementsTime"] != DBNull.Value && dtHeaderData.Rows[0]["IncrementsTime"] != null ? Convert.ToInt32(dtHeaderData.Rows[0]["IncrementsTime"]) : 0, Convert.ToInt32(dtHeaderData.Rows[0]["DirectionType"]), Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]), true);

            //        UploadRejectedFilePath(Convert.ToString(dtHeaderData.Rows[0]["SFTPHostName"]), Convert.ToString(dtHeaderData.Rows[0]["SFTPUserName"]), Convert.ToString(dtHeaderData.Rows[0]["SFTPPassword"]), Convert.ToInt32(dtHeaderData.Rows[0]["ExportFolderLocationType"]), rejectedFileBytes, rejectedFileName);

            //        countforfailesrow++;
            //        //return false;
            //    }

            //    else
            //    {
            //        Console.WriteLine("✅ All rows passed validation — no rejection file created.");

            //    }


            //}

            //using (var connection = new SqlConnection(strConnection))
            //{
            //    connection.Open();

            //    // Now you can call your methods with Dapper
            //    BulkInsertOrUpdateValidRecords(
            //    connection,          // IDbConnection
            //    validRows,           // List<Dictionary<string, object>>
            //    tableName,              // Table name
            //     true,                // hasIdColumn? true if "Site" table has ID
            //     checkboxGroupSelections
            //     );
            //}

            //Console.WriteLine($"✅ Inserted {validRows.Count} records. ❌ Failed: {failedRows.Count}");
            //if (countforfailesrow > 0)
            //{
            //    return false;
            //}
            //else
            //{
            //    return true;
            //}
            #endregion
        }

        public (byte[] FileBytes, string FileName) GenerateRejectedFile(DataTable dtValuelist, List<(int RowIndex, List<string> Errors, List<string> ErrorColumns)> failedRows, byte[] existingFileBytes, string originalFileName, string format)
        {
            string fileExtension = format.StartsWith(".") ? format.ToLower() : "." + format.ToLower();
            if (fileExtension != ".xlsx")
                throw new ArgumentException($"Unsupported file format: {fileExtension}. Only .xlsx is supported.");

            string rejectedFileName = Path.GetFileNameWithoutExtension(originalFileName) + "_Rejected" + fileExtension;

            // Clone structure and add RowIndex column
            DataTable rejectedTable = dtValuelist.Clone();
            rejectedTable.Columns.Add("RowIndex", typeof(int));

            // Add failed rows
            foreach (var (rowIndex, errors, errorColumns) in failedRows)
            {
                if (rowIndex - 1 < dtValuelist.Rows.Count)
                {
                    var originalRow = dtValuelist.Rows[rowIndex - 1];
                    var newRow = rejectedTable.NewRow();

                    for (int i = 0; i < dtValuelist.Columns.Count; i++)
                        newRow[i] = originalRow[i];

                    newRow["RowIndex"] = rowIndex;
                    rejectedTable.Rows.Add(newRow);
                }
            }

            using var ms = new MemoryStream();
            using (var workbook = new ClosedXML.Excel.XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Rejected Rows");

                // Insert table and get starting row
                var table = worksheet.Cell(1, 1).InsertTable(rejectedTable);
                int startRow = table.FirstRow().RowNumber(); // Header row
                int dataStartRow = startRow + 1;

                // Highlight errors
                for (int i = 0; i < rejectedTable.Rows.Count; i++)
                {
                    var (rowIndex, errors, errorColumns) = failedRows[i];
                    int excelRow = dataStartRow + i;

                    for (int j = 0; j < errorColumns.Count; j++)
                    {
                        string colName = errorColumns[j];
                        string errorMsg = (j < errors.Count) ? errors[j] : "";

                        // Normalize column name and match safely
                        string normalizedColName = colName.Trim().ToLower();
                        int colIndex = rejectedTable.Columns
                            .Cast<DataColumn>()
                            .ToList()
                            .FindIndex(c => c.ColumnName.Trim().ToLower() == normalizedColName) + 1;

                        if (colIndex > 0)
                        {
                            var cell = worksheet.Cell(excelRow, colIndex);
                            cell.Style.Fill.BackgroundColor = XLColor.LightPink;

                            if (!string.IsNullOrEmpty(errorMsg))
                            {
                                var comment = cell.GetComment();
                                if (comment == null)
                                {
                                    comment = cell.CreateComment();
                                }
                                comment.AddText(errorMsg);
                                comment.Visible = false;

                            }
                        }
                        else
                        {
                            Console.WriteLine($"Column '{colName}' not found in rejectedTable.");
                        }
                    }
                }

                workbook.SaveAs(ms);
            }

            return (ms.ToArray(), rejectedFileName);
        }

        #region BulkInsert Using Dapper Plus 
        //public void BulkInsertOrUpdateValidRecords(IDbConnection dbConnection, List<Dictionary<string, object>> successRows, string tableName, bool hasIdColumn, Dictionary<string, (string SourceTableName, List<(object Instance, List<object>? Ids)> Selections)> checkboxGroupSelections)
        #endregion

        public void BulkInsertOrUpdateValidRecords(
IDbConnection connection,
List<Dictionary<string, object>> rows,
string tableName,
bool hasIdColumn,
Dictionary<string, (string SourceTableName, List<(object Instance, List<object>? Ids)> Selections)> checkboxGroupSelections)
        {
            if (rows == null || rows.Count == 0) return;

            using var sqlConn = (SqlConnection)connection;

            if (sqlConn.State != ConnectionState.Open)
                sqlConn.Open();

            // 1️⃣ Create DataTable
            var table = new DataTable();

            foreach (var key in rows.First().Keys)
                table.Columns.Add(key);

            foreach (var row in rows)
            {
                var dataRow = table.NewRow();

                foreach (var kv in row)
                    dataRow[kv.Key] = kv.Value ?? DBNull.Value;

                table.Rows.Add(dataRow);
            }

            // 2️⃣ Temp table name
            string tempTable = "#TempBulkTable";

            // 3️⃣ Create temp table from target table
            sqlConn.Execute($@"SELECT TOP 0 * INTO {tempTable} FROM app.{tableName};");

            // 4️⃣ Bulk copy into temp table
            using (var bulk = new SqlBulkCopy(sqlConn))
            {
                bulk.DestinationTableName = tempTable;

                // Important: Map columns explicitly
                foreach (DataColumn column in table.Columns)
                {
                    bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                }

                bulk.WriteToServer(table);
            }

            // 5️⃣ Prepare MERGE columns
            var columns = table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();

            var updateColumns = columns
                .Where(c => c.ToLower() != "id")
                .Select(c => $"target.{c} = source.{c}");

            var insertColumns = string.Join(",", columns);
            var insertValues = string.Join(",", columns.Select(c => $"source.{c}"));

            var updateClause = string.Join(",", updateColumns);

            // 6️⃣ MERGE query
            string mergeSql = $@"
    MERGE app.{tableName} AS target
    USING {tempTable} AS source
    ON target.ID = source.ID
    WHEN MATCHED THEN
        UPDATE SET {updateClause}
    WHEN NOT MATCHED BY TARGET THEN
        INSERT ({insertColumns})
        VALUES ({insertValues});
";

            sqlConn.Execute(mergeSql);

            // 7️⃣ Drop temp table
            sqlConn.Execute($"DROP TABLE {tempTable};");
        }

        //{
        //    if (successRows == null || successRows.Count == 0)
        //        return;
        //    try
        //    {
        //        // ✅ Determine whether we are doing insert or update
        //        bool isNewInsert = !hasIdColumn || successRows.All(r => !r.ContainsKey("ID") || r["ID"] == null);

        //        // ✅ Convert dictionary rows into ExpandoObjects
        //        var expandoList = new List<ExpandoObject>();
        //        foreach (var row in successRows)
        //        {
        //            dynamic expando = new ExpandoObject();
        //            var dict = (IDictionary<string, object>)expando;

        //            foreach (var kv in row)
        //            {
        //                object? value = kv.Value;

        //                if (kv.Key.Equals("joinDate", StringComparison.OrdinalIgnoreCase) &&
        //                    DateTime.TryParse(value?.ToString(), out DateTime dt))
        //                {
        //                    value = dt;
        //                }
        //                else if (kv.Key.Equals("Active", StringComparison.OrdinalIgnoreCase))
        //                {
        //                    value = Convert.ToBoolean(value);
        //                }

        //                dict[kv.Key] = value;
        //            }

        //            expandoList.Add(expando);
        //        }

        //        // ✅ Configure Dapper Plus mapping dynamically
        //        // (tableName must match exactly with your database table)
        //        DapperPlusManager.Entity<ExpandoObject>().Table($"app.{tableName}");

        //        if (isNewInsert)
        //        {
        //            // 🔹 Bulk Insert (fastest)
        //            dbConnection.BulkInsert(expandoList);
        //        }
        //        else
        //        {
        //            // 🔹 Bulk Merge = Insert if new, Update if exists
        //            dbConnection.BulkMerge(expandoList);
        //        }

        //        // ✅ Handle checkbox group mapping tables
        //        foreach (var kvp in checkboxGroupSelections)
        //        {
        //            string fieldName = kvp.Key;
        //            string sourceTableName = kvp.Value.SourceTableName;
        //            var mappings = kvp.Value.Selections;

        //            string mappingTableName = $"{tableName}_{fieldName}";
        //            string mainTableIdColumn = $"{tableName}ID";
        //            string sourceTableIdColumn = $"{sourceTableName}ID";

        //            foreach (var (instance, ids) in mappings)
        //            {
        //                if (ids == null || ids.Count == 0)
        //                    continue;

        //                object? mainId = null;

        //                if (instance is Dictionary<string, object> dict && dict.ContainsKey("ID"))
        //                    mainId = dict["ID"];
        //                else
        //                {
        //                    var prop = instance.GetType().GetProperty("ID");
        //                    if (prop != null)
        //                        mainId = prop.GetValue(instance);
        //                }

        //                if (mainId == null)
        //                    continue;

        //                // ✅ Delete existing mappings
        //                dbConnection.Execute(
        //                    $"DELETE FROM {mappingTableName} WHERE {mainTableIdColumn} = @MainId",
        //                    new { MainId = mainId });

        //                // ✅ Prepare mapping rows
        //                var mappingRows = ids.Select(sourceId =>
        //                {
        //                    dynamic mapping = new ExpandoObject();
        //                    var d = (IDictionary<string, object>)mapping;
        //                    d[mainTableIdColumn] = mainId;
        //                    d[sourceTableIdColumn] = sourceId;
        //                    return mapping;
        //                }).ToList();

        //                // ✅ Bulk Insert mappings
        //                DapperPlusManager.Entity<ExpandoObject>().Table(mappingTableName);
        //                dbConnection.BulkInsert(mappingRows);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("💥 Bulk operation failed:");
        //        Console.WriteLine(ex.Message);
        //        Console.WriteLine(ex.StackTrace);
        //        throw;
        //    }
        //}
        private Type? GetModelTypeByTableName(string tableName)
        {

            // ✅ Use the actual assembly name where your models are defined
            const string assemblyName = "Entities";

            // ✅ Ensure the assembly is loaded
            var assembly = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name.Equals(assemblyName, StringComparison.OrdinalIgnoreCase))
                ?? Assembly.Load(assemblyName);

            if (assembly == null)
                return null;

            // ✅ Search deeply inside Entities.Models and any sub-namespace (like Entities.Models.Employee)
            var modelType = assembly.GetTypes()
                .FirstOrDefault(t =>
                    t.IsClass &&
                    t.Namespace != null &&
                    t.Namespace.StartsWith("Entities.Models", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(t.Name, tableName, StringComparison.OrdinalIgnoreCase));

            return modelType;

        }
        private static List<ValidationModel>? RunPerRecordValidation(string tableName, object? record)
        {
            string methodName = $"ValidateTable_{tableName}";
            string ruleClassName = $"{tableName}Rule";
            string fullClassName = $"BusinessRule.{tableName}.{ruleClassName},BusinessRule";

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
        private static (byte[] FileBytes, string FileName) GenerateRejectedCsv(DataTable dtValuelist, List<(int RowIndex, List<string> Errors, List<string> ErrorColumns)> failedRows, string strActualFileName, string fileFormat)
        {
            using var ms = new MemoryStream();
            using var writer = new StreamWriter(ms, Encoding.UTF8);

            // 🔹 Write header row
            var headerParts = dtValuelist.Columns.Cast<DataColumn>()
                                   .Select(c => EscapeCsvValue(c.ColumnName))
                                   .ToList();
            headerParts.Add(EscapeCsvValue("Errors"));
            writer.WriteLine(string.Join(",", headerParts));

            // 🔹 Process failed rows
            foreach (var (rowIndex, Errors, ErrorColumns) in failedRows)
            {
                if (rowIndex - 1 >= dtValuelist.Rows.Count)
                    continue;

                var dataRow = dtValuelist.Rows[rowIndex - 1];
                var values = new List<string>();

                // Add all column values
                foreach (DataColumn column in dtValuelist.Columns)
                {
                    string? stringValue = dataRow[column]?.ToString();
                    values.Add(EscapeCsvValue(stringValue));
                }

                // Combine all errors into single "Errors" column
                string errorSummary = string.Join(" , ", Errors.Select(e => e.Trim()));
                values.Add(EscapeCsvValue(errorSummary));

                writer.WriteLine(string.Join(",", values));
            }

            writer.Flush();
            var resultBytes = ms.ToArray();

            // 🔹 Safe file name
            string safeFileName = Regex.Replace(strActualFileName, @"[^\w\-]", "_");
            string fileName = $"{safeFileName}_Rejected.{fileFormat.ToLower()}";

            return (resultBytes, fileName);
        }
        private static string EscapeCsvValue(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return "";

            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
            {
                value = value.Replace("\"", "\"\"");
                return $"\"{value}\"";
            }

            return value;
        }
        private object? MapRowDataToModel(string tableName, Dictionary<string, object> rowData)

        {
            // 1️⃣ Get model Type
            var modelType = GetModelTypeByTableName(tableName + "Model");
            if (modelType == null)
                throw new Exception($"Model not found for table: {tableName}");

            // 2️⃣ Create instance
            var instance = Activator.CreateInstance(modelType);
            if (instance == null)
                throw new Exception($"Unable to create instance for model: {tableName}");

            // 3️⃣ Get model properties
            var props = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // 4️⃣ Loop through the rowData dictionary
            foreach (var kv in rowData)
            {
                var prop = props.FirstOrDefault(p =>
                    string.Equals(p.Name, kv.Key, StringComparison.OrdinalIgnoreCase));

                if (prop != null && prop.CanWrite)
                {
                    try
                    {
                        object? valueToSet = kv.Value;

                        // Handle nulls and type conversions safely
                        if (kv.Value != null && prop.PropertyType != kv.Value.GetType())
                        {
                            var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                            valueToSet = Convert.ChangeType(kv.Value, targetType);
                        }

                        prop.SetValue(instance, valueToSet);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"⚠️ Could not set property '{prop.Name}' — {ex.Message}");
                    }
                }
            }

            return instance;
        }

        private void UploadRejectedFilePath(string SFTPHostName, string SFTPUserName, string SFTPPassword, int ExportFolderLocationType, byte[] rejectedFileBytes, string rejectedFileName)
        {
            if (ExportFolderLocationType == 1)
            {
                SftpClient? sftpClient = null;
                sftpClient = new SftpClient(SFTPHostName, SFTPUserName, SFTPPassword);
                sftpClient.Connect();

                if (sftpClient.IsConnected)
                {
                    string remoteDirectory = "/header1/RejectedFile";
                    string remotePath = $"{remoteDirectory}/{rejectedFileName}";

                    // Ensure directory exists
                    if (!sftpClient.Exists(remoteDirectory))
                    {
                        sftpClient.CreateDirectory(remoteDirectory);
                        Console.WriteLine($"📁 Created directory: {remoteDirectory}");
                    }

                    using (var ms = new MemoryStream(rejectedFileBytes))
                    {
                        sftpClient.UploadFile(ms, remotePath, true);
                        Console.WriteLine($"✅ File uploaded to SFTP: {remotePath}");
                    }
                }
            }
            else
            {
                File.WriteAllBytes(System.IO.Path.Combine("C:\\header\\RejectedFile", rejectedFileName), rejectedFileBytes);
            }
        }

        #region Dhruv Correct Code For RejectedFile
        //public (byte[] FileBytes, string FileName) GenerateRejectedFile(
        //DataTable dtValuelist,
        //List<(int RowIndex, List<string> Errors)> failedRows,
        //string originalFileName,
        //string format )  // "csv", "xlsx", "xls"
        //{
        //    //string fileExtension = format.ToLower() switch
        //    //{
        //    //    "csv" => ".csv",
        //    //    "xlsx" => ".xlsx",
        //    //    "xls" => ".xls",
        //    //    _ => ".xlsx"
        //    //};

        //    string rejectedFileName = System.IO.Path.GetFileNameWithoutExtension(originalFileName) + "_Rejected" + format;

        //    // Create a new DataTable for rejected data
        //    DataTable rejectedTable = dtValuelist.Clone(); // same columns as original
        //    rejectedTable.Columns.Add("RowIndex", typeof(int));
        //    rejectedTable.Columns.Add("Errors", typeof(string));

        //    foreach (var (rowIndex, errors) in failedRows)
        //    {
        //        if (rowIndex - 1 < dtValuelist.Rows.Count)
        //        {
        //            var originalRow = dtValuelist.Rows[rowIndex - 1]; // 0-based
        //            var newRow = rejectedTable.NewRow();

        //            for (int i = 0; i < dtValuelist.Columns.Count; i++)
        //            {
        //                newRow[i] = originalRow[i];
        //            }

        //            newRow["RowIndex"] = rowIndex;
        //            //newRow["Errors"] = string.Join("; ", errors);

        //            rejectedTable.Rows.Add(newRow);
        //        }
        //    }

        //    using (var ms = new MemoryStream())
        //    {
        //        switch (format.ToLower())
        //        {
        //            case ".csv":
        //                using (StreamWriter writer = new StreamWriter(ms, Encoding.UTF8, leaveOpen: true))
        //                {
        //                    // Write headers
        //                    var columnNames = rejectedTable.Columns.Cast<DataColumn>()
        //                                        .Select(col => $"\"{col.ColumnName}\"");
        //                    writer.WriteLine(string.Join(",", columnNames));

        //                    // Write rows
        //                    foreach (DataRow row in rejectedTable.Rows)
        //                    {
        //                        var fields = rejectedTable.Columns.Cast<DataColumn>()
        //                                        .Select(col => $"\"{row[col]?.ToString()?.Replace("\"", "\"\"")}\"");
        //                        writer.WriteLine(string.Join(",", fields));
        //                    }
        //                }
        //                break;

        //            case ".xlsx":
        //                using (var workbook = new ClosedXML.Excel.XLWorkbook())
        //                {
        //                    var worksheet = workbook.Worksheets.Add("Rejected Rows");
        //                    worksheet.Cell(1, 1).InsertTable(rejectedTable);
        //                    workbook.SaveAs(ms);
        //                }
        //                break;

        //            case ".xls":
        //                throw new NotSupportedException("XLS format not supported in this method. Use XLSX instead.");
        //        }

        //        ms.Position = 0;
        //        return (ms.ToArray(), rejectedFileName);
        //    }
        //}
        #endregion

        private static Dictionary<string, Dictionary<string, object>> BuildDropdownLookups(DataTable dtTemp, HashSet<string> dropdownTypes, string strConnection)
        {
            var lookups = new Dictionary<string, Dictionary<string, object>>(StringComparer.OrdinalIgnoreCase);
            using var connection = new SqlConnection(strConnection);
            connection.Open();

            foreach (DataRow row in dtTemp.Rows)
            {

                var tableCache = new Dictionary<string, List<dynamic>>(StringComparer.OrdinalIgnoreCase);

                string fieldType = row["FieldType"]?.ToString() ?? "";
                if (!dropdownTypes.Contains(fieldType)) continue;

                string fieldName = row["FieldName"]?.ToString() ?? "";
                string sourceTable = row["SourceTableName"]?.ToString() ?? "";
                string sourceTextField = row["SourceTextFieldName"]?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(sourceTable) || string.IsNullOrWhiteSpace(sourceTextField)) continue;

                if (!tableCache.TryGetValue(sourceTable, out var records))
                {
                    string sql = $"SELECT Id, [{sourceTextField}] AS Name FROM [{sourceTable}]";
                    records = connection.Query(sql).ToList();
                    tableCache[sourceTable] = records;
                }

                lookups[fieldName] = records
                    .Where(r => !string.IsNullOrWhiteSpace((string?)r.Name))
                    .GroupBy(r => ((string?)r.Name)!.Trim().ToLower())
                    .ToDictionary(g => g.Key, g => (object)g.First().Id, StringComparer.OrdinalIgnoreCase);
            }

            return lookups;
        }
        private FieldParseResult ParseFieldValue(
           string fileFieldName,
           string fieldType,
           string? rawString,
           string fieldName,
           int fieldTypeId,
           int length = 0,
           int precision = 0,
           int scale = 0,
           decimal? minValue = null,
           decimal? maxValue = null,
           bool rangeSlider = false)
        {
            var result = new FieldParseResult();

            if (string.IsNullOrWhiteSpace(rawString))
            {
                result.Value = DBNull.Value;
                result.IsValid = false;
                result.Errors.Add($"'{fieldName}' is empty.");
                result.ErrorColumns.Add(fieldName);
                return result;
            }
            if (!Enum.TryParse<FieldTypeEnum>(fieldType, true, out var FieldTypeId))
            {
                result.Value = DBNull.Value;
                //result.IsValid = false;
                //result.Errors.Add($"Invalid field type: '{fieldType}'.");
                //result.ErrorColumns.Add(fieldName);
                return result;
            }
            try
            {
                switch (FieldTypeId)
                {
                    // ======= STRING TYPES =======
                    case FieldTypeEnum.Nvarchar:
                    case FieldTypeEnum.Varchar:
                        //if (length > 0 && rawString.Length > length)
                        //{
                        //    result.Errors.Add($"'{fileFieldName}' exceeds max length {length}. Value: {rawString}");
                        //    result.ErrorColumns.Add(fileFieldName);
                        //    rawString = rawString.Substring(0, length);
                        //    result.IsValid = false;
                        //}
                        result.Value = rawString;
                        break;

                    // ======= SMALLINT =======
                    case FieldTypeEnum.Smallint:
                        if (short.TryParse(rawString, out var s))
                            result.Value = s;
                        else
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid SMALLINT value: {rawString}");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                        }
                        break;

                    // ======= INT =======
                    case FieldTypeEnum.Int:
                        if (int.TryParse(rawString, out var i))
                            result.Value = i;
                        else
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid INT value: {rawString}");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                        }
                        break;

                    // ======= RATING =======
                    case FieldTypeEnum.Rating:
                        if (int.TryParse(rawString, out var rating) && rating >= 0 && rating <= 5)
                            result.Value = rating;
                        else
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid rating (must be 0–5). Value: {rawString}");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                        }
                        break;

                    // ======= BIGINT =======
                    case FieldTypeEnum.Bigint:
                        if (long.TryParse(rawString, out var l))
                            result.Value = l;
                        else
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid BIGINT value: {rawString}");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                        }
                        break;

                    // ======= DECIMAL/NUMERIC =======
                    case FieldTypeEnum.Decimal:
                    case FieldTypeEnum.Numeric:
                        if (!decimal.TryParse(rawString, out var d))
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid DECIMAL/NUMERIC value: {rawString}");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                            break;
                        }

                        var parts = rawString.Replace("-", "").Split('.');
                        int before = parts[0].TrimStart('0').Length;
                        int after = (parts.Length > 1) ? parts[1].Length : 0;

                        if ((precision > 0 && (before + after > precision)) ||
                            (scale > 0 && after > scale))
                        {
                            result.Errors.Add($"'{fileFieldName}' exceeds DECIMAL({precision},{scale}). Value: {rawString}");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                        }
                        result.Value = d;
                        break;

                    // ======= FLOAT =======
                    case FieldTypeEnum.Float:
                        if (double.TryParse(rawString, out var f))
                            result.Value = f;
                        else
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid FLOAT value: {rawString}");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                        }
                        break;

                    // ======= SLIDER =======
                    case FieldTypeEnum.Slider:
                        if (rangeSlider)
                        {
                            var parts1 = rawString.Split(',');
                            if (parts1.Length != 2 ||
                                !double.TryParse(parts1[0], out var startVal) ||
                                !double.TryParse(parts1[1], out var endVal))
                            {
                                result.Errors.Add($"'{fileFieldName}' invalid range (expected 'min,max'). Value: {rawString}");
                                result.ErrorColumns.Add(fileFieldName);
                                result.IsValid = false;
                                break;
                            }

                            if (minValue != null && (startVal < (double)minValue || endVal < (double)minValue))
                            {
                                result.Errors.Add($"'{fileFieldName}' range values below minimum {minValue}. Value: {rawString}");
                                result.ErrorColumns.Add(fileFieldName);
                                result.IsValid = false;
                            }

                            if (maxValue != null && (startVal > (double)maxValue || endVal > (double)maxValue))
                            {
                                result.Errors.Add($"'{fileFieldName}' range values above maximum {maxValue}. Value: {rawString}");
                                result.ErrorColumns.Add(fileFieldName);
                                result.IsValid = false;
                            }

                            if (startVal > endVal)
                            {
                                result.Errors.Add($"'{fileFieldName}' range start {startVal} > end {endVal}");
                                result.ErrorColumns.Add(fileFieldName);
                                result.IsValid = false;
                            }

                            result.Value = $"{startVal},{endVal}";
                        }
                        else
                        {
                            if (!double.TryParse(rawString, out var singleVal))
                            {
                                result.Errors.Add($"'{fileFieldName}' invalid FLOAT value: {rawString}");
                                result.ErrorColumns.Add(fileFieldName);
                                result.IsValid = false;
                                break;
                            }

                            if (minValue != null && singleVal < (double)minValue)
                            {
                                result.Errors.Add($"'{fileFieldName}' below minimum {minValue}. Value: {rawString}");
                                result.ErrorColumns.Add(fileFieldName);
                                result.IsValid = false;
                            }

                            if (maxValue != null && singleVal > (double)maxValue)
                            {
                                result.Errors.Add($"'{fileFieldName}' exceeds maximum {maxValue}. Value: {rawString}");
                                result.ErrorColumns.Add(fileFieldName);
                                result.IsValid = false;
                            }

                            result.Value = singleVal;
                        }
                        break;

                    // ======= DATE =======
                    case FieldTypeEnum.Date:
                        if (!DateTime.TryParse(rawString, out var dateVal))
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid DATE value: {rawString}");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                            break;
                        }

                        DateTime sqlMinDate = new DateTime(1753, 1, 1);
                        if (dateVal < sqlMinDate)
                        {
                            result.Errors.Add($"'{fileFieldName}' DATE earlier than SQL minimum {sqlMinDate:yyyy-MM-dd}");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                        }

                        result.Value = dateVal.Date;
                        break;

                    // ======= DATETIME =======
                    case FieldTypeEnum.Datetime:
                        if (DateTime.TryParse(rawString, out DateTime dt))
                            result.Value = dt;
                        else
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid DATETIME value: {rawString}");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                        }
                        break;

                    // ======= TIMEDURATION =======
                    case FieldTypeEnum.Timeduration:
                        if (TimeSpan.TryParse(rawString, out var ts))
                            result.Value = ts;
                        else if (DateTime.TryParse(rawString, out var dt1))
                            result.Value = dt1.TimeOfDay;
                        else if (double.TryParse(rawString, out var oa))
                            result.Value = TimeSpan.FromDays(oa);
                        else
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid TIME/TIMEDURATION value: {rawString}");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                        }
                        break;

                    // ======= TINYINT =======
                    case FieldTypeEnum.Tinyint:
                        if (byte.TryParse(rawString, out var b))
                            result.Value = b;
                        else if (int.TryParse(rawString, out var it))
                        {
                            if (it < 0 || it > 255)
                            {
                                result.Errors.Add($"'{fileFieldName}' value {rawString} out of range for TINYINT (0–255)");
                                result.ErrorColumns.Add(fileFieldName);
                                result.IsValid = false;
                            }
                            else
                                result.Value = (byte)it;
                        }
                        else
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid TINYINT value: {rawString}");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                        }
                        break;

                    // ======= BIT =======
                    case FieldTypeEnum.Bit:
                        if (rawString.Equals("1") || rawString.Equals("true", StringComparison.OrdinalIgnoreCase))
                            result.Value = true;
                        else if (rawString.Equals("0") || rawString.Equals("false", StringComparison.OrdinalIgnoreCase))
                            result.Value = false;
                        else
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid BIT value: {rawString} (expected 0/1/true/false)");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                        }
                        break;

                    // ======= MONEY =======
                    case FieldTypeEnum.Money:
                        if (decimal.TryParse(rawString, out var moneyVal))
                        {
                            if (moneyVal < -922337203685477.5808m || moneyVal > 922337203685477.5807m)
                            {
                                result.Errors.Add($"'{fileFieldName}' value exceeds MONEY range.");
                                result.ErrorColumns.Add(fileFieldName);
                                result.IsValid = false;
                            }
                            result.Value = moneyVal;
                        }
                        else
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid MONEY value: {rawString}");
                            result.ErrorColumns.Add(fileFieldName);
                            result.IsValid = false;
                        }
                        break;

                    // ======= DEFAULT =======
                    default:
                        result.Errors.Add($"Unknown FieldType '{fieldType}' for '{fileFieldName}'.");
                        result.ErrorColumns.Add(fileFieldName);
                        result.IsValid = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Exception parsing '{fileFieldName}': {ex.Message}");
                result.ErrorColumns.Add(fileFieldName);
                result.IsValid = false;
            }

            return result;
        }


        private void HandleRejectedFile(DataTable dtValuelist, List<(int RowIndex, List<string> Errors, List<string> ErrorColumns)> failedRows, string fileName,
         string extension, byte[] existingFileBytes, string strConnection, DataTable dtHeaderData, object integrationID)
        {
            string fileFormat = extension.ToLower();
            var result = fileFormat == ".csv"
                ? GenerateRejectedCsv(dtValuelist, failedRows, fileName, fileFormat)
                : GenerateRejectedFile(dtValuelist, failedRows, existingFileBytes, fileName, fileFormat);

            IntegrationTask.SaveIntegrationTaskStatuswithFailure(
                strConnection,
                Convert.ToString(integrationID),
                DateTime.Now.Date,
                true,
                false,
                1,
                dtHeaderData.Rows[0]["IncrementsTime"] != DBNull.Value ? Convert.ToInt32(dtHeaderData.Rows[0]["IncrementsTime"]) : 0,
                Convert.ToInt32(dtHeaderData.Rows[0]["DirectionType"]),
                Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]),
                true
            );

            UploadRejectedFilePath(
                Convert.ToString(dtHeaderData.Rows[0]["SFTPHostName"]),
                Convert.ToString(dtHeaderData.Rows[0]["SFTPUserName"]),
                Convert.ToString(dtHeaderData.Rows[0]["SFTPPassword"]),
                Convert.ToInt32(dtHeaderData.Rows[0]["ExportFolderLocationType"]),
                result.FileBytes,
                result.FileName
            );
        }

        public class FieldParseResult
        {
            public object? Value { get; set; } = DBNull.Value;
            public bool IsValid { get; set; } = true;
            public List<string> Errors { get; set; } = new();
            public List<string> ErrorColumns { get; set; } = new();
        }

        private static string GetConnectionString()
        {
            var configuration = new ConfigurationBuilder()
                 .SetBasePath(Directory.GetCurrentDirectory())
                 .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                 .Build();

            var serviceProvider = new ServiceCollection()
                .AddSingleton<IConfiguration>(configuration) // <-- Pass already-built config
                .BuildServiceProvider();

            var config = serviceProvider.GetRequiredService<IConfiguration>();


            // Step 2: Get connection string from appsettings.json
            string connectionString = config.GetConnectionString("connection")!;
            return connectionString;
        }
        //private object? ParseFieldValue(string fieldType, string? rawString, string fieldName, int length)
        //{
        //    if (string.IsNullOrWhiteSpace(rawString)) return DBNull.Value;

        //    switch (fieldType.ToLower())
        //    {
        //        case "nvarchar":
        //        case "varchar":
        //            return rawString.Length > length ? rawString.Substring(0, length) : rawString;

        //        case "int":
        //            return int.TryParse(rawString, out var i) ? i : DBNull.Value;

        //        case "bigint":
        //            return long.TryParse(rawString, out var l) ? l : DBNull.Value;

        //        case "decimal":
        //        case "numeric":
        //            return decimal.TryParse(rawString, out var d) ? d : DBNull.Value;

        //        case "datetime":
        //        case "date":
        //            return DateTime.TryParse(rawString, out var dt) ? dt : DBNull.Value;

        //        case "bit":
        //            if (rawString.Equals("1") || rawString.Equals("true", StringComparison.OrdinalIgnoreCase)) return true;
        //            if (rawString.Equals("0") || rawString.Equals("false", StringComparison.OrdinalIgnoreCase)) return false;
        //            return DBNull.Value;

        //        default:
        //            return rawString;
        //    }
        //}

        #region SaveTemplateData
        //public static void SaveTemplateData(string strConnection, bool isRecordExist, string TemplateTableName, string strUpdateSql, int ID, string strInsertTemplateTableSql, string strSelectTempSql)
        //{
        //    Int32 intUserID = 0;
        //    using (var conn = new SqlConnection(strConnection))
        //    {
        //        using (var command = new SqlCommand("", conn))
        //        {
        //            conn.Open();
        //            SqlCommand sqlcmd = new SqlCommand("select case when exists (select UserID from [User] where UserName = 'Admin') then (select UserID from [User] where UserName = 'Admin') else (select top 1 UserID from[User]) end", conn);

        //            sqlcmd.CommandType = CommandType.Text;
        //            intUserID = (Int32)sqlcmd.ExecuteScalar();
        //            StringBuilder strFinalSql = new StringBuilder();

        //            if (isRecordExist)
        //            {
        //                strFinalSql.AppendLine("UPDATE " + TemplateTableName + " SET " + strUpdateSql.ToString().Trim().TrimEnd(',').Trim() + " WHERE ID = @ID ");
        //                command.Parameters.Add(new SqlParameter("@ID", ID));
        //            }
        //            else
        //            {
        //                strFinalSql.AppendLine("INSERT INTO " + TemplateTableName + " ( " + strInsertTemplateTableSql.ToString().Trim().TrimEnd(',').Trim() + " ) VALUES( " + strSelectTempSql.ToString().Trim().TrimEnd(',').Trim() + ")");
        //            }
        //            command.CommandTimeout = 0;
        //            command.Parameters.Add(new SqlParameter("@UserID", intUserID));
        //            command.CommandText = Convert.ToString(strFinalSql);
        //            command.ExecuteNonQuery();
        //        }
        //        conn.Close();
        //    }


        //}
        #endregion

        #region InsertIntegrationLog 
        //public static void InsertIntegrationLog(string strConnection, int IntegrationHeaderID, string LogMessage, string LogData)
        //{

        //    using (var connection = new SqlConnection(strConnection))

        //    {
        //        var query = "INSERT INTO IntegrationImportLog (IntegrationHeaderID,LogMessage,LogData,LogDate) " +
        //                             "values(@IntegrationHeaderID,@LogMessage,@LogData,GETDATE())";

        //        var parameters = new DynamicParameters();
        //        parameters.Add("@IntegrationHeaderID", IntegrationHeaderID);
        //        parameters.Add("@LogMessage", LogMessage);
        //        parameters.Add("@LogData", LogData);

        //        connection.ExecuteAsync(query, parameters);

        //    }
        //    //using (var conn = new SqlConnection(strConnection))
        //    //{
        //    //    using (var command = new SqlCommand("", conn))
        //    //    {
        //    //        conn.Open();
        //    //        string strQuery = "INSERT INTO IntegrationImportLog (IntegrationHeaderID,LogMessage,LogData,LogDate) " +
        //    //                          "values(@IntegrationHeaderID,@LogMessage,@LogData,GETDATE())";

        //    //        command.CommandTimeout = 0;
        //    //        command.CommandText = Convert.ToString(strQuery);
        //    //        command.Parameters.Add(new SqlParameter("@IntegrationHeaderID", IntegrationHeaderID));
        //    //        command.Parameters.Add(new SqlParameter("@LogMessage", LogMessage));
        //    //        command.Parameters.Add(new SqlParameter("@LogData", LogData));
        //    //        command.ExecuteNonQuery();
        //    //    }
        //    //    conn.Close();
        //    //}
        //}
        #endregion

        private static SchedulerOptions MapToSchedulerOptions(TaskConfig config, string startinpath, string exePath, string arguments)
        {
            // Parse DaysOfWeek string to enum flags if TriggerType is Weekly
            var daysOfWeek = DaysOfTheWeek.Monday; // Default
            if (config.TriggerType == TaskTriggerType.Weekly && !string.IsNullOrWhiteSpace(config.DaysOfWeek))
            {
                daysOfWeek = ParseDaysOfWeek(config.DaysOfWeek);
            }

            return new SchedulerOptions
            {
                TaskName = config.TaskName,
                TaskDescription = config.TaskDescription,
                ExecutablePath = exePath,
                WorkingDirectory = startinpath,
                Arguments = arguments,
                TriggerType = config.TriggerType,
                StartTime = DateTime.Today.AddHours(config.StartHour).AddMinutes(config.StartMinute),

                RepeatEveryXDays = config.RepeatEveryXDays,
                RepeatEveryXWeeks = config.RepeatEveryXWeeks,
                DaysOfWeek = daysOfWeek,

                RepetitionInterval = TimeSpan.FromMinutes(config.RepetitionIntervalMinutes),
                RepetitionDuration = TimeSpan.FromHours(config.RepetitionDurationHours),

                RunWithHighestPrivileges = config.RunWithHighestPrivileges,
                RunWhetherUserLoggedIn = config.RunWhetherUserLoggedIn,
                Username = config.Username,
                Password = config.Password
            };
        }

        private static DaysOfTheWeek ParseDaysOfWeek(string days)
        {
            DaysOfTheWeek result = 0;
            var dayStrings = days.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var dayStr in dayStrings)
            {
                if (Enum.TryParse<DaysOfTheWeek>(dayStr.Trim(), true, out var day))
                {
                    result |= day;
                }
                else
                {
                    Console.WriteLine($"Warning: Invalid day of week in config: '{dayStr}'");
                }
            }

            return result;
        }

        private static async Task InvokeStaticRun(string className)
        {
            var type = Type.GetType(className);
            if (type == null)
            {
                Console.WriteLine($"Class not found: {className}");
                return;
            }

            // Try async RunAsync method
            var runAsync = type.GetMethod("RunAsync", BindingFlags.Static | BindingFlags.Public);
            if (runAsync != null)
            {
                var task = (Task)runAsync.Invoke(null, new object[] { new string[0] });
                await task;
                return;
            }

            // Try sync Run method
            var run = type.GetMethod("Run", BindingFlags.Static | BindingFlags.Public);
            if (run != null)
            {
                run.Invoke(null, new object[] { new string[0] });
                return;
            }

            Console.WriteLine($"No Run or RunAsync method found in {className}");
        }

        private static void SetupLogging()
        {
            string basePath = AppContext.BaseDirectory;
            string logPath = Path.Combine(basePath, "logs");
            Directory.CreateDirectory(logPath);

            string logFile = Path.Combine(
                logPath,
                $"app_{DateTime.Now:yyyyMMdd_HHmmss}.log"
            );

            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.File(logFile, shared: true)
                .CreateLogger();
        }
    }

}

