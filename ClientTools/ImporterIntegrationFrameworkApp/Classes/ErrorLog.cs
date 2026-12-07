using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Entities.Enums;
using Microsoft.Data.SqlClient;
using Renci.SshNet;
using SqlCommand = System.Data.SqlClient.SqlCommand;
using SqlConnection = System.Data.SqlClient.SqlConnection;
using SqlParameter = System.Data.SqlClient.SqlParameter;


namespace ImporterIntegrationFrameworkApp.Classes
{
    public class ErrorLog
    {
        public virtual string Input { get; set; }
        public virtual string Validations { get; set; }
        public virtual string Errors { get; set; }

        public static void ErrorCollation(List<ErrorLog> errors, string input = "", string validations = "", string error = "")
        {
            var _error = new ErrorLog();
            _error.Input = input;
            _error.Validations = validations;
            _error.Errors = error;
            errors.Add(_error);
        }

        public static void CreateCsvLogFile(string strConnection, int integrationHeaderID, string integrationName, IntegrationType integrationType, int customerId, int userId, List<ErrorLog> errors)
        {
            try
            {
                // Filename for the CSV file
                var filename = $"Error_{integrationName}_{Guid.NewGuid()}_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (integrationType != IntegrationType.File)
                {
                    filename = $"{filename}.csv";

                    // Build CSV content
                    var sb = new StringBuilder();

                    // Add headers
                    sb.AppendLine("Input,Validations,Errors");

                    // Add rows
                    foreach (var error in errors)
                    {
                        var input = error.Input?.Replace(",", " ") ?? "";
                        var validations = error.Validations?.Replace(",", " ") ?? "";
                        var errorText = error.Errors?.Replace(",", " ") ?? "";

                        sb.AppendLine($"{input},{validations},{errorText}");
                    }

                    // Save to memory or file
                    File.WriteAllText(filename, sb.ToString(), Encoding.UTF8);
                }
                else
                {
                    filename = $"{filename}.txt";

                    // Build text content
                    var content = string.Join(Environment.NewLine, errors.Select(error =>
                    {
                        var validations = !string.IsNullOrEmpty(error.Validations) ? $"Validation: {error.Validations}" : "";
                        var errorText = !string.IsNullOrEmpty(error.Errors) ? $"Error: {error.Errors}" : "";

                        return (validations != "" && errorText != "") ? validations + ", " + errorText : validations + errorText;
                    }));

                    File.WriteAllText(filename, content, Encoding.UTF8);
                }

                // ✅ Read the file bytes for database storage
                byte[] fileContent = File.ReadAllBytes(filename);

                // ✅ UNCOMMENT AND CALL - Save to database
                CreateIntegrationLog(strConnection, integrationHeaderID, integrationType, ResultStatus.Failed, customerId, userId, fileContent, filename);

                Console.WriteLine($"✓ Error log file created: {filename}");
                Console.WriteLine($"✓ Error log saved to database with {errors.Count} error(s)");

            }
            catch (Exception ex)
            {
                ExceptionWriter.WriteLogEntry($"Exception for customer ID {customerId} {DateTime.Now}: {ex.Message}");
            }
        }

        private static readonly Dictionary<int, string> _integrationCsvFiles = new Dictionary<int, string>();
        private static readonly object _csvLock = new object();

        public static void SaveRejectedJsonToCSV(string jsonData, string errorMessage, int headerID)
        {
            try
            {
                string folderPath = @"C:\RejectedJsonResponses";
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string filePath;
                bool fileExists;

                lock (_csvLock)
                {
                    // Create unique file for each integration run
                    if (!_integrationCsvFiles.ContainsKey(headerID))
                    {
                        string filename = $"RejectedJson_HeaderID_{headerID}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                        _integrationCsvFiles[headerID] = Path.Combine(folderPath, filename);
                    }

                    filePath = _integrationCsvFiles[headerID];
                    fileExists = File.Exists(filePath);
                }

                using (StreamWriter sw = new StreamWriter(filePath, true, Encoding.UTF8))
                {
                    if (!fileExists)
                    {
                        sw.WriteLine("Timestamp,HeaderID,JsonData,ErrorMessage");
                    }

                    string escapedJson = jsonData?.Replace("\"", "\"\"").Replace("\r", "").Replace("\n", " ") ?? "";
                    string escapedError = errorMessage?.Replace("\"", "\"\"").Replace("\r", "").Replace("\n", " ") ?? "";
                    sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss},\"{headerID}\",\"{escapedJson}\",\"{escapedError}\"");
                }
            }
            catch (Exception ex)
            {
                ExceptionWriter.WriteLogEntry($"Failed to save rejected JSON to CSV: {ex.Message}");
            }
        }

        public static void ClearIntegrationCsvCache(int headerID)
        {
            lock (_csvLock)
            {
                _integrationCsvFiles.Remove(headerID);
            }
        }


        /* public static void SaveRejectedJsonToCSV(List<RejectionRecord> rejectedRecords, int headerID)
         {
             try
             {
                 if (!rejectedRecords.Any())
                 {
                     Console.WriteLine("No rejected records to save");
                     return;
                 }

                 string folderPath = @"C:\RejectedJsonResponses";
                 if (!Directory.Exists(folderPath))
                 {
                     Directory.CreateDirectory(folderPath);
                 }

                 // ✅ One file per integration run with timestamp
                 string filename = $"RejectedJson_Batch_{headerID}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                 string filePath = Path.Combine(folderPath, filename);

                 using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8))
                 {
                     // Write header
                     sw.WriteLine("Timestamp,HeaderID,RecordNumber,TableName,RecordType,DetailItemNumber,JsonData,ValidationErrors");

                     // Write all rejected records
                     foreach (var record in rejectedRecords)
                     {
                         string escapedJson = record.OriginalData?.Replace("\"", "\"\"").Replace("\r", "").Replace("\n", " ") ?? "";

                         StringBuilder validationErrorsText = new StringBuilder();
                         foreach (var error in record.ValidationErrors)
                         {
                             validationErrorsText.Append($"[{error.FieldName}: {error.FailMessage}] ");
                         }
                         string escapedErrors = validationErrorsText.ToString().Replace("\"", "\"\"");

                         sw.WriteLine($"\"{record.RejectedDate:yyyy-MM-dd HH:mm:ss}\",\"{headerID}\",\"{record.RecordNumber}\",\"{record.TableName}\",\"{record.RecordType}\",\"{record.DetailItemNumber}\",\"{escapedJson}\",\"{escapedErrors}\"");
                     }
                 }

                 Console.WriteLine($"✓ Batch rejected JSON saved to: {filePath}");
                 Console.WriteLine($"✓ Total rejected records: {rejectedRecords.Count}");
             }
             catch (Exception ex)
             {
                 ExceptionWriter.WriteLogEntry($"Failed to save rejected JSON batch to CSV: {ex.Message}");
             }
         }*/

        private static void CreateIntegrationLog(string strConnection, int integrationHeaderID, IntegrationType integrationType, ResultStatus resultStatus, int customerId, int userId, byte[] fileContent = null, string fileName = "")
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            using (var conn = new SqlConnection(strConnection))
            {
                using (var command = new SqlCommand("", conn))
                {
                    conn.Open();
                    string strQuery = $"INSERT INTO [{AdminSchema}].RESTPullIntegrationImportLog (ID, IntegrationConfigurationID, IntegrationType, ResultStatus, Errors, FileName, CreatedBy, CreatedDate) " +
                                      "values(NEWID(), @IntegrationConfigurationID, @IntegrationType, @ResultStatus, @Errors, @FileName, @userId, @CreatedDate)";

                    command.CommandTimeout = 0;
                    command.CommandText = strQuery;
                    command.Parameters.Add(new SqlParameter("@IntegrationConfigurationID", integrationHeaderID));
                    command.Parameters.Add(new SqlParameter("@IntegrationType", (int)integrationType));
                    command.Parameters.Add(new SqlParameter("@ResultStatus", resultStatus.ToString())); // ✅ Fixed parameter name
                    command.Parameters.Add(new SqlParameter("@FileName", fileName));

                    if (fileContent == null)
                    {
                        command.Parameters.Add(new SqlParameter("@Errors", SqlDbType.VarBinary) { Value = DBNull.Value });
                    }
                    else
                    {
                        command.Parameters.Add(new SqlParameter("@Errors", SqlDbType.VarBinary) { Value = fileContent });
                    }

                    command.Parameters.Add(new SqlParameter("@userId", userId));
                    command.Parameters.Add(new SqlParameter("@CreatedDate", DateTime.UtcNow));
                    command.ExecuteNonQuery();

                    Console.WriteLine($"✓ Integration log saved to database");
                }
                conn.Close();
            }
        }
    }
}













//Old Dhruv Code 

























//using System.Data;
//using Microsoft.Data.SqlClient;
//using System.Text;
//using Telerik.Windows.Documents.Spreadsheet.Model;
//using Dapper;
//namespace ImporterIntegrationFrameworkApp.Classes
//{
//    public class ErrorLog
//    {
//        public virtual string Input { get; set; }
//        public virtual string Validations { get; set; }
//        public virtual string Errors { get; set; }

//        public static void ErrorCollation(List<ErrorLog> errors, string input = "", string validations = "", string error = "")
//        {
//            var _error = new ErrorLog();
//            _error.Input = input;
//            _error.Validations = validations;
//            _error.Errors = error;
//            errors.Add(_error);
//        }

//        public static void CreateCsvLogFile(string strConnection, int integrationHeaderID, string integrationName, IntegrationType integrationType, int customerId, int userId, List<ErrorLog> errors)
//        {
//            //SpreadsheetInfo.SetLicense("E65H-50T5-L0E9-SNYJ");

//            if (errors.Count <= 0)
//            {
//                CreateIntegrationLog(strConnection, integrationHeaderID, integrationType, ResultStatus.Success, customerId, userId);
//                return;
//            }

//            try
//            {
//                // Filename for the CSV file
//                var filename = $"Error_{integrationName}_{Guid.NewGuid()}_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}";

//                using (var memoryStream = new MemoryStream())
//                {
//                    if (integrationType != IntegrationType.File)
//                    {
//                        Workbook workbook = new Workbook();

//                        // Add a new worksheet
//                        Worksheet worksheet = workbook.Worksheets.Add();
//                        worksheet.Name = "Sheet1";

//                        // Add headers (first row).
//                        //worksheet.Cells[0, 0].Value = nameof(ErrorLog.Input);
//                        //worksheet.Cells[0, 1].Value = nameof(ErrorLog.Validations);
//                        //worksheet.Cells[0, 2].Value = nameof(ErrorLog.Errors);
//                        worksheet.Cells[0, 0].SetValue(nameof(ErrorLog.Input));
//                        worksheet.Cells[0, 1].SetValue(nameof(ErrorLog.Validations));
//                        worksheet.Cells[0, 2].SetValue(nameof(ErrorLog.Errors));
//                        //// Add data to worksheet without explicit loop.
//                        //var data = errors
//                        //    .Select(p => new object[] { p.Input, p.Validations })
//                        //    .ToArray();

//                        //worksheet.Cells[1, 0].Insert(data);

//                        // Add data to worksheet by setting values in a loop.
//                        for (int i = 0; i < errors.Count; i++)
//                        {
//                            worksheet.Cells[i + 1, 0].SetValue(errors[i].Input);
//                            worksheet.Cells[i + 1, 1].SetValue(errors[i].Validations);
//                            worksheet.Cells[i + 1, 2].SetValue(errors[i].Errors);
//                        }

//                        filename = $"{filename}.csv";
//                        //workbook.SaveCsv(memoryStream, ',');
//                    }
//                    else
//                    {
//                        filename = $"{filename}.txt";
//                        //string content = string.Join(Environment.NewLine, errors.Select(error => $"Validation: {error.Validations} ,Error: {error.Errors}"));
//                        var content = string.Join(Environment.NewLine, errors.Select(error =>
//                        {
//                            var validations = error.Validations != null && error.Validations.Any() ? "Validation: " + string.Join(", ", error.Validations) : "";
//                            var errorsText = error.Errors != null && error.Errors.Any() ? "Error: " + string.Join(", ", error.Errors) : "";

//                            return (validations != "" && errorsText != "") ? validations + ", " + errorsText : validations + errorsText;
//                        }));

//                        byte[] byteArray = Encoding.UTF8.GetBytes(content);
//                        memoryStream.Write(byteArray, 0, byteArray.Length);
//                        memoryStream.Position = 0; // Reset the stream position to the beginning
//                        // Example: Save the MemoryStream content to a file (optional)
//                        //using (FileStream fileStream = new FileStream(filename, FileMode.Create, FileAccess.Write))
//                        //{
//                        //    memoryStream.CopyTo(fileStream);
//                        //}
//                    }




//                    // If you just need the MemoryStream content:
//                    byte[] csvContent = memoryStream.ToArray();

//                    CreateIntegrationLog(strConnection, integrationHeaderID, integrationType, ResultStatus.Failed, customerId, userId, csvContent, filename);
//                }

//            }
//            catch (Exception ex)
//            {
//                ExceptionWriter.WriteLogEntry("Exception for customer ID " + customerId + " " + DateTime.Now.ToString() + "Error:" + ex.Message);
//            }
//        }

//        private static void CreateIntegrationLog(string strConnection, int integrationHeaderID, IntegrationType integrationType, ResultStatus resultStatus, int customerId, int userId, byte[] fileContent = null, string fileName = "")
//        {
//            //using (var conn = new SqlConnection(strConnection))
//            //{
//            //    using (var command = new SqlCommand("", conn))
//            //    {
//            //        conn.Open();
//            //        string strQuery = "INSERT INTO IntegrationLog (ID, IntegrationConfigurationID, IntegrationType, ResultStatus, Errors, FileName, CreatedBy, CreatedDate) " +
//            //                          "values(NewID(), @IntegrationConfigurationID, @IntegrationType, @ResultStatus, @Errors, @FileName, @userId, @CreatedDate)";

//            //        command.CommandTimeout = 0;
//            //        command.CommandText = Convert.ToString(strQuery);
//            //        command.Parameters.Add(new SqlParameter("@IntegrationConfigurationID", integrationHeaderID));
//            //        command.Parameters.Add(new SqlParameter("@IntegrationType", (int)integrationType));
//            //        command.Parameters.Add(new SqlParameter("@resultStatus", resultStatus.ToString()));
//            //        command.Parameters.Add(new SqlParameter("@FileName", fileName.ToString()));
//            //        if (fileContent == null)
//            //        {
//            //            command.Parameters.Add(new SqlParameter("@Errors", SqlDbType.VarBinary) { Value = DBNull.Value });
//            //        }
//            //        else
//            //        {
//            //            command.Parameters.Add(new SqlParameter("@Errors", SqlDbType.VarBinary) { Value = fileContent });
//            //        }

//            //        command.Parameters.Add(new SqlParameter("@userId", userId));
//            //        command.Parameters.Add(new SqlParameter("@CreatedDate", DateTime.UtcNow));
//            //        command.ExecuteNonQuery();
//            //    }
//            //    conn.Close();
//            //}
//            using (var conn = new SqlConnection(strConnection))
//            {
//                conn.Open();

//                var sql = @"
//        INSERT INTO IntegrationLog 
//            (ID, IntegrationConfigurationID, IntegrationType, ResultStatus, Errors, FileName, CreatedBy, CreatedDate)
//        VALUES
//            (NEWID(), @IntegrationConfigurationID, @IntegrationType, @ResultStatus, @Errors, @FileName, @UserId, @CreatedDate)";

//                //var parameters = new
//                //{
//                //    IntegrationConfigurationID = integrationHeaderID,
//                //    IntegrationType = (int)integrationType,
//                //    ResultStatus = resultStatus.ToString(),
//                //    FileName = fileName?.ToString(),
//                //    Errors = fileContent ?? DBNull.Value, // handles null safely
//                //    UserId = userId,
//                //    CreatedDate = DateTime.UtcNow
//                //};

//                var parameters = new DynamicParameters();
//                parameters.Add("@IntegrationConfigurationID", integrationHeaderID);
//                parameters.Add("@IntegrationType", (int)integrationType);
//                parameters.Add("@ResultStatus", resultStatus.ToString());
//                parameters.Add("@FileName", fileName?.ToString());
//                parameters.Add("@UserId", userId);
//                parameters.Add("@CreatedDate", DateTime.UtcNow);

//                // Handle fileContent (varbinary) safely
//                if (fileContent == null)
//                    parameters.Add("@Errors", DBNull.Value, DbType.Binary);
//                else
//                    parameters.Add("@Errors", fileContent, DbType.Binary);

//                // Execute insert
//                conn.Execute(sql, parameters);
//            }

//        }
//    }
//}
