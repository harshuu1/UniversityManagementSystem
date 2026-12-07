
using Dapper;
using Entities.Enums;
using Microsoft.Data.SqlClient;
using System.Data;
//using System.Data.SqlClient;
using System.Text;
namespace ImporterIntegrationFrameworkApp.Classes
{
    public class IntegrationTask
    {

        #region COMMAN fUNCTION
        //public static void InsertIntegrationLog(string strConnection, int IntegrationHeaderID, string LogMessage, string LogData)
        //{
        //    if (!string.IsNullOrWhiteSpace(strConnection))
        //    {
        //        string AdminSchema = DatabaseSchema.admin.ToString();
        //        using (var conn = new SqlConnection(strConnection))
        //        {
        //            conn.Open();

        //            var sql = $@"
        //                         INSERT INTO [{AdminSchema}].IntegrationImportLog 
        //                             (IntegrationHeaderID, LogMessage, LogData, LogDate)
        //                         VALUES 
        //                             (@IntegrationHeaderID, @LogMessage, @LogData, GETDATE())";

        //            var parameters = new
        //            {
        //                IntegrationHeaderID = IntegrationHeaderID,
        //                LogMessage = LogMessage ?? string.Empty,
        //                LogData = LogData ?? string.Empty
        //            };

        //            conn.Execute(sql, parameters);
        //        }

        //    }
        //    throw new ArgumentException("Connection string cannot be null or empty.", nameof(strConnection));

        //    //using (var conn = new SqlConnection(strConnection))
        //    //{
        //    //    string strQuery = @"
        //    //INSERT INTO IntegrationImportLog (IntegrationHeaderID, LogMessage, LogData, LogDate) 
        //    //VALUES (@IntegrationHeaderID, @LogMessage, @LogData, GETDATE())";

        //    //    using (var command = new SqlCommand(strQuery, conn))
        //    //    {
        //    //        command.CommandTimeout = 0;
        //    //        command.Parameters.AddWithValue("@IntegrationHeaderID", IntegrationHeaderID);
        //    //        command.Parameters.AddWithValue("@LogMessage", LogMessage ?? string.Empty);
        //    //        command.Parameters.AddWithValue("@LogData", LogData ?? string.Empty);

        //    //        // No need to call conn.Open() — ExecuteNonQuery will handle it
        //    //        command.Connection.Open();  // Optional, but implicit if omitted
        //    //        command.ExecuteNonQuery();
        //    //    }
        //    //}
        public static void InsertIntegrationLog(string strConnection, int IntegrationHeaderID, string LogMessage, string LogData, int? IntegrationStatusId = null)
        {
            if (!string.IsNullOrWhiteSpace(strConnection))
            {
                string AdminSchema = DatabaseSchema.admin.ToString();
                using (var conn = new SqlConnection(strConnection))
                {
                    conn.Open();
                    var sql = $@"
                      INSERT INTO [{AdminSchema}].IntegrationImportLog 
                          (IntegrationHeaderID, LogMessage, LogData, LogDate, IntegrationStatusId)
                      VALUES 
                          (@IntegrationHeaderID, @LogMessage, @LogData, GETDATE(), @IntegrationStatusId)";
                    var parameters = new
                    {
                        IntegrationHeaderID = IntegrationHeaderID,
                        LogMessage = LogMessage ?? string.Empty,
                        LogData = LogData ?? string.Empty,
                        IntegrationStatusId = IntegrationStatusId
                    };
                    conn.Execute(sql, parameters);
                }
            }

        }
           
            //    throw new ArgumentException("Connection string cannot be null or empty.", nameof(strConnection));

        public static AppointmentData GetSingleIntegrationAppointment(DataRow reader)
        {
            var apt = new AppointmentData();
            try
            {

                apt.ID = reader["ID"];
                apt.Subject = Convert.ToString(reader["Name"]);
                apt.StartDate = Convert.ToDateTime(reader["StartDate"]);
                apt.RecurrenceRule = Convert.ToString(reader["RecurrenceRuleForProcess"]);
                if (!string.IsNullOrEmpty(apt.RecurrenceRule))
                {
                    // apt.RecurrenceState = "Master";
                    apt.RecurrenceState = Enums.RecurrenceState.Master;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            return apt;

        }

        public static int SaveIntegrationTaskStatuswithFailure(string strConnection, string integrationID, DateTime runDate, bool update, bool isFailure, int IntegrationType, int repeatTime, int integrationDirectionType, bool taskEnable, bool rejected)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            try
            {
                bool isExist;
                int taskStatusId = 0; // ✅ Return this ID
                var sql = new StringBuilder();
                int status = 1;

                if (update)
                {
                    status = rejected ? 3 : (isFailure ? 4 : 5);
                    sql.AppendLine($"DECLARE @TaskStatusID INT;");
                    sql.AppendLine($"IF EXISTS (SELECT 1 FROM [{AdminSchema}].IntegrationTaskStatus WHERE IntegrationID=@IntegrationID AND CAST(Integration_Runtime AS DATE) = CAST(GETDATE() AS DATE) AND IntegrationType=@IntegrationType)");
                    sql.AppendLine("BEGIN");
                    sql.AppendLine($"    SELECT @TaskStatusID = MAX(ID) FROM [{AdminSchema}].IntegrationTaskStatus WHERE IntegrationID = @IntegrationID;");
                    sql.AppendLine($"    UPDATE [{AdminSchema}].IntegrationTaskStatus");
                    sql.AppendLine("    SET Executed = 1,");
                    sql.AppendLine("        Integration_Last_Runtime = GETDATE(),");
                    sql.AppendLine("        Integration_Last_Run_Status = @Status");
                    sql.AppendLine("    WHERE ID = @TaskStatusID");
                    sql.AppendLine("      AND IntegrationID = @IntegrationID");
                    sql.AppendLine("      AND CAST(Integration_Runtime AS DATE) = CAST(GETDATE() AS DATE)");
                    sql.AppendLine("      AND IntegrationType = @IntegrationType;");
                    sql.AppendLine("    SELECT @TaskStatusID; -- ✅ Return ID");
                    sql.AppendLine("END");
                }
                else
                {
                    sql.AppendLine($"DECLARE @TaskStatusID INT;");
                    sql.AppendLine($"IF NOT EXISTS (SELECT 1 FROM [{AdminSchema}].IntegrationTaskStatus WHERE IntegrationID=@IntegrationID AND CAST(Integration_Runtime AS DATE) = CAST(GETDATE() AS DATE) AND IntegrationType=@IntegrationType)");
                    sql.AppendLine("BEGIN");
                    sql.AppendLine($"    INSERT INTO [{AdminSchema}].IntegrationTaskStatus (IntegrationID, Integration_Runtime, Integration_Last_Runtime, Integration_Last_Run_Status, Executed, IntegrationType)");
                    sql.AppendLine("    VALUES (@IntegrationID, @RunDate, GETDATE(), 1, 0, @IntegrationType);");
                    sql.AppendLine("    SET @TaskStatusID = SCOPE_IDENTITY(); -- ✅ Get inserted ID");
                    sql.AppendLine("    SELECT @TaskStatusID;");
                    sql.AppendLine("END");
                    sql.AppendLine("ELSE");
                    sql.AppendLine($"    SELECT MAX(ID) FROM [{AdminSchema}].IntegrationTaskStatus WHERE IntegrationID = @IntegrationID;");
                }

                using (var connection = new SqlConnection(strConnection))
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@IntegrationType", IntegrationType);
                    parameters.Add("@IntegrationID", integrationID);
                    parameters.Add("@RunDate", runDate);
                    parameters.Add("@Status", status);

                    object result = connection.ExecuteScalar(sql.ToString(), parameters);
                    if (result != null && result != DBNull.Value)
                    {
                        taskStatusId = Convert.ToInt32(result); // ✅ Store ID
                    }
                }

                return taskStatusId; // ✅ Return ID instead of bool
            }
            catch (Exception ex)
            {
                var error = new StringBuilder();
                error.AppendLine(ex.Message);
                error.AppendLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    error.AppendLine(ex.InnerException.Message);
                    error.AppendLine(ex.InnerException.StackTrace);
                }

                return 0; // ✅ Return 0 on error
            }
        }


        public static void SaveLastRunDateTime(string strConnection, IntegrationType integrationType, string IntegrationID)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            try
            {
                var tableName = string.Empty;

                switch (integrationType)
                {
                    case IntegrationType.File:
                        tableName = "FileIntegrationHeader";
                        break;
                    case IntegrationType.RestGet:
                        tableName = "RestPullIntegrationHeader";
                        break;
                    case IntegrationType.RestPush:
                        tableName = "RestPushIntegrationHeader";
                        break;
                    case IntegrationType.Soap:
                        tableName = "SOAPIntegrationHeader";
                        break;
                    case IntegrationType.XmlFile:
                        tableName = "XMLFileIntegrationHeader";
                        break;
                }

                string strQuery = $"update [{AdminSchema}].{tableName} set LastRun = @LastRun where IntegrationFrameworkHeaderID = @IntegrationID";

                using (SqlConnection connection = new SqlConnection(strConnection))
                {
                    SqlCommand sqlcmd = new SqlCommand(strQuery, connection);
                    connection.Open();
                    sqlcmd.Parameters.Add(new SqlParameter("@IntegrationID", IntegrationID));
                    sqlcmd.Parameters.Add(new SqlParameter("@LastRun", DateTime.UtcNow));
                    sqlcmd.CommandType = CommandType.Text;
                    sqlcmd.ExecuteNonQuery();
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                StringBuilder strerrorMsg = new StringBuilder();
                strerrorMsg.AppendLine(ex.Message);
                strerrorMsg.AppendLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    strerrorMsg.AppendLine(ex.InnerException.Message);
                    strerrorMsg.AppendLine(ex.InnerException.StackTrace);
                }
                IntegrationTask.InsertIntegrationLog(strConnection, Convert.ToInt32(IntegrationID), strerrorMsg.ToString(), "SaveIntegrationTaskStatus");
            }
        }

        #endregion

        #region RESTPULL
        public static DataTable GetRESTPullIntegrationFrameworkHeaderData(string strConnection, int ID, bool IntegrationsToExecute = false)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            DataTable dt = new DataTable();

                        string strQuery = $@"
            SELECT *
            FROM [{AdminSchema}].RestPullIntegrationHeader
            WHERE ISNULL(TaskEnabled, 0) = 1";

                        if (ID > 0)
                        {
                            strQuery += " AND ID = @ID";
                        }

                        if (IntegrationsToExecute)
                        {
                            strQuery += $@"
                                AND ID NOT IN (
                                    SELECT IntegrationID
                                    FROM [{AdminSchema}].IntegrationTaskStatus
                                    WHERE IntegrationType = 2
                                      AND Integration_Last_Run_Status = 0
                                      AND CAST(Integration_Last_Runtime AS DATE) = CAST(GETDATE() AS DATE)
                                )";
                        }

            using (SqlConnection connection = new SqlConnection(strConnection))
            {
                using (SqlCommand sqlcmd = new SqlCommand(strQuery, connection))
                {
                    sqlcmd.CommandType = CommandType.Text;
                    sqlcmd.CommandTimeout = 0;

                    if (ID > 0)
                    {
                        sqlcmd.Parameters.Add(new SqlParameter("@ID", ID));
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(sqlcmd))
                    {
                        connection.Open();
                        adapter.Fill(dt);
                        connection.Close();

                        Console.WriteLine($"dt.Rows.Count after Fill: {dt.Rows.Count}");
                    }
                }
            }
            return dt;
        }

        public static DataTable GetRESTPullIntegrationFrameworkDetailData(string strConnection, int HeaderID)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            string ConfigSchema = DatabaseSchema.config.ToString();
            DataTable dt = new DataTable();

            try
            {
                string strQuery = $@"
                    SELECT
                        RPIFD.ID,
                        RPIFD.HeaderID,
                        RPIFD.ResponseField,
                        RPIFD.HeaderTableFieldDefaultValue,
                        RPIFD.DetailTableFieldDefaultValue,
                        RPIFD.DetailTableId,
                        RPIFD.EntityFieldId,
                        RPIFD.DetailEntityFieldId,
                        RPIFD.DetailObjectName,
    
                        -- Get Entity Field Information
                        EF.Name AS EntityFieldName,
                        EF.TypeId AS EntityFieldType,
                        EF.Length AS EntityFieldLength,
                        EF.Mandatory AS EntityFieldMandatory,
    
                        -- Get Detail Entity Field Information (if exists)
                        DEF.Name AS DetailEntityFieldName,
                        DEF.TypeId AS DetailEntityFieldType,
                        DEF.Length AS DetailEntityFieldLength,
                        DEF.Mandatory AS DetailEntityFieldMandatory,
    
                        -- Determine if this is header or detail mapping
                        CASE 
                            WHEN RPIFD.DetailEntityFieldId IS NOT NULL THEN 'Detail'
                            ELSE 'Header'
                        END AS MappingType,
    
                        CASE 
                            WHEN RPIFD.DetailEntityFieldId IS NOT NULL THEN 0
                            ELSE 1
                        END AS IsHeaderTable

                    FROM [{AdminSchema}].RestPullIntegrationDetail RPIFD
                    LEFT JOIN [{ConfigSchema}].FieldDefination EF ON EF.ID = RPIFD.EntityFieldId
                    LEFT JOIN [{ConfigSchema}].FieldDefination DEF ON DEF.ID = RPIFD.DetailEntityFieldId

                    WHERE RPIFD.HeaderID = @HeaderID
                    ORDER BY MappingType, RPIFD.ID;
                    ";

                using (SqlConnection connection = new SqlConnection(strConnection))
                using (SqlCommand sqlcmd = new SqlCommand(strQuery, connection))
                {
                    sqlcmd.Parameters.AddWithValue("@HeaderID", HeaderID);
                    connection.Open();
                    using (SqlDataAdapter a = new SqlDataAdapter(sqlcmd))
                    {
                        a.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching REST Pull Integration Detail: " + ex.Message);
                ExceptionWriter.WriteLogEntry($"GetRESTPullIntegrationFrameworkDetailData Error: {ex.Message}\n{ex.StackTrace}");
            }

            return dt;
        }

        public static DataTable GetRESTAPIsRequestParameters(string strConnection, int HeaderID, bool isGraphQL = false)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            DataTable dt = new DataTable();
            string strQuery = $"SELECT * FROM [{AdminSchema}].RESTIntegrationParameters WHERE HeaderID = @HeaderID ORDER BY SortOrder";

            using (SqlConnection connection = new SqlConnection(strConnection))
            {
                SqlCommand sqlcmd = new SqlCommand(strQuery, connection);
                connection.Open();
                sqlcmd.Parameters.Add(new SqlParameter("@HeaderID", HeaderID));
                sqlcmd.CommandType = CommandType.Text;
                sqlcmd.CommandTimeout = 0;
                using (SqlDataAdapter a = new SqlDataAdapter(sqlcmd))
                {
                    a.Fill(dt);
                }
                connection.Close();
            }
            return dt;
        }

        #endregion

        //public static Appointment GetSingleIntegrationAppointment(DataRow reader)
        //{
        //    return ReturnSingleApt(null, reader);
        //}


        //private static Appointment ReturnSingleApt(RadScheduler owner, DataRow reader)
        //{
        //    //List<Appointment> appointments = new List<Appointment>();
        //    Appointment apt = new Appointment(); try


        //    {
        //        //if (dtResult != null && dtResult.Rows.Count > 0)
        //        //{
        //        //    for (int i = 0; i < dtResult.Rows.Count; i++)
        //        //    {
        //        //DataRow reader = dtResult.Rows[i];

        //        apt.Owner = owner;
        //        apt.ID = reader["IntegrationFrameworkHeaderID"];
        //        apt.Subject = Convert.ToString(reader["IntegrationName"]);
        //        apt.Start = DateTime.SpecifyKind(Convert.ToDateTime(reader["StartDate"]), DateTimeKind.Utc);
        //        apt.End = DateTime.SpecifyKind(Convert.ToDateTime(reader["StartDate"]), DateTimeKind.Utc);
        //        apt.RecurrenceRule = Convert.ToString(reader["RecurrenceRuleForProcess"]);
        //        if (apt.RecurrenceRule != string.Empty)
        //        {
        //            apt.RecurrenceState = RecurrenceState.Master;
        //        }
        //        //        appointments.Add(apt);
        //        //    }
        //        //}
        //    }
        //    catch (Exception)
        //    {

        //    }
        //    return apt;
        //}

        //        public static bool SaveIntegrationTaskStatuswithFailureWithFileIntegration(string strConnection, string IntegrationID, DateTime RunDate, string strCustomerID, bool update, bool isFailure, string IntegrationType, Int32 RepeatTime, int Integrationdirectiontype, bool TaskEnable)
        //        {
        //            bool IsExist ;
        //            try
        //            {
        //                //bool enableAssetLogTransfer = GetAssetChangelogsetting(strConnection);// check for software setting for Enable Asset Log Transfer

        //                if (TaskEnable)
        //                {
        //                    if ((Integrationdirectiontype == 2 ) || (Integrationdirectiontype == 1))
        //                    {
        //                        StringBuilder sql = new StringBuilder();
        //                        var timedifference = 0;
        //                        DataTable dt = null;
        //                        //if (RepeatTime != 0)
        //                        //{
        //                        //    dt = IntegrationTask.GetIntegrationTaskstatus(strConnection, IntegrationID, DateTime.Now.Date, strCustomerID, false, false, "File Integration");
        //                        //    DateTime lastruntime;
        //                        //    DateTime currentTime;
        //                        //    if (dt != null && dt.Rows.Count > 0)
        //                        //    {
        //                        //        lastruntime = Convert.ToDateTime(dt.Rows[0]["Integration_Last_Runtime"]);
        //                        //        currentTime = Convert.ToDateTime(dt.Rows[0]["CurrentTime"]);
        //                        //        TimeSpan ts = currentTime - lastruntime;
        //                        //        timedifference = (int)ts.TotalMinutes;
        //                        //    }
        //                        //}

        //                        if (update)
        //                        {
        //                            if (isFailure)
        //                            {
        //                                if (RepeatTime != 0)
        //                                {
        //                                    //if (RepeatTime <= timedifference || timedifference == 0)
        //                                    //{
        //                                    sql.AppendLine("UPDATE IntegrationTaskStatus SET Executed = 1,Integration_Last_Runtime=getdate(),Integration_Last_Run_Status='2' WHERE ID = (Select MAX(ID) from IntegrationTaskStatus where IntegrationID = @IntegrationID) AND IntegrationID=@IntegrationID AND cast(Integration_Runtime as date) = cast(getdate() as date)  AND IntegrationType = @IntegrationType ;");
        //                                    sql.AppendLine("SELECT 0");
        //                                    //}
        //                                }
        //                                else
        //                                {
        //                                    sql.AppendLine("IF EXISTS (SELECT ID from IntegrationTaskStatus WHERE IntegrationID=@IntegrationID AND  cast(Integration_Runtime as date) = cast(getdate() as date) AND IntegrationType = @IntegrationType)");
        //                                    sql.AppendLine("BEGIN");
        //                                    sql.AppendLine("UPDATE IntegrationTaskStatus SET Executed = 1,Integration_Last_Runtime=getdate(),Integration_Last_Run_Status='2' WHERE ID = (Select MAX(ID) from IntegrationTaskStatus where IntegrationID = @IntegrationID) AND IntegrationID=@IntegrationID AND cast(Integration_Runtime as date) = cast(getdate() as date)  AND IntegrationType = @IntegrationType ;");
        //                                    sql.AppendLine("end");
        //                                    sql.AppendLine("SELECT 0");
        //                                }
        //                            }
        //                            else
        //                            {
        //                                if (RepeatTime != 0)
        //                                {
        //                                    //if (RepeatTime <= timedifference || timedifference == 0) // integration run for 1st time, dt = null
        //                                    //{
        //                                    sql.AppendLine("UPDATE IntegrationTaskStatus SET Executed = 1,Integration_Last_Runtime=getdate(),Integration_Last_Run_Status='1' WHERE ID = (Select MAX(ID) from IntegrationTaskStatus where IntegrationID = @IntegrationID ) AND IntegrationID=@IntegrationID AND cast(Integration_Runtime as date) = cast(getdate() as date)  AND IntegrationType = @IntegrationType");
        //                                    if (Integrationdirectiontype == 2)
        //                                        sql.AppendLine("DELETE FROM AssetLogTransfer");
        //                                    sql.AppendLine("SELECT 0");
        //                                    //}
        //                                }
        //                                else
        //                                {
        //                                    sql.AppendLine("IF EXISTS (SELECT ID from IntegrationTaskStatus WHERE IntegrationID=@IntegrationID AND  cast(Integration_Runtime as date) = cast(getdate() as date) AND IntegrationType = @IntegrationType)");
        //                                    sql.AppendLine("BEGIN");
        //                                    sql.AppendLine("UPDATE IntegrationTaskStatus SET Executed = 1,Integration_Last_Runtime=getdate(),Integration_Last_Run_Status='1' WHERE ID = (Select MAX(ID) from IntegrationTaskStatus where IntegrationID = @IntegrationID) AND IntegrationID=@IntegrationID AND cast(Integration_Runtime as date) = cast(getdate() as date)  AND IntegrationType = @IntegrationType");
        //                                    if (Integrationdirectiontype == 2)
        //                                        sql.AppendLine("DELETE FROM AssetLogTransfer");
        //                                    sql.AppendLine("end");
        //                                    sql.AppendLine("SELECT 0");
        //                                }
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (RepeatTime != 0)
        //                            {
        //                                if (RepeatTime <= timedifference || dt.Rows.Count == 0)
        //                                {
        //                                    sql.AppendLine("INSERT INTO IntegrationTaskStatus (IntegrationID,Integration_Runtime,Integration_Last_Runtime,Integration_Last_Run_Status,Executed,IntegrationType) VALUES (@IntegrationID,@RunDate,getdate(),'1',0, @IntegrationType)");
        //                                    sql.AppendLine("SELECT 0");
        //                                }
        //                            }
        //                            else
        //                            {
        //                                sql.AppendLine("IF NOT EXISTS (SELECT ID FROM IntegrationTaskStatus WHERE IntegrationID=@IntegrationID AND cast(Integration_Runtime as date) = cast(getdate() as date) AND IntegrationType = @IntegrationType)");
        //                                sql.AppendLine("BEGIN");
        //                                sql.AppendLine("INSERT INTO IntegrationTaskStatus (IntegrationID,Integration_Runtime,Integration_Last_Runtime,Integration_Last_Run_Status,Executed,IntegrationType) VALUES (@IntegrationID,@RunDate,getdate(),'1',0, @IntegrationType)");
        //                                sql.AppendLine("SELECT 0");
        //                                sql.AppendLine("END");
        //                                sql.AppendLine("ELSE BEGIN");
        //                                sql.AppendLine("SELECT 1");
        //                                sql.AppendLine("END");
        //                            }
        //                        }
        //                        if (!string.IsNullOrEmpty(Convert.ToString(sql)))
        //                        {
        //                            using (SqlConnection connection = new SqlConnection(strConnection))
        //                            {
        //                                SqlCommand sqlcmd = new SqlCommand(sql.ToString(), connection);
        //                                connection.Open();
        //                                sqlcmd.Parameters.Add(new SqlParameter("@IntegrationType", IntegrationType));
        //                                sqlcmd.Parameters.Add(new SqlParameter("@IntegrationID", IntegrationID));
        //                                sqlcmd.Parameters.Add(new SqlParameter("@RunDate", RunDate));
        //                                sqlcmd.Parameters.Add(new SqlParameter("@RepeatTime", RepeatTime));
        //                                sqlcmd.CommandType = CommandType.Text;
        //                                object obj = sqlcmd.ExecuteScalar();
        //                                if (obj != DBNull.Value)
        //                                {
        //                                    IsExist = Convert.ToBoolean(obj);
        //                                }
        //                                connection.Close();
        //                            }
        //                        }
        //                        else
        //                        {
        //                            IsExist = true;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        IsExist = true;
        //                    }
        //                }
        //                else
        //                {
        //                    IsExist = true;
        //                }

        //#if (UseeQuipOnDemand)
        //                            if (!IsExist)
        //                            {
        //                                StringBuilder strsql = new StringBuilder();
        //                                strsql.AppendLine("IF EXISTS (SELECT ID FROM Integration_Task wheRe IntegrationID=@IntegrationID AND Client=@strCustomerID AND Integration_Type = @IntegrationType )");
        //                                strsql.AppendLine("BEGIN");
        //                                if (update)
        //                                {
        //                                    if (isFailure)
        //                                    {
        //                                        strsql.AppendLine("UPDATE Integration_Task SET Integration_Runtime=@RunDate,Integration_Last_Runtime=Getdate(),Integration_Last_Run_Status=2 WHERE IntegrationID=@IntegrationID AND Client=@strCustomerID AND Integration_Type = @IntegrationType");
        //                                    }
        //                                    else
        //                                    {
        //                                        strsql.AppendLine("UPDATE Integration_Task SET Integration_Runtime=@RunDate,Integration_Last_Runtime=Getdate(),Integration_Last_Run_Status=1 WHERE IntegrationID=@IntegrationID AND Client=@strCustomerID AND Integration_Type = @IntegrationType");
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    strsql.AppendLine("UPDATE Integration_Task SET Integration_Runtime=@RunDate,Integration_Last_Runtime=Getdate(),Integration_Last_Run_Status=0 WHERE IntegrationID=@IntegrationID AND Client=@strCustomerID AND Integration_Type = @IntegrationType");
        //                                }
        //                                strsql.AppendLine("END");
        //                                using (SqlConnection connection = new SqlConnection(Convert.ToString(ConfigurationManager.AppSettings["ConfigDBConnection"])))
        //                                {
        //                                    SqlCommand sqlcmd = new SqlCommand(strsql.ToString(), connection);
        //                                    connection.Open();
        //                                    sqlcmd.Parameters.Add(new SqlParameter("@IntegrationID", IntegrationID));
        //                                    sqlcmd.Parameters.Add(new SqlParameter("@IntegrationType", IntegrationType));
        //                                    sqlcmd.Parameters.Add(new SqlParameter("@RunDate", RunDate));
        //                                    sqlcmd.Parameters.Add(new SqlParameter("@strCustomerID", strCustomerID));
        //                                    sqlcmd.CommandType = CommandType.Text;

        //                                    sqlcmd.ExecuteNonQuery();
        //                                    connection.Close();
        //                                }
        //                            }
        //#endif
        //            }
        //            catch (Exception ex)
        //            {
        //                StringBuilder strerrorMsg = new StringBuilder();
        //                strerrorMsg.AppendLine(ex.Message);
        //                strerrorMsg.AppendLine(ex.StackTrace);
        //                if (ex.InnerException != null)
        //                {
        //                    strerrorMsg.AppendLine(ex.InnerException.Message);
        //                    strerrorMsg.AppendLine(ex.InnerException.StackTrace);
        //                }
        //                IntegrationTask.InsertIntegrationLog(strConnection, Convert.ToInt32(IntegrationID), strerrorMsg.ToString(), "SaveIntegrationTaskStatuswithFailureWithFileIntegration");
        //            }
        //            return true;
        //        }

        //        public static bool SaveIntegrationTaskStatuswithFailureWithFileIntegration(string strConnection, string integrationID, DateTime runDate, bool update, bool isFailure, string integrationType, int repeatTime, int integrationDirectionType, bool taskEnable, bool rejected
        //            )
        //        {
        //            string AdminSchema = DatabaseSchema.admin.ToString();
        //            try
        //            {
        //                // ✅ 1. Validate early exit conditions
        //                //if (!taskEnable || (integrationDirectionType != 1 && integrationDirectionType != 2))
        //                //    return true; 

        //                bool isExist;
        //                var sql = new StringBuilder();
        //                int status = 1; // Default to Pending (1)
        //                // ✅ 2. Build SQL Query
        //                if (update)
        //                {

        //                    status = rejected ? 3 : (isFailure ? 4 : 5);
        //                    sql.AppendLine($"IF EXISTS (SELECT 1 FROM [{AdminSchema}].IntegrationTaskStatus WHERE IntegrationID=@IntegrationID AND CAST(Integration_Runtime AS DATE) = CAST(GETDATE() AS DATE) AND IntegrationType=@IntegrationType)");
        //                    sql.AppendLine("BEGIN");
        //                    sql.AppendLine($"    UPDATE [{AdminSchema}].IntegrationTaskStatus");
        //                    sql.AppendLine("    SET Executed = 1,");
        //                    sql.AppendLine("        Integration_Last_Runtime = GETDATE(),");
        //                    sql.AppendLine("        Integration_Last_Run_Status = @Status");
        //                    sql.AppendLine($"    WHERE ID = (SELECT MAX(ID) FROM [{AdminSchema}].IntegrationTaskStatus WHERE IntegrationID = @IntegrationID)");
        //                    sql.AppendLine("      AND IntegrationID = @IntegrationID");
        //                    sql.AppendLine("      AND CAST(Integration_Runtime AS DATE) = CAST(GETDATE() AS DATE)");
        //                    sql.AppendLine("      AND IntegrationType = @IntegrationType;");
        //                    // If successful and direction type = 2, clear transfer logs
        //                    //if (!isFailure && integrationDirectionType == 2)
        //                    //    sql.AppendLine("    DELETE FROM AssetLogTransfer;");
        //                    sql.AppendLine("END");
        //                    sql.AppendLine("SELECT 0;");
        //                }
        //                else
        //                {
        //                    // === INSERT MODE ===
        //                    // Insert with Pending status = 1 (before task runs)
        //                    sql.AppendLine($"IF NOT EXISTS (SELECT 1 FROM [{AdminSchema}].IntegrationTaskStatus WHERE IntegrationID=@IntegrationID AND CAST(Integration_Runtime AS DATE) = CAST(GETDATE() AS DATE) AND IntegrationType=@IntegrationType)");
        //                    sql.AppendLine("BEGIN");
        //                    sql.AppendLine($"    INSERT INTO [{AdminSchema}].IntegrationTaskStatus (IntegrationID, Integration_Runtime, Integration_Last_Runtime, Integration_Last_Run_Status, Executed, IntegrationType)");
        //                    sql.AppendLine("    VALUES (@IntegrationID, @RunDate, GETDATE(), 1, 0, @IntegrationType);"); // 1 = Pending
        //                    sql.AppendLine("    SELECT 0;");
        //                    sql.AppendLine("END");
        //                    sql.AppendLine("ELSE");
        //                    sql.AppendLine("    SELECT 1;");
        //                }

        //                using (var connection = new SqlConnection(strConnection))
        //                {
        //                    connection.Open();
        //                    var parameters = new DynamicParameters();
        //                    parameters.Add("@IntegrationType", integrationType);
        //                    parameters.Add("@IntegrationID", integrationID);
        //                    parameters.Add("@RunDate", runDate);
        //                    parameters.Add("@Status", status);

        //                    object result = connection.ExecuteScalarAsync(sql.ToString(), parameters).GetAwaiter().GetResult();
        //                    isExist = result != null && result != DBNull.Value && Convert.ToBoolean(result);
        //                }

        //                // ✅ 3. Execute SQL
        //                //using (var connection = new SqlConnection(strConnection))
        //                //using (var cmd = new SqlCommand(sql.ToString(), connection))
        //                //{
        //                //    cmd.CommandType = CommandType.Text;
        //                //    cmd.Parameters.AddWithValue("@IntegrationType", integrationType);
        //                //    cmd.Parameters.AddWithValue("@IntegrationID", integrationID);
        //                //    cmd.Parameters.AddWithValue("@RunDate", runDate);
        //                //    cmd.Parameters.AddWithValue("@Status", status);

        //                //    connection.Open();
        //                //    object result = cmd.ExecuteScalar();
        //                //    isExist = result != DBNull.Value && Convert.ToBoolean(result);
        //                //}

        //#if (UseeQuipOnDemand)
        //        // ✅ 4. Optional Secondary Update
        //        if (!isExist)
        //        {
        //            var strsql = new StringBuilder();
        //            strsql.AppendLine("IF EXISTS (SELECT ID FROM Integration_Task WHERE IntegrationID=@IntegrationID AND Client=@CustomerID AND Integration_Type=@IntegrationType)");
        //            strsql.AppendLine("BEGIN");
        //            strsql.AppendLine("    UPDATE Integration_Task");
        //            strsql.AppendLine("    SET Integration_Runtime=@RunDate, Integration_Last_Runtime=GETDATE(), Integration_Last_Run_Status=" + (isFailure ? "2" : (update ? "1" : "0")));
        //            strsql.AppendLine("    WHERE IntegrationID=@IntegrationID AND Client=@CustomerID AND Integration_Type=@IntegrationType;");
        //            strsql.AppendLine("END");

        //            using (var connection = new SqlConnection(Convert.ToString(ConfigurationManager.AppSettings["ConfigDBConnection"])))
        //            using (var cmd = new SqlCommand(strsql.ToString(), connection))
        //            {
        //                cmd.CommandType = CommandType.Text;
        //                cmd.Parameters.AddWithValue("@IntegrationID", integrationID);
        //                cmd.Parameters.AddWithValue("@IntegrationType", integrationType);
        //                cmd.Parameters.AddWithValue("@RunDate", runDate);
        //                cmd.Parameters.AddWithValue("@CustomerID", customerID);
        //                connection.Open();
        //                cmd.ExecuteNonQuery();
        //            }
        //        }
        //#endif
        //                return isExist;
        //            }
        //            catch (Exception ex)
        //            {
        //                var error = new StringBuilder();
        //                error.AppendLine(ex.Message);
        //                error.AppendLine(ex.StackTrace);
        //                if (ex.InnerException != null)
        //                {
        //                    error.AppendLine(ex.InnerException.Message);
        //                    error.AppendLine(ex.InnerException.StackTrace);
        //                }

        //                //IntegrationTask.InsertIntegrationLog(strConnection, Convert.ToInt32(integrationID), error.ToString(), nameof(SaveIntegrationTaskStatuswithFailureWithFileIntegration));
        //                return false;
        //            }
        //        }

        //public static bool GetRetainleadingzeroesonimport(string strConnection)
        //{
        //    var isRetainleadingzeroesonimport = false;
        //    try
        //    {
        //        string sql = "select value from Settings where setting = 'Retain leading zeroes on import'";

        //        using (SqlConnection connection = new SqlConnection(strConnection))
        //        {
        //            SqlCommand sqlcmd = new SqlCommand(sql.ToString(), connection);
        //            connection.Open();
        //            sqlcmd.CommandType = CommandType.Text;
        //            object obj = sqlcmd.ExecuteScalar();
        //            if (obj != DBNull.Value)
        //            {
        //                isRetainleadingzeroesonimport = Convert.ToBoolean(obj);
        //            }
        //            connection.Close();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        StringBuilder strerrorMsg = new StringBuilder();
        //        strerrorMsg.AppendLine(ex.Message);
        //        strerrorMsg.AppendLine(ex.StackTrace);
        //        if (ex.InnerException != null)
        //        {
        //            strerrorMsg.AppendLine(ex.InnerException.Message);
        //            strerrorMsg.AppendLine(ex.InnerException.StackTrace);
        //        }
        //    }
        //    return isRetainleadingzeroesonimport;
        //}
        //        public static void DeletefileNotFoundEntryfromTaskstatus(string strConnection, Int32 IntegrationHeaderID, string strCustomerID)
        //        {
        //            try
        //            {
        //                string sql = " Delete from IntegrationTaskStatus where IntegrationID =  @IntegrationHeaderID and ID =(Select MAX(ID) from IntegrationTaskStatus where IntegrationID = @IntegrationHeaderID) and Executed = 0 and Integration_Last_Run_Status = 0";

        //                using (SqlConnection connection = new SqlConnection(strConnection))
        //                {
        //                    SqlCommand sqlcmd = new SqlCommand(sql.ToString(), connection);
        //                    connection.Open();
        //                    sqlcmd.CommandType = CommandType.Text;
        //                    sqlcmd.Parameters.Add(new SqlParameter("@IntegrationHeaderID", IntegrationHeaderID));
        //                    int rows = sqlcmd.ExecuteNonQuery();
        //                    connection.Close();
        //                }

        //#if (UseeQuipOnDemand)
        //                StringBuilder strsql = new StringBuilder();
        //                strsql.AppendLine("IF EXISTS (SELECT ID FROM Integration_Task wheRe IntegrationID=" + IntegrationHeaderID + " AND Client=@strCustomerID)");
        //                strsql.AppendLine("BEGIN");

        //                strsql.AppendLine("UPDATE Integration_Task SET Integration_Runtime=@RunDate,Integration_Last_Runtime=Getdate(),Integration_Last_Run_Status=null WHERE IntegrationID=@IntegrationID AND Client=@strCustomerID");

        //                strsql.AppendLine("END");
        //                using (SqlConnection connection = new SqlConnection(Convert.ToString(ConfigurationManager.AppSettings["ConfigDBConnection"])))
        //                {
        //                    SqlCommand sqlcmd = new SqlCommand(strsql.ToString(), connection);
        //                    connection.Open();
        //                    sqlcmd.Parameters.Add(new SqlParameter("@IntegrationID", IntegrationHeaderID));
        //                    sqlcmd.Parameters.Add(new SqlParameter("@RunDate", DateTime.Now.Date));
        //                    sqlcmd.Parameters.Add(new SqlParameter("@strCustomerID", strCustomerID));
        //                    sqlcmd.CommandType = CommandType.Text;
        //                    sqlcmd.ExecuteNonQuery();
        //                    connection.Close();
        //                }
        //#endif
        //            }
        //            catch (Exception ex)
        //            {
        //                StringBuilder strerrorMsg = new StringBuilder();
        //                strerrorMsg.AppendLine(ex.Message);
        //                strerrorMsg.AppendLine(ex.StackTrace);
        //                if (ex.InnerException != null)
        //                {
        //                    strerrorMsg.AppendLine(ex.InnerException.Message);
        //                    strerrorMsg.AppendLine(ex.InnerException.StackTrace);
        //                }
        //            }

        //        }

        #region USING TELERIK WEB UI --> APPOINTMENT
        //public static Appointment GetSingleIntegrationAppointment(DataRow reader)
        //{
        //    return ReturnSingleApt(null, reader);
        //}
        //private static Appointment ReturnSingleApt(RadScheduler owner, DataRow reader)
        //{
        //    //List<Appointment> appointments = new List<Appointment>();
        //    Appointment apt = new Appointment(); try
        //    {
        //        //if (dtResult != null && dtResult.Rows.Count > 0)
        //        //{
        //        //    for (int i = 0; i < dtResult.Rows.Count; i++)
        //        //    {
        //        //DataRow reader = dtResult.Rows[i];

        //        apt.Owner = owner;
        //        apt.ID = reader["ID"];
        //        apt.Subject = Convert.ToString(reader["Name"]);
        //        apt.Start = DateTime.SpecifyKind(Convert.ToDateTime(reader["StartDate"]), DateTimeKind.Utc);

        //        apt.RecurrenceRule = Convert.ToString(reader["RecurrenceRuleForProcess"]);
        //        if (apt.RecurrenceRule != string.Empty)
        //        {
        //            apt.RecurrenceState = RecurrenceState.Master;
        //        }
        //        //        appointments.Add(apt);
        //        //    }
        //        //}
        //    }
        //    catch (Exception)
        //    {

        //    }
        //    return apt;
        //}

        #endregion

        //public static AppointmentData GetSingleIntegrationAppointment(DataRow reader)
        //{
        //    return ReturnSingleApt(reader);
        //}





        //public static void InsertRESTPushIntegrationLog(string strConnection, int IntegrationHeaderID, string LogMessage, string LogData)
        //{
        //    string AdminSchema = DatabaseSchema.admin.ToString();
        //    using (var conn = new SqlConnection(strConnection))
        //    {
        //        using (var command = new SqlCommand("", conn))
        //        {
        //            conn.Open();
        //            string strQuery = $"INSERT INTO [{AdminSchema}].RESTPushIntegrationImportLog (IntegrationHeaderID,LogMessage,LogData,LogDate) " +
        //                              "values(@IntegrationHeaderID,@LogMessage,@LogData,GETDATE())";

        //            command.CommandTimeout = 0;
        //            command.CommandText = Convert.ToString(strQuery);
        //            command.Parameters.Add(new SqlParameter("@IntegrationHeaderID", IntegrationHeaderID));
        //            command.Parameters.Add(new SqlParameter("@LogMessage", LogMessage));
        //            command.Parameters.Add(new SqlParameter("@LogData", LogData));
        //            command.ExecuteNonQuery();
        //        }
        //        conn.Close();
        //    }
        //}

        //public static void InsertRESTPullIntegrationLog(string strConnection, int IntegrationHeaderID, string LogMessage, string LogData)
        //{
        //    string AdminSchema = DatabaseSchema.admin.ToString();
        //    using (var conn = new SqlConnection(strConnection))
        //    {
        //        using (var command = new SqlCommand("", conn))
        //        {
        //            conn.Open();
        //            string strQuery = $"INSERT INTO [{AdminSchema}].RESTPullIntegrationImportLog (IntegrationHeaderID,LogMessage,LogData,LogDate) " +
        //                              "values(@IntegrationHeaderID,@LogMessage,@LogData,GETDATE())";

        //            command.CommandTimeout = 0;
        //            command.CommandText = Convert.ToString(strQuery);
        //            command.Parameters.Add(new SqlParameter("@IntegrationHeaderID", IntegrationHeaderID));
        //            command.Parameters.Add(new SqlParameter("@LogMessage", LogMessage));
        //            command.Parameters.Add(new SqlParameter("@LogData", LogData));
        //            command.ExecuteNonQuery();
        //        }
        //        conn.Close();
        //    }
        //}


        #region RestPush
        public static DataTable GetRESTPushIntegrationFrameworkHeaderData(string strConnection, int IntegrationFrameworkHeaderID, bool IntegrationsToExecute = false)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            string ConfigSchema = DatabaseSchema.config.ToString();
            DataTable dt = new DataTable();
            string strQuery = $@"SELECT TableDefination.Name as EntityName,PDQ.DynamicQuery,RestPushIntegrationHeader.* FROM [{AdminSchema}].RestPushIntegrationHeader 
                     LEFT join [{ConfigSchema}].TableDefination on TableDefination.id=RestPushIntegrationHeader.Entity 
						LEFT JOIN [{AdminSchema}].PredefinedQueries PDQ ON PDQ.ID = RestPushIntegrationHeader.QueryId
                     WHERE ISNULL(TaskEnabled,0)=1";
            if (IntegrationFrameworkHeaderID > 0)
            {
                strQuery += " AND RestPushIntegrationHeader.ID = @ID";
            }

            using (SqlConnection connection = new SqlConnection(strConnection))
            using (SqlCommand sqlcmd = new SqlCommand(strQuery, connection))
            {
                if (IntegrationFrameworkHeaderID > 0)
                    sqlcmd.Parameters.Add(new SqlParameter("@ID", IntegrationFrameworkHeaderID));

                connection.Open();
                using (SqlDataAdapter a = new SqlDataAdapter(sqlcmd))
                {
                    a.Fill(dt);
                }
            }
            return dt;
        }

        public static DataTable GetRESTPushIntegrationFrameworkDetailData(string strConnection, int integrationFrameworkHeaderID, string strTableName)
        {
            var dt = new DataTable();
            string AdminSchema = DatabaseSchema.admin.ToString();
            string ConfigSchema = DatabaseSchema.config.ToString();
            try
            {
                 string query = $@"
                           SELECT D.ID,D.DetailQueryFieldName,D.QueryFieldName,D.DetailObjectName,PDQ.DynamicQuery, D.HeaderID, RequestParam,hfd.name as TableFieldName,
			                    TD.Name AS detailentity,HFT.Name as fieldtype,dfd.Name as detailfieldname,dft.Name as detailfieldtype
                    FROM [{AdminSchema}].RestPushIntegrationDetail D
                    LEFT JOIN [{ConfigSchema}].FieldDefination hfd ON hfd.ID = D.HeaderFieldID
                    LEFT JOIN [{ConfigSchema}].FieldType hft ON hft.ID = hfd.TypeId

                    LEFT JOIN [{ConfigSchema}].FieldDefination dfd ON dfd.ID = D.DetailFieldID
                    LEFT JOIN [{ConfigSchema}].FieldType dft ON dft.ID = dfd.TypeId

                    LEFT JOIN [{ConfigSchema}].TableDefination TD ON TD.ID = D.DetailEntityId
                    LEFT JOIN [{AdminSchema}].PredefinedQueries PDQ ON PDQ.ID = D.DetailQueryId
                    WHERE D.HeaderID  = @HeaderID";

                using (var connection = new SqlConnection(strConnection))
                using (var cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@HeaderID", integrationFrameworkHeaderID);
                    connection.Open();

                    using (var adapter = new SqlDataAdapter(cmd))
                        adapter.Fill(dt);
                }

                // 🔹 Step 2: Ensure extra columns exist
                if (!dt.Columns.Contains("FieldName")) dt.Columns.Add("FieldName", typeof(string));
                if (!dt.Columns.Contains("AllFields")) dt.Columns.Add("AllFields", typeof(string));

                // If there are no rows, skip further processing
                if (dt.Rows.Count == 0)
                    return dt;

                var headerFieldMap = dt.AsEnumerable()
                    .GroupBy(r => r["HeaderID"].ToString())
                    .ToDictionary(
                        g => g.Key,
                        g => string.Join(",", g.Select(r => r["TableFieldName"].ToString()))
                    );

                foreach (DataRow row in dt.Rows)
                {
                    var headerId = row["HeaderID"].ToString();
                    if (headerFieldMap.TryGetValue(headerId, out var allFieldsStr))
                        row["AllFields"] = allFieldsStr;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in GetRESTPushIntegrationFrameworkDetailData: {ex.Message}");
            }

            return dt;
        }

        public static bool SaveIntegrationTaskStatuswithFailure(string strConnection, string IntegrationID, DateTime RunDate, string strCustomerID, bool update, bool isFailure, string IntegrationType)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            bool IsExist = false;
            try
            {
                StringBuilder sql = new StringBuilder();
                if (update)
                {
                    if (isFailure)
                    {
                        sql.AppendLine($"IF EXISTS (SELECT ID from [{AdminSchema}].IntegrationTaskStatus WHERE IntegrationID=@IntegrationID AND  cast(Integration_Runtime as date) = cast(getdate() as date) AND IntegrationType = @IntegrationType)");
                        sql.AppendLine("BEGIN");
                        sql.AppendLine($"UPDATE [{AdminSchema}].IntegrationTaskStatus SET Executed = 1,Integration_Last_Runtime=getdate(),Integration_Last_Run_Status='2' WHERE IntegrationID=@IntegrationID AND cast(Integration_Runtime as date) = cast(getdate() as date)  AND IntegrationType = @IntegrationType");
                        sql.AppendLine("end");
                        sql.AppendLine("SELECT 0");
                    }
                    else
                    {
                        sql.AppendLine($"IF EXISTS (SELECT ID from [{AdminSchema}].IntegrationTaskStatus WHERE IntegrationID=@IntegrationID AND  cast(Integration_Runtime as date) = cast(getdate() as date) AND IntegrationType = @IntegrationType)");
                        sql.AppendLine("BEGIN");
                        sql.AppendLine($"UPDATE [{AdminSchema}].IntegrationTaskStatus SET Executed = 1,Integration_Last_Runtime=getdate(),Integration_Last_Run_Status='1' WHERE IntegrationID=@IntegrationID AND cast(Integration_Runtime as date) = cast(getdate() as date)  AND IntegrationType = @IntegrationType");
                        sql.AppendLine("end");
                        sql.AppendLine("SELECT 0");
                    }
                }
                else
                {
                    sql.AppendLine($"IF NOT EXISTS (SELECT ID FROM [{AdminSchema}].IntegrationTaskStatus WHERE IntegrationID=@IntegrationID AND cast(Integration_Runtime as date) = cast(getdate() as date) AND IntegrationType = @IntegrationType)");
                    sql.AppendLine("BEGIN");
                    sql.AppendLine($"INSERT INTO [{AdminSchema}].IntegrationTaskStatus (IntegrationID,Integration_Runtime,Integration_Last_Runtime,Integration_Last_Run_Status,Executed,IntegrationType) VALUES (@IntegrationID,@RunDate,getdate(),'0',0, @IntegrationType)");
                    sql.AppendLine("SELECT 0");
                    sql.AppendLine("END");
                    sql.AppendLine("ELSE BEGIN");
                    sql.AppendLine("SELECT 1");
                    sql.AppendLine("END");
                }

                using (SqlConnection connection = new SqlConnection(strConnection))
                {
                    SqlCommand sqlcmd = new SqlCommand(sql.ToString(), connection);
                    connection.Open();
                    sqlcmd.Parameters.Add(new SqlParameter("@IntegrationType", IntegrationType));
                    sqlcmd.Parameters.Add(new SqlParameter("@IntegrationID", IntegrationID));
                    sqlcmd.Parameters.Add(new SqlParameter("@RunDate", RunDate));
                    sqlcmd.CommandType = CommandType.Text;
                    object obj = sqlcmd.ExecuteScalar();
                    if (obj != DBNull.Value)
                    {
                        IsExist = Convert.ToBoolean(obj);
                    }
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                StringBuilder strerrorMsg = new StringBuilder();
                strerrorMsg.AppendLine(ex.Message);
                strerrorMsg.AppendLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    strerrorMsg.AppendLine(ex.InnerException.Message);
                    strerrorMsg.AppendLine(ex.InnerException.StackTrace);
                }
            }
            return IsExist;
        }
        #endregion

    }

    public class NodeCollection
    {
        public List<FieldCollection> MappingFieldCollection { get; set; }
    }
    public class FieldCollection
    {
        public string HeaderFieldName { get; set; }
        public string TableName { get; set; }
        public string FieldValue { get; set; }
        public bool IsIdentificationField { get; set; }
        public string HeaderFieldType { get; set; }
        public string HeaderFieldValue { get; set; }
        public string DetailFieldName { get; set; }
        public string DetailFieldType { get; set; }
        public string DetailFieldValue { get; set; }
        public string ColumnName { get; set; }
        public int? Length { get; set; }
        public bool? MinValue { get; set; }
        public bool? MaxValue { get; set; }
        public int? Scale { get; set; }
        public int? Precision { get; set; }
        public bool? Mandatory { get; set; }



    }
    public class AppointmentData
    {
        public object ID { get; set; }
        public string Subject { get; set; }
        public DateTime StartDate { get; set; }
        public string RecurrenceRule { get; set; }
        public Enums.RecurrenceState RecurrenceState { get; set; }
    }

}
