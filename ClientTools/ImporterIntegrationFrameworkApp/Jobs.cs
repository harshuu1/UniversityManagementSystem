
using ClosedXML.Excel;
using Dapper;
using Entities.Enums;
using Entities.Models.RuleCriteria;
using ExcelDataReader;
using GraphQL;
using GraphQL.Client.Http;
using ImporterIntegrationFrameworkApp.Classes;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Renci.SshNet;
using RestSharp;
using System.Data;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Telerik.Web.UI;
using Telerik.Windows.Documents.Spreadsheet.Model;
using ValidationResult = ImporterIntegrationFrameworkApp.Classes.ValidationResult;
using NodeCollection = ImporterIntegrationFrameworkApp.Classes.NodeCollection;
using static ImporterIntegrationFrameworkApp.Program;
using static Telerik.Web.UI.OrgChartStyles;
using Formatting = Newtonsoft.Json.Formatting;
using Path = System.IO.Path;
namespace ImporterIntegrationFrameworkApp
{
    // Enums defined in this file (not optional)
    public enum AuthenticationType
    {
        NoAuth = 0,           // No authentication
        APIKey = 1,
        UserNamePassword = 2,
        OAUTH = 3,
        BasicAuth = 4
    }

    public enum RESTPullAPIParameterType
    {
        HeaderParameter,
        URLParameter
    }

    public enum EnumRequestParameterType
    {
        URLParameter = 0,
        HeaderParameter = 1,
        BodyParameter = 2,
        GraphQL = 3
    }

    public class JobsManager
    {
        #region OLD SYNTAX
        //public static List<CommonIntegrationData> GetIntegrationsToExecute(IntegrationType iType, DateTime asOfTime, string[] args, string connectionString)
        //{
        //    List<CommonIntegrationData> lstCommonIntegrationData = new List<CommonIntegrationData>();
        //    string strReadWriteConnectionString = connectionString; // or use separate if needed
        //    string strCustomerID = "1";

        //    try
        //    {
        //        switch (iType)
        //        {
        //            case IntegrationType.File:
        //                DataTable dtHeaderData = GetIntegrationFrameworkHeaderData(connectionString, 0, true);
        //                if (dtHeaderData != null && dtHeaderData.Rows.Count > 0)
        //                {
        //                    for (int i = 0; i < dtHeaderData.Rows.Count; i++)
        //                    {
        //                        Appointment objAppointment = IntegrationTask.GetSingleIntegrationAppointment(dtHeaderData.Rows[i]);

        //                        if (objAppointment.RecurrenceState == RecurrenceState.Master)
        //                        {
        //                            RecurrenceRule parsedRule;
        //                            RecurrenceRule.TryParse(objAppointment.RecurrenceRule.ToString(), out parsedRule);
        //                            if (parsedRule.Occurrences.Any(p => p.Date == DateTime.Now.Date))
        //                            {
        //                                DateTime dtStartDate = Convert.ToDateTime(dtHeaderData.Rows[i]["StartDate"]);
        //                        if (DateTime.Now.TimeOfDay >= dtStartDate.TimeOfDay)
        //                        {
        //                            CommonIntegrationData objCommonIntegrationData = new CommonIntegrationData();
        //                            objCommonIntegrationData.strConnection = connectionString;
        //                            objCommonIntegrationData.strCustomerID = strCustomerID;
        //                            objCommonIntegrationData.IntegrationFrameworkHeaderID = Convert.ToInt32(dtHeaderData.Rows[i]["IntegrationFrameworkHeaderID"]);
        //                            lstCommonIntegrationData.Add(objCommonIntegrationData);
        //                        }
        //                            }
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    Console.WriteLine("No File Pull Integration Header Data......");
        //                }
        //                break;
        //        }
        //    }
        //    catch (Exception exp)
        //    {
        //        ExceptionWriter.WriteLogEntry($"Create Connection Exception {exp.Message}");
        //        StringBuilder strerrorMsg = new StringBuilder();
        //        strerrorMsg.AppendLine(exp.Message);
        //        strerrorMsg.AppendLine(exp.StackTrace);
        //        if (exp.InnerException != null)
        //        {
        //            strerrorMsg.AppendLine(exp.InnerException.Message);
        //            strerrorMsg.AppendLine(exp.InnerException.StackTrace);
        //        }
        //        IntegrationTask.InsertIntegrationLog(strReadWriteConnectionString, 0, strerrorMsg.ToString(), string.Empty);
        //    }

        //    return lstCommonIntegrationData;
        //}
        #endregion
        public static List<CommonIntegrationData> GetIntegrationsToExecute(
        IntegrationType iType, DateTime asOfTime, string[] args, string connectionString)
        {
            List<CommonIntegrationData> lstCommonIntegrationData = new List<CommonIntegrationData>();
            string strReadWriteConnectionString = connectionString;
            string strCustomerID = "1";

            try
            {
                switch (iType)
                {
                    case IntegrationType.File:
                        DataTable dtHeaderData = GetIntegrationFrameworkHeaderData(connectionString, 0, true);
                        if (dtHeaderData != null && dtHeaderData.Rows.Count > 0)
                        {
                            foreach (DataRow row in dtHeaderData.Rows)
                            {
                                var objAppointment = IntegrationTask.GetSingleIntegrationAppointment(row);
                                if (!string.IsNullOrEmpty(objAppointment.RecurrenceRule))
                                {
                                    if (objAppointment.RecurrenceState == Enums.RecurrenceState.Master)
                                    // if (objAppointment.RecurrenceState == "Master")
                                    {
                                        RecurrenceRule parsedRule;
                                        RecurrenceRule.TryParse(objAppointment.RecurrenceRule.ToString(), out parsedRule);
                                        if (parsedRule.Occurrences.Any(p => p.Date == DateTime.Now.Date))
                                        {
                                            DateTime dtStartDate = Convert.ToDateTime(row["StartDate"]);
                                            if (DateTime.Now.TimeOfDay >= dtStartDate.TimeOfDay)
                                            {
                                                CommonIntegrationData objCommonIntegrationData = new CommonIntegrationData();
                                                objCommonIntegrationData.strConnection = connectionString;
                                                objCommonIntegrationData.strCustomerID = strCustomerID;
                                                objCommonIntegrationData.IntegrationFrameworkHeaderID = Convert.ToInt32(row["ID"]);
                                                lstCommonIntegrationData.Add(objCommonIntegrationData);
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        #region Dhurv code
                        //if (dtHeaderData != null && dtHeaderData.Rows.Count > 0)
                        //{
                        //    for (int i = 0; i < dtHeaderData.Rows.Count; i++)
                        //    {
                        //        var integrationAppointment = IntegrationTask.GetSingleIntegrationAppointment(dtHeaderData.Rows[i]);
                        //        // Map to our Core-friendly appointment
                        //        AppointmentCore objAppointment = new AppointmentCore
                        //        {
                        //            StartDate = Convert.ToDateTime(dtHeaderData.Rows[i]["StartDate"]),
                        //            EndDate = Convert.ToDateTime(dtHeaderData.Rows[i]["EndDate"]), // or use EndDate column if exists
                        //            RecurrenceRule = Convert.ToString(dtHeaderData.Rows[i]["RecurrenceRuleForProcess"]),
                        //            IsMaster = !string.IsNullOrEmpty(Convert.ToString(dtHeaderData.Rows[i]["RecurrenceRuleForProcess"]))
                        //        };
                        //        ////RecurrenceRule
                        //        if (objAppointment.IsMaster)
                        //        {
                        //            #region OLD Parse recurrence rule using Ical.Net 
                        //            //var calendarEvent = new CalendarEvent
                        //            //{
                        //            //    Start = new CalDateTime(objAppointment.StartDate),
                        //            //    RecurrenceRules = new List<Ical.Net.DataTypes.RecurrencePattern>()
                        //            //};
                        //            #endregion

                        //            var calendarEvent = new CalendarEvent
                        //            {
                        //                Start = new CalDateTime(objAppointment.StartDate),
                        //                End = new CalDateTime(objAppointment.EndDate), // Optional, but recommended
                        //                RecurrenceRules = new List<Ical.Net.DataTypes.RecurrencePattern>
                        //                 {
                        //                     new Ical.Net.DataTypes.RecurrencePattern(Ical.Net.FrequencyType.Daily)
                        //                     {
                        //                         Interval = 1,
                        //                         ByDay = new List<Ical.Net.DataTypes.WeekDay>
                        //                         {
                        //                             new Ical.Net.DataTypes.WeekDay(DayOfWeek.Monday),
                        //                             new Ical.Net.DataTypes.WeekDay(DayOfWeek.Tuesday),
                        //                             new Ical.Net.DataTypes.WeekDay(DayOfWeek.Wednesday),
                        //                             new Ical.Net.DataTypes.WeekDay(DayOfWeek.Thursday),
                        //                             new Ical.Net.DataTypes.WeekDay(DayOfWeek.Friday),
                        //                             new Ical.Net.DataTypes.WeekDay(DayOfWeek.Saturday),
                        //                             new Ical.Net.DataTypes.WeekDay(DayOfWeek.Sunday)
                        //                         }
                        //                     }
                        //                 }
                        //            };
                        //            #region Old Code 
                        //            //if (!string.IsNullOrWhiteSpace(objAppointment.RecurrenceRule))
                        //            //{
                        //            //    var recur = new Ical.Net.DataTypes.RecurrencePattern(objAppointment.RecurrenceRule);
                        //            //    calendarEvent.RecurrenceRules.Add(recur);
                        //            //}
                        //            #endregion
                        //            if (!string.IsNullOrWhiteSpace(objAppointment.RecurrenceRule))
                        //            {
                        //                var recur = new Ical.Net.DataTypes.RecurrencePattern(Ical.Net.FrequencyType.Daily)
                        //                {
                        //                    Interval = 1,
                        //                    ByDay = new List<Ical.Net.DataTypes.WeekDay>
                        //                     {
                        //                         new Ical.Net.DataTypes.WeekDay(DayOfWeek.Monday),
                        //                         new Ical.Net.DataTypes.WeekDay(DayOfWeek.Tuesday),
                        //                         new Ical.Net.DataTypes.WeekDay(DayOfWeek.Wednesday),
                        //                         new Ical.Net.DataTypes.WeekDay(DayOfWeek.Thursday),
                        //                         new Ical.Net.DataTypes.WeekDay(DayOfWeek.Friday),
                        //                         new Ical.Net.DataTypes.WeekDay(DayOfWeek.Saturday),
                        //                         new Ical.Net.DataTypes.WeekDay(DayOfWeek.Sunday)
                        //                     }

                        //                };

                        //                calendarEvent.RecurrenceRules.Add(recur);
                        //            }

                        //            // Check if the event occurs today
                        //            //var startPeriod = new CalDateTime(asOfTime.Date);

                        //            //if you want UTC
                        //            //var startPeriod = new CalDateTime(asOfTime.Date.ToUniversalTime());

                        //            var startPeriod = new CalDateTime(DateTime.SpecifyKind(asOfTime.Date, DateTimeKind.Unspecified));

                        //            // Get all occurrences starting from today
                        //            var occurrences = calendarEvent.GetOccurrences(startPeriod);

                        //            // Manually filter occurrences to today's date
                        //            var todayOccurrences = occurrences
                        //                .Where(o => o.Period.StartTime.Value.Date == asOfTime.Date);

                        //            foreach (var occurrence in todayOccurrences)
                        //            {
                        //                if (asOfTime.TimeOfDay >= objAppointment.StartDate.TimeOfDay)
                        //                {
                        //                    CommonIntegrationData objCommonIntegrationData = new CommonIntegrationData
                        //                    {
                        //                        strConnection = connectionString,
                        //                        strCustomerID = strCustomerID,
                        //                        //IntegrationFrameworkHeaderID = 141
                        //                        IntegrationFrameworkHeaderID = Convert.ToInt32(dtHeaderData.Rows[i]["ID"])
                        //                    };
                        //                    lstCommonIntegrationData.Add(objCommonIntegrationData);
                        //                }
                        //            }
                        //        }
                        //    }
                        //}
                        //else
                        //{
                        //    Console.WriteLine("No File Pull Integration Header Data......");
                        //}
                        #endregion

                        break;

                    #region Harshawardhan Code

                    case IntegrationType.RestGet:
                        DataTable dtRestPullHeaderData = IntegrationTask.GetRESTPullIntegrationFrameworkHeaderData(connectionString, 0, true);
                        if (dtRestPullHeaderData != null && dtRestPullHeaderData.Rows.Count > 0)
                        {
                            Console.WriteLine("Getting REST Pull Integration Header Data......");
                            foreach (DataRow row in dtRestPullHeaderData.Rows)
                            {
                                var objAppointment = IntegrationTask.GetSingleIntegrationAppointment(row);
                                if (!string.IsNullOrEmpty(objAppointment.RecurrenceRule))
                                {
                                    if (objAppointment.RecurrenceState == Enums.RecurrenceState.Master)
                                    {
                                        RecurrenceRule parsedRule;
                                        RecurrenceRule.TryParse(objAppointment.RecurrenceRule.ToString(), out parsedRule);
                                        if (parsedRule.Occurrences.Any(p => p.Date == DateTime.Now.Date))
                                        {
                                            if (row["StartDate"] != DBNull.Value)
                                            {
                                                DateTime dtStartDate = Convert.ToDateTime(row["StartDate"]);
                                                if (DateTime.Now.TimeOfDay >= dtStartDate.TimeOfDay)
                                                {
                                                    CommonIntegrationData objCommonIntegrationData = new CommonIntegrationData();
                                                    objCommonIntegrationData.strConnection = connectionString;
                                                    objCommonIntegrationData.strCustomerID = strCustomerID;
                                                    objCommonIntegrationData.HeaderID = Convert.ToInt32(row["ID"]);
                                                    lstCommonIntegrationData.Add(objCommonIntegrationData);
                                                }
                                            }
                                            else
                                            {
                                                // No StartDate - execute immediately
                                                CommonIntegrationData objCommonIntegrationData = new CommonIntegrationData();
                                                objCommonIntegrationData.strConnection = connectionString;
                                                objCommonIntegrationData.strCustomerID = strCustomerID;
                                                objCommonIntegrationData.HeaderID = Convert.ToInt32(row["ID"]);
                                                lstCommonIntegrationData.Add(objCommonIntegrationData);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    // No recurrence rule - execute immediately if time matches
                                    if (row["StartDate"] != DBNull.Value)
                                    {
                                        DateTime dtStartDate = Convert.ToDateTime(row["StartDate"]);
                                        if (DateTime.Now.TimeOfDay >= dtStartDate.TimeOfDay)
                                        {
                                            CommonIntegrationData objCommonIntegrationData = new CommonIntegrationData();
                                            objCommonIntegrationData.strConnection = connectionString;
                                            objCommonIntegrationData.strCustomerID = strCustomerID;
                                            objCommonIntegrationData.HeaderID = Convert.ToInt32(row["ID"]);
                                            lstCommonIntegrationData.Add(objCommonIntegrationData);
                                        }
                                    }
                                    else
                                    {
                                        // No StartDate - execute immediately
                                        CommonIntegrationData objCommonIntegrationData = new CommonIntegrationData();
                                        objCommonIntegrationData.strConnection = connectionString;
                                        objCommonIntegrationData.strCustomerID = strCustomerID;
                                        objCommonIntegrationData.HeaderID = Convert.ToInt32(row["ID"]);
                                        lstCommonIntegrationData.Add(objCommonIntegrationData);
                                    }
                                }
                            }
                            Console.WriteLine("REST Pull Integration has been Completed Successfully.");
                        }
                        else
                        {
                            Console.WriteLine("No REST Pull Integration Header Data......");
                        }

                        break;
                    #endregion

                    #region RestPushIntegration
                    case IntegrationType.RestPush:
                        DataTable dtRestPushHeaderData = IntegrationTask.GetRESTPushIntegrationFrameworkHeaderData(connectionString, 0, true);
                        //dtRestPushHeaderData
                        if (dtRestPushHeaderData != null && dtRestPushHeaderData.Rows.Count > 0)
                        {
                            Console.WriteLine("Getting REST Push Integration Header Data......");
                            foreach (DataRow row in dtRestPushHeaderData.Rows)

                            {
                                var objAppointment = IntegrationTask.GetSingleIntegrationAppointment(row);

                                if (!string.IsNullOrEmpty(objAppointment.RecurrenceRule))
                                {
                                    if (objAppointment.RecurrenceState == Enums.RecurrenceState.Master)
                                    {
                                        RecurrenceRule parsedRule;
                                        RecurrenceRule.TryParse(objAppointment.RecurrenceRule.ToString(), out parsedRule);
                                        if (parsedRule.Occurrences.Any(p => p.Date == DateTime.Now.Date))
                                        {
                                            if (row["StartDate"] != DBNull.Value)
                                            {
                                                DateTime dtStartDate = Convert.ToDateTime(row["StartDate"]);
                                                if (DateTime.Now.TimeOfDay >= dtStartDate.TimeOfDay)
                                                {
                                                    CommonIntegrationData objCommonIntegrationData = new CommonIntegrationData();
                                                    objCommonIntegrationData.strConnection = connectionString;
                                                    objCommonIntegrationData.strCustomerID = strCustomerID;
                                                    objCommonIntegrationData.IntegrationFrameworkHeaderID = Convert.ToInt32(row["ID"]);
                                                    lstCommonIntegrationData.Add(objCommonIntegrationData);
                                                }
                                            }
                                            else
                                            {
                                                // No StartDate - execute immediately
                                                CommonIntegrationData objCommonIntegrationData = new CommonIntegrationData();
                                                objCommonIntegrationData.strConnection = connectionString;
                                                objCommonIntegrationData.strCustomerID = strCustomerID;
                                                objCommonIntegrationData.IntegrationFrameworkHeaderID = Convert.ToInt32(row["ID"]);
                                                lstCommonIntegrationData.Add(objCommonIntegrationData);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    // No recurrence rule - execute immediately if time matches
                                    if (row["StartDate"] != DBNull.Value)
                                    {
                                        DateTime dtStartDate = Convert.ToDateTime(row["StartDate"]);
                                        if (DateTime.Now.TimeOfDay >= dtStartDate.TimeOfDay)
                                        {
                                            CommonIntegrationData objCommonIntegrationData = new CommonIntegrationData();
                                            objCommonIntegrationData.strConnection = connectionString;
                                            objCommonIntegrationData.strCustomerID = strCustomerID;
                                            objCommonIntegrationData.IntegrationFrameworkHeaderID = Convert.ToInt32(row["ID"]);
                                            lstCommonIntegrationData.Add(objCommonIntegrationData);
                                        }
                                    }
                                    else
                                    {
                                        // No StartDate - execute immediately
                                        CommonIntegrationData objCommonIntegrationData = new CommonIntegrationData();
                                        objCommonIntegrationData.strConnection = connectionString;
                                        objCommonIntegrationData.strCustomerID = strCustomerID;
                                        objCommonIntegrationData.IntegrationFrameworkHeaderID = Convert.ToInt32(row["ID"]);
                                        lstCommonIntegrationData.Add(objCommonIntegrationData);
                                    }
                                }
                            }

                            Console.WriteLine("REST Push Integration has been Completed Successfully.");
                        }
                        else
                        {
                            Console.WriteLine("No REST Push Integration Header Data......");
                        }
                        break;

                    #region XmlFileIntegration
                    case IntegrationType.XmlFile:
                        DataTable dtXMLFileHeaderData = GetXMLFileIntegrationFrameworkHeaderData(strReadWriteConnectionString, 0, true);

                        if (dtXMLFileHeaderData != null && dtXMLFileHeaderData.Rows.Count > 0)
                        {
                            foreach (DataRow row in dtXMLFileHeaderData.Rows)
                            {
                                var objAppointment = IntegrationTask.GetSingleIntegrationAppointment(row);

                                if (objAppointment.RecurrenceState == Enums.RecurrenceState.Master)
                                {
                                    RecurrenceRule parsedRule;
                                    RecurrenceRule.TryParse(objAppointment.RecurrenceRule.ToString(), out parsedRule);

                                    if (parsedRule.Occurrences.Any(p => p.Date == DateTime.Now.Date))
                                    {
                                        DateTime dtStartDate = Convert.ToDateTime(row["StartDate"]);
                                        if (DateTime.Now.TimeOfDay >= dtStartDate.TimeOfDay)
                                        {
                                            CommonIntegrationData objCommonIntegrationData = new CommonIntegrationData();
                                            objCommonIntegrationData.strConnection = connectionString;
                                            objCommonIntegrationData.strCustomerID = strCustomerID;
                                            objCommonIntegrationData.IntegrationFrameworkHeaderID = Convert.ToInt32(row["ID"]);
                                            lstCommonIntegrationData.Add(objCommonIntegrationData);
                                        }
                                    }
                                }

                            }
                            #region iCAL.Net Code for recurrence
                            //for (int i = 0; i < dtXMLFileHeaderData.Rows.Count; i++)
                            //{
                            //    var integrationAppointment = IntegrationTask.GetSingleIntegrationAppointment(dtXMLFileHeaderData.Rows[i]);
                            //    // Map to our Core-friendly appointment
                            //    AppointmentCore objAppointment = new AppointmentCore
                            //    {
                            //        StartDate = Convert.ToDateTime(dtXMLFileHeaderData.Rows[i]["StartDate"]),
                            //        //EndDate = Convert.ToDateTime(dtXMLFileHeaderData.Rows[i]["LastRun"]), // or use EndDate column if exists
                            //        RecurrenceRule = Convert.ToString(dtXMLFileHeaderData.Rows[i]["RecurrenceRuleForProcess"]),
                            //        IsMaster = !string.IsNullOrEmpty(Convert.ToString(dtXMLFileHeaderData.Rows[i]["RecurrenceRuleForProcess"]))
                            //    };
                            ////RecurrenceRule
                            //if (objAppointment.IsMaster)
                            //{
                            //    #region OLD Parse recurrence rule using Ical.Net 
                            //    //var calendarEvent = new CalendarEvent
                            //    //{
                            //    //    Start = new CalDateTime(objAppointment.StartDate),
                            //    //    RecurrenceRules = new List<Ical.Net.DataTypes.RecurrencePattern>()
                            //    //};
                            //    #endregion
                            //    var calendarEvent = new CalendarEvent
                            //    {
                            //        Start = new CalDateTime(objAppointment.StartDate),
                            //        //End = new CalDateTime(objAppointment.EndDate), // Optional, but recommended
                            //        RecurrenceRules = new List<Ical.Net.DataTypes.RecurrencePattern>
                            //          {
                            //              new Ical.Net.DataTypes.RecurrencePattern(Ical.Net.FrequencyType.Daily)
                            //              {
                            //                  Interval = 1,
                            //                  ByDay = new List<Ical.Net.DataTypes.WeekDay>
                            //                  {
                            //                      new Ical.Net.DataTypes.WeekDay(DayOfWeek.Monday),
                            //                      new Ical.Net.DataTypes.WeekDay(DayOfWeek.Tuesday),
                            //                      new Ical.Net.DataTypes.WeekDay(DayOfWeek.Wednesday),
                            //                      new Ical.Net.DataTypes.WeekDay(DayOfWeek.Thursday),
                            //                      new Ical.Net.DataTypes.WeekDay(DayOfWeek.Friday),
                            //                      new Ical.Net.DataTypes.WeekDay(DayOfWeek.Saturday),
                            //                      new Ical.Net.DataTypes.WeekDay(DayOfWeek.Sunday)
                            //                  }
                            //              }
                            //          }
                            //    };
                            //    #region Old Code 
                            //    //if (!string.IsNullOrWhiteSpace(objAppointment.RecurrenceRule))
                            //    //{
                            //    //    var recur = new Ical.Net.DataTypes.RecurrencePattern(objAppointment.RecurrenceRule);
                            //    //    calendarEvent.RecurrenceRules.Add(recur);
                            //    //}
                            //    #endregion
                            //    if (!string.IsNullOrWhiteSpace(objAppointment.RecurrenceRule))
                            //    {
                            //        var recur = new Ical.Net.DataTypes.RecurrencePattern(Ical.Net.FrequencyType.Daily)
                            //        {
                            //            Interval = 1,
                            //            ByDay = new List<Ical.Net.DataTypes.WeekDay>
                            //              {
                            //                  new Ical.Net.DataTypes.WeekDay(DayOfWeek.Monday),
                            //                  new Ical.Net.DataTypes.WeekDay(DayOfWeek.Tuesday),
                            //                  new Ical.Net.DataTypes.WeekDay(DayOfWeek.Wednesday),
                            //                  new Ical.Net.DataTypes.WeekDay(DayOfWeek.Thursday),
                            //                  new Ical.Net.DataTypes.WeekDay(DayOfWeek.Friday),
                            //                  new Ical.Net.DataTypes.WeekDay(DayOfWeek.Saturday),
                            //                  new Ical.Net.DataTypes.WeekDay(DayOfWeek.Sunday)
                            //              }
                            //        };

                            //        calendarEvent.RecurrenceRules.Add(recur);
                            //    }

                            //    // Check if the event occurs today
                            //    //var startPeriod = new CalDateTime(asOfTime.Date);

                            //    //if you want UTC
                            //    //var startPeriod = new CalDateTime(asOfTime.Date.ToUniversalTime());

                            //    var startPeriod = new CalDateTime(DateTime.SpecifyKind(asOfTime.Date, DateTimeKind.Unspecified));

                            //    // Get all occurrences starting from today
                            //    var occurrences = calendarEvent.GetOccurrences(startPeriod);

                            //    // Manually filter occurrences to today's date
                            //    var todayOccurrences = occurrences
                            //        .Where(o => o.Period.StartTime.Value.Date == asOfTime.Date);

                            //    foreach (var occurrence in todayOccurrences)
                            //    {
                            //        if (asOfTime.TimeOfDay >= objAppointment.StartDate.TimeOfDay)
                            //        {
                            //CommonIntegrationData objCommonIntegrationData = new CommonIntegrationData
                            //    {
                            //        strConnection = connectionString,
                            //        strCustomerID = strCustomerID,
                            //        //IntegrationFrameworkHeaderID = 8
                            //        IntegrationFrameworkHeaderID = Convert.ToInt32(dtXMLFileHeaderData.Rows[i]["IntegrationFrameworkHeaderID"])
                            //    };
                            //    lstCommonIntegrationData.Add(objCommonIntegrationData);
                            //        }
                            //    }


                            //}
                            //}
                            #endregion
                        }
                        else
                        {
                            // Console.WriteLine("No XML File Pull Integration Header Data......");
                            var ex = new Exception("No XML File Pull Integration Header Data found. Process cannot continue.");
                            LogSqlException(ex, tableName: "XmlIntegrationHeader");
                        }
                        break;
                        #endregion
                }
            }
            catch (Exception exp)
            {
                ExceptionWriter.WriteLogEntry($"Create Connection Exception {exp.Message}");
                StringBuilder strerrorMsg = new StringBuilder();
                strerrorMsg.AppendLine(exp.Message);
                strerrorMsg.AppendLine(exp.StackTrace);
                if (exp.InnerException != null)
                {
                    strerrorMsg.AppendLine(exp.InnerException.Message);
                    strerrorMsg.AppendLine(exp.InnerException.StackTrace);
                }
                IntegrationTask.InsertIntegrationLog(strReadWriteConnectionString, 0, strerrorMsg.ToString(), string.Empty);
                LogSqlException(exp);
            }

            return lstCommonIntegrationData;
        }
        private static DataTable GetIntegrationFrameworkHeaderData(string strConnection, int IntegrationFrameworkHeaderID, bool IntegrationsToExecute = false)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            // IntegrationFrameworkHeaderID = 1;
            var errors = new List<ErrorLog>();
            var dt = new DataTable();
            try
            {
                string strQuery = $@"SELECT * FROM [{AdminSchema}].FileIntegrationHeader WHERE 1 = 1 AND ISNULL(TaskEnabled, 0) = 1";

                if (IntegrationFrameworkHeaderID > 0)
                {
                    strQuery += " AND ID = @ID";
                }

                if (IntegrationsToExecute)
                {
                    strQuery += $" AND ID NOT IN (" +
                                $"SELECT IntegrationID FROM [{AdminSchema}].IntegrationTaskStatus " +
                                $"WHERE IntegrationType = '{IntegrationTypeHelper.IntegrationTypeDataValueMapping[IntegrationType.File]}' " +
                                "AND (Integration_Last_Run_Status = 0 OR Integration_Last_Run_Status = 2) " +
                                "AND CAST(Integration_Last_Runtime AS DATE) <> CAST(GETDATE() AS DATE))";
                }

                using (var connection = new SqlConnection(strConnection))
                {
                    connection.Open();

                    var parameters = new DynamicParameters();
                    if (IntegrationFrameworkHeaderID > 0)
                    {
                        parameters.Add("@ID", IntegrationFrameworkHeaderID);
                    }

                    // Use Query or QueryAsync depending on your needs
                    //var dt1 = connection.Query(strQuery.Trim(), parameters).ToList();

                    // If you specifically want a DataTable:

                    using (var reader = connection.ExecuteReader(strQuery.Trim(), parameters))
                    {
                        dt.Load(reader);
                    }
                }

                //using (SqlConnection connection = new SqlConnection(strConnection))
                //{
                //    SqlCommand sqlcmd = new SqlCommand(strQuery, connection);
                //    if (IntegrationFrameworkHeaderID > 0)
                //    {
                //        sqlcmd.Parameters.Add(new SqlParameter("@IntegrationFrameworkHeaderID", IntegrationFrameworkHeaderID));
                //    }

                //    sqlcmd.CommandType = CommandType.Text;
                //    sqlcmd.CommandText = strQuery.Trim();
                //    sqlcmd.CommandTimeout = 0;

                //    using (SqlDataAdapter adapter = new SqlDataAdapter(sqlcmd))
                //    {
                //        adapter.Fill(dt);
                //    }
                //}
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
                // ✅ Add Serilog logging
                Serilog.Log.Error(ex,
                    "❌ Exception in GetIntegrationFrameworkHeaderData | HeaderID: {IntegrationFrameworkHeaderID} | Error: {ErrorMessage}",
                    IntegrationFrameworkHeaderID,
                    strerrorMsg.ToString()
                );
                IntegrationTask.InsertIntegrationLog(strConnection, IntegrationFrameworkHeaderID, strerrorMsg.ToString(), "GetIntegrationFrameworkHeaderData");
                ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());

            }

            return dt;
        }
        public static bool IsAnyJobRunning(IntegrationType iType, int maxParallelJobs, string connectionString)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            string ConfigSchema = DatabaseSchema.config.ToString();
            string AppSchema = DatabaseSchema.app.ToString();
            //#region OnPremise
            //string strReadOnlyConnectionString = string.Empty;
            //string strReadWriteConnectionString = string.Empty;
            string strCustomerID = string.Empty;
            //SqlConnection objSqlConnection = null;
            //SqlCommand objSqlCommand = null;
            //SqlDataAdapter objSqlDataAdapter = null;
            try
            {
                //objSqlConnection = new SqlConnection(connectionString);
                //objSqlCommand = new SqlCommand();
                //objSqlConnection.Open();
                //objSqlCommand.Connection = objSqlConnection;
                //objSqlCommand.CommandTimeout = 0;
                //var strSQL = $" select ID from IntegrationTaskStatus where ISNULL(IntegrationTaskStatus.Integration_Last_Run_Status,0) = 0 and IntegrationTaskStatus.IntegrationType = '{IntegrationTypeHelper.IntegrationTypeDataValueMapping[iType]}' ";

                //objSqlCommand.CommandType = CommandType.Text;
                //objSqlCommand.CommandText = strSQL;
                //DataSet da = new DataSet();
                //objSqlDataAdapter = new SqlDataAdapter(objSqlCommand);
                //objSqlDataAdapter.Fill(da);
                //return (da.Tables[0].Rows.Count > maxParallelJobs);

                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query with parameterization (safer than string interpolation)
                    var sql = $@"
                                SELECT ID
                                FROM [{AdminSchema}].IntegrationTaskStatus
                                WHERE ISNULL(Integration_Last_Run_Status, 0) = 0
                                  AND IntegrationType = @IntegrationType";

                    // Use a parameter instead of string interpolation
                    var parameters = new { IntegrationType = IntegrationTypeHelper.IntegrationTypeDataValueMapping[iType] };

                    // Execute query and get all matching rows
                    var rows = connection.Query(sql, parameters).ToList();

                    // Return boolean check
                    return rows.Count > maxParallelJobs;
                }

            }

            catch (Exception exp)
            {
                StringBuilder strerrorMsg = new StringBuilder();
                strerrorMsg.AppendLine(exp.Message);
                strerrorMsg.AppendLine(exp.StackTrace);
                if (exp.InnerException != null)
                {
                    strerrorMsg.AppendLine(exp.InnerException.Message);
                    strerrorMsg.AppendLine(exp.InnerException.StackTrace);
                }
                IntegrationTask.InsertIntegrationLog(connectionString, 0, strerrorMsg.ToString(), string.Empty);
                return true;
            }
            //finally
            //{
            //    if (objSqlDataAdapter != null)
            //    {
            //        objSqlDataAdapter.Dispose();
            //        objSqlDataAdapter = null;
            //    }
            //    if (objSqlCommand != null)
            //    {
            //        objSqlCommand.Dispose();
            //        objSqlCommand = null;
            //    }
            //    if (objSqlConnection != null)
            //    {
            //        objSqlConnection.Close();
            //        objSqlConnection.Dispose();
            //        objSqlConnection = null;
            //    }
            //}

        }
        public static void ProcessIntegrations(IntegrationType iType, List<CommonIntegrationData> integrations, int maxJobsInParallel = 3)
        {
            var commandToExecute = IntegrationActionMapping[iType];
            integrations = integrations ?? new List<CommonIntegrationData>();

            //var x2 = IntegrationType.File | IntegrationType.XmlFile;
            //switch (iType)
            //{
            //    case IntegrationType.File:
            //        if ((x2 & IntegrationType.File) == IntegrationType.File)
            //        {
            //            // do something
            //        }
            //        commandToExecute = ProcessFile;
            //        break;
            //    case IntegrationType.XmlFile:
            //        break;
            //    case IntegrationType.RestGet:
            //        break;
            //    case IntegrationType.RestPost:
            //        break;
            //    case IntegrationType.Soap:
            //        break;
            //}
            Parallel.ForEach(integrations, new ParallelOptions() { MaxDegreeOfParallelism = maxJobsInParallel },
                                x =>
                                {
                                    try
                                    {
                                        commandToExecute(x);
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                        string GetFullExceptionMessage(Exception exception)
                                        {
                                            if (exception == null) return string.Empty;
                                            return exception.Message + (exception.InnerException != null ? " --> " + GetFullExceptionMessage(exception.InnerException) : "");
                                        }

                                        Serilog.Log.Error(ex, "Exception in {Method} | RequestId: {RequestId} | Full Exception: {FullException}",
                                                     MethodBase.GetCurrentMethod()?.Name ?? "UnknownMethod",

                                                     GetFullExceptionMessage(ex));
                                        Console.WriteLine($"Error occurred: {ex.Message}");
                                        Console.WriteLine(ex.StackTrace);
                                    }
                                }
                            );


            //var integrationsProcessed = 0;
            //do
            //{
            //    var integrationsToProcess = integrations
            //        .Skip(integrationsProcessed)
            //        .Take(maxJobsInParallel);
            //    // Parallel.ForEach waits for all the items in the batch to finish executing.
            //    // Use Task.Run with a collection instead
            //    // https://stackoverflow.com/questions/15136542/parallel-foreach-with-asynchronous-lambda
            //    Parallel.ForEach(integrationsToProcess, x => commandToExecute(x));


            //    integrationsProcessed += integrationsToProcess.Count();
            //} while (integrationsProcessed < integrations.Count);
        }
        //private static DataTable GetIntegrationFrameworkHeaderData(string strConnection, int IntegrationFrameworkHeaderID, bool IntegrationsToExecute = false)
        //{
        //    var errors = new List<ErrorLog>();
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //        string strQuery = @"select * from FileIntegrationFrameworkHeader where 1 = 1 AND ISNULL(TaskEnabled,0) = 1 ";
        //        if (IntegrationFrameworkHeaderID > 0)
        //        {
        //            strQuery = strQuery + " and  IntegrationFrameworkHeaderID = @IntegrationFrameworkHeaderID";
        //        }
        //        if (IntegrationsToExecute)
        //        {
        //            strQuery = strQuery + $" and IntegrationFrameworkHeaderID not in (select IntegrationID from IntegrationTaskStatus where IntegrationType = '{IntegrationTypeHelper.IntegrationTypeDataValueMapping[IntegrationType.File]}' and (Integration_Last_Run_Status = 0 or Integration_Last_Run_Status = 2) and cast(Integration_Last_Runtime as date) <> CAST(GETDATE() as date) ) ";
        //        }
        //        using (SqlConnection connection = new SqlConnection(strConnection))
        //        {
        //            SqlCommand sqlcmd = new SqlCommand(strQuery, connection);
        //            connection.Open();
        //            if (IntegrationFrameworkHeaderID > 0)
        //            {
        //                sqlcmd.Parameters.Add(new SqlParameter("@IntegrationFrameworkHeaderID", IntegrationFrameworkHeaderID));
        //            }
        //            sqlcmd.CommandType = CommandType.Text;
        //            sqlcmd.CommandText = strQuery.Trim();
        //            sqlcmd.CommandTimeout = 0;
        //            using (SqlDataAdapter a = new SqlDataAdapter(sqlcmd))
        //            {
        //                a.Fill(dt);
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
        //        IntegrationTask.InsertIntegrationLog(strConnection, IntegrationFrameworkHeaderID, strerrorMsg.ToString(), "GetIntegrationFrameworkHeaderData");
        //        ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());
        //    }
        //    return dt;
        //}

        public static Dictionary<IntegrationType, Action<CommonIntegrationData>> IntegrationActionMapping = new Dictionary<IntegrationType, Action<CommonIntegrationData>>
        {
            { IntegrationType.File, ProcessFilePullIntegrationHeaderData  },
            { IntegrationType.XmlFile, ProcessXMLFilePullIntegrationHeaderData },
            { IntegrationType.RestGet, ProcessRESTPullIntegration },
            { IntegrationType.RestPush, ProcessRESTPushIntegration },
            //{ IntegrationType.Soap, ProcessSOAPPullIntegration },
        };

        #region FileIntegration
        private static void ProcessFilePullIntegrationHeaderData(CommonIntegrationData objCommonIntegrationData)
        {
            var result = false;
            var errors = new List<ErrorLog>();
            string qTransactionID = Guid.NewGuid().ToString();
            int userId = 0;

            DataTable dtHeaderData = GetIntegrationFrameworkHeaderData(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID);

            //  SINGLE header check

            if (dtHeaderData == null || dtHeaderData.Rows.Count == 0)
                return;

            //  Direction check
            int directionType = Convert.ToInt32(dtHeaderData.Rows[0]["DirectionType"]);

            // Convention: 1 = Inbound, 2 = Outbound
            if (directionType == 2)
            {
                ProcessFileOutbound(objCommonIntegrationData, dtHeaderData);
                return; //  stop inbound flow
            }

            //  INBOUND FLOW STARTS HERE
            try
            {
                if (!string.IsNullOrEmpty(objCommonIntegrationData.strCustomerID))
                {
                    Console.WriteLine("Process File Pull Integration (For CustomerID : " + objCommonIntegrationData.strCustomerID + ") : " + Convert.ToString(dtHeaderData.Rows[0]["Name"]));
                }
                else
                {
                    Console.WriteLine("Process File Pull Integration : " + Convert.ToString(dtHeaderData.Rows[0]["Name"]));
                }

                //List<Appointment> objAppointments = IntegrationTask.GetFileIntegration(dtHeaderData);
                //foreach (Appointment objAppointment in objAppointments)
                //{
                //    if (objAppointment.RecurrenceState == RecurrenceState.Master)
                //    {
                //        RecurrenceRule parsedRule;
                //        RecurrenceRule.TryParse(objAppointment.RecurrenceRule.ToString(), out parsedRule);
                //        if (parsedRule.Occurrences.Any(p => p.Date == DateTime.Now.Date))
                //        {
                //            DateTime dtStartDate = Convert.ToDateTime(dtHeaderData.Rows[0]["StartDate"]);
                //            if (DateTime.Now.TimeOfDay >= dtStartDate.TimeOfDay)
                //            {
                int taskStatusId = IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(dtHeaderData.Rows[0]["ID"]), DateTime.Now.Date, false, false, 1, dtHeaderData.Rows[0]["IncrementsTime"] != DBNull.Value && dtHeaderData.Rows[0]["IncrementsTime"] != null ? Convert.ToInt32(dtHeaderData.Rows[0]["IncrementsTime"]) : 0, Convert.ToInt32(dtHeaderData.Rows[0]["DirectionType"]), Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]), false);

                bool IsExist = (taskStatusId > 0);

                IsExist = false;
                if (!IsExist)
                {
                    string SFTPFolder = Convert.ToString(dtHeaderData.Rows[0]["SFTPFolder"]);
                    string NetworkFolder = Convert.ToString(dtHeaderData.Rows[0]["NetworkFolder"]);
                    string FileName = Convert.ToString(dtHeaderData.Rows[0]["FileName"]);

                    //userId = GetUserID(objCommonIntegrationData.strConnection);
                    userId = 1;

                    DataTable dtFileExportconfigColumns = new DataTable();
                    //if ((Convert.ToInt32(dtHeaderData.Rows[0]["DirectionType"])) == 2)
                    //{
                    //    dtFileExportconfigColumns = GetExportconfigColumns(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID);
                    //}
                    int ExportFolderLocationType = Convert.ToInt32(dtHeaderData.Rows[0]["ExportFolderLocationType"]);
                    //string strExportFolderLocationType = Convert.ToString(dtHeaderData.Rows[0]["ExportFolderLocationType"]);
                    var strExportedFields = new StringBuilder();
                    StringBuilder strExportedJoins = new StringBuilder();

                    int entityId = 0;
                    #region OutBound Code
                    //if (dtFileExportconfigColumns != null && dtFileExportconfigColumns.Rows.Count > 0 && Convert.ToInt32(dtHeaderData.Rows[0]["IntegrationDirectionType"]) == 2)
                    //{
                    //    var passSwitch = false;
                    //    var DefaultLanguageId = GetLanguageIDByUserID(objCommonIntegrationData.strConnection, userId);
                    //    for (int i = 0; i < dtFileExportconfigColumns.Rows.Count; i++)
                    //    {
                    //        if (Convert.ToString(dtFileExportconfigColumns.Rows[i]["Type"]) == "9") // Dropdown
                    //        {
                    //            switch (Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]).ToUpper())
                    //            {
                    //                case "ASSETCATEGORYID":
                    //                    strExportedFields.Append("AssetCategory.AssetCategoryName as AssetCategoryID, \n");
                    //                    strExportedJoins.Append(" LEFT OUTER JOIN [AssetCategory] ON (Assets.AssetCategoryID =  AssetCategory.AssetCategoryID) \n ");
                    //                    break;
                    //                case "SITEID":
                    //                    strExportedFields.Append("[st].SiteName as SiteID, \n");
                    //                    strExportedJoins.Append(" LEFT OUTER JOIN [Site] as st ON (Assets.SiteID = [st].SiteID) \n ");
                    //                    break;
                    //                case "PLANID":
                    //                    strExportedFields.Append("[pln].PlanName as PlanID, \n");
                    //                    strExportedJoins.Append(" LEFT OUTER JOIN [Plan] as pln ON (Assets.PlanID = [pln].PlanID) \n ");
                    //                    break;
                    //                case "ZONEID":
                    //                    strExportedFields.Append("[zn].ZoneName as ZoneID, \n");
                    //                    strExportedJoins.Append(" LEFT OUTER JOIN [Zone] as zn ON Assets.ZoneID = [zn].ZoneID \n ");
                    //                    break;
                    //                case "LOCATIONID":
                    //                    strExportedFields.Append("dbo.sf_get_masked_valueByFieldName('LocationName','LocationDetail', [loc].LocationName) as LocationID, \n");
                    //                    if (!(strExportedJoins.ToString().Trim().Contains("JOIN [Location]")))
                    //                    {
                    //                        strExportedJoins.Append(" LEFT OUTER JOIN [Location] as loc ON (Assets.LocationID = [loc].LocationID) \n ");
                    //                    }
                    //                    break;
                    //                case "PEOPLEID":
                    //                    strExportedFields.Append("dbo.sf_get_masked_valueByFieldName('PeopleName','PeopleDetail', ppl.PeopleName) as PeopleID, \n");
                    //                    strExportedJoins.Append(" LEFT OUTER JOIN People as ppl ON (Assets.PeopleID = ppl.PeopleID) \n ");
                    //                    break;
                    //                case "SECONDARYCUSTODIANID":
                    //                    strExportedFields.Append("(Select dbo.sf_get_masked_valueByFieldName('PeopleName','PeopleDetail', PeopleName) as PeopleName from People where PeopleID = Assets.SecondaryCustodianID) as SecondaryCustodianID, \n");
                    //                    break;
                    //                case "ASSETUSAGEID":
                    //                    strExportedFields.Append("usg.UsageLabel as AssetUsageID,");
                    //                    strExportedJoins.Append(" LEFT OUTER JOIN Usage as usg ON (Assets.AssetUsageID = usg.UsageID) \n ");
                    //                    break;
                    //                case "ASSETCONDITIONID":
                    //                    strExportedFields.Append("cond.ConditionLabel as AssetConditionID,");
                    //                    strExportedJoins.Append(" LEFT OUTER JOIN Condition as cond ON (Assets.AssetConditionID = cond.condition_id) \n ");
                    //                    break;
                    //                case "DATAGATHERID":
                    //                    strExportedFields.Append("[tmpldept].DepartmentName as DataGatherID,");
                    //                    strExportedJoins.Append(" LEFT OUTER JOIN [tmpl_DepartmentMaster] as tmpldept ON (Assets.DataGatherID = [tmpldept].ID) \n ");
                    //                    break;
                    //                case "GROUPCODE":
                    //                    break;
                    //                default:
                    //                    passSwitch = true;
                    //                    break;
                    //            }
                    //            if (passSwitch)
                    //            {
                    //                passSwitch = false;
                    //                var IsMultiselect = Convert.ToBoolean(dtFileExportconfigColumns.Rows[i]["UseMultiSelect"]);
                    //                var ValueList = Convert.ToInt16(dtFileExportconfigColumns.Rows[i]["ValueList"]);
                    //                string ValueListQuery = string.Empty;
                    //                if (ValueList > 0)
                    //                {
                    //                    DataTable dtValuList = GetValueListDataByFieldDefinitionID(objCommonIntegrationData.strConnection, Convert.ToInt32(dtFileExportconfigColumns.Rows[i]["FieldDefinitionId"]));

                    //                    if (dtValuList.Rows.Count > 0)
                    //                    {
                    //                        var ValueListType = Convert.ToInt32(dtValuList.Rows[0]["ValueListType"]);
                    //                        if (ValueListType == 1)
                    //                        {
                    //                            ValueListQuery = Convert.ToString(dtValuList.Rows[0]["ValueField"]);
                    //                        }
                    //                        else if (ValueListType == 3)
                    //                        {
                    //                            ValueListQuery = "SELECT " + Convert.ToString(dtValuList.Rows[0]["ValueFieldName"]) + " AS ValueField," + Convert.ToString(dtValuList.Rows[0]["DisplayFieldName"]) + " AS EditorListView FROM tmpl_" + Convert.ToString(dtValuList.Rows[0]["HoldingTableName"]);
                    //                        }
                    //                    }

                    //                    if (IsMultiselect)
                    //                    {
                    //                        if (ValueList == 1 && !string.IsNullOrEmpty(ValueListQuery))
                    //                        {
                    //                            string strValueListQryWithOutOrderByAndWhere = string.Empty;
                    //                            if (ValueListQuery.ToLower().Contains(" where "))
                    //                            {
                    //                                strValueListQryWithOutOrderByAndWhere = ValueListQuery.ToLower().Split(new string[] { " where " }, StringSplitOptions.None)[0];
                    //                            }
                    //                            else if (ValueListQuery.ToLower().Contains(" order by "))
                    //                            {
                    //                                strValueListQryWithOutOrderByAndWhere = ValueListQuery.ToLower().Split(new string[] { " order by " }, StringSplitOptions.None)[0];
                    //                            }
                    //                            else
                    //                            {
                    //                                strValueListQryWithOutOrderByAndWhere = ValueListQuery;
                    //                            }
                    //                            strExportedFields.Append(" ( Case When Isnull(Cast(Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldDefinitionId"]) + " as nvarchar(max)),'') != '' and Isnull(Cast(Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " AS NVARCHAR(max)),'') LIKE ':-:%' Then ( Select top 1 ISNULL(NameField,'') from ViewValuelList tblvaluelist Where tblvaluelist.LanguageID = " + DefaultLanguageId + " AND tblvaluelist.FieldDefinitionID = " + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldDefinitionId"]) + "  AND Cast(tblvaluelist.ValueField as nvarchar(max)) = Cast(Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " as nvarchar(max)) collate SQL_Latin1_General_CP1_CI_AS  ) else Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " collate SQL_Latin1_General_CP1_CI_AS end ) " + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + ",");
                    //                        }
                    //                        else if (ValueList == 0)
                    //                        {
                    //                            strExportedFields.Append(" ( Case When Isnull(Cast(Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " as nvarchar(max)),'') != '' and Isnull(Cast(Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " AS NVARCHAR(max)),'') LIKE ':-:%' Then ( Select top 1 ISNULL(NameField,'') from ViewValuelList tblvaluelist Where tblvaluelist.LanguageID =  " + DefaultLanguageId + "  AND tblvaluelist.FieldDefinitionID = " + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldDefinitionId"]) + "  AND Cast( tblvaluelist.ValueField as nvarchar(max)) = Cast( Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " as nvarchar(max)) collate SQL_Latin1_General_CP1_CI_AS  ) else Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " collate SQL_Latin1_General_CP1_CI_AS end ) " + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + ",");

                    //                        }
                    //                        else
                    //                        {
                    //                            strExportedFields.Append("Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + ",");
                    //                        }
                    //                    }
                    //                    else
                    //                    {
                    //                        if (ValueList == 1 && !string.IsNullOrEmpty(ValueListQuery))
                    //                        {
                    //                            string strValueListQryWithOutOrderByAndWhere = string.Empty;
                    //                            if (ValueListQuery.ToLower().Contains(" where "))
                    //                            {
                    //                                strValueListQryWithOutOrderByAndWhere = ValueListQuery.ToLower().Split(new string[] { " where " }, StringSplitOptions.None)[0];
                    //                            }
                    //                            else if (ValueListQuery.ToLower().Contains(" order by "))
                    //                            {
                    //                                strValueListQryWithOutOrderByAndWhere = ValueListQuery.ToLower().Split(new string[] { " order by " }, StringSplitOptions.None)[0];
                    //                            }
                    //                            else
                    //                            {
                    //                                strValueListQryWithOutOrderByAndWhere = ValueListQuery;
                    //                            }
                    //                            strExportedFields.Append("( Select top 1 Isnull(EditorListView,'') from (" + strValueListQryWithOutOrderByAndWhere.Trim() + ") tblvaluelist Where Cast( tblvaluelist.ValueField as nvarchar(max)) = Cast( Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " as nvarchar(max)) collate SQL_Latin1_General_CP1_CI_AS ) " + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + ",");
                    //                        }
                    //                        else if (ValueList == 0)
                    //                        {
                    //                            string columnname = Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]);
                    //                            if (columnname == "AssetState")
                    //                            {
                    //                                strExportedFields.Append(" ( Case When Isnull(Cast(Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " as nvarchar(max)),'') != '' Then ( Select top 1 ISNULL(NameField,'') from ViewValuelList tblvaluelist Where tblvaluelist.LanguageID =  " + DefaultLanguageId + "  AND tblvaluelist.FieldDefinitionID = " + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldDefinitionID"]) + "  AND Cast( tblvaluelist.ValueField as nvarchar(max)) = Cast( Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " as nvarchar(max))) else Cast( Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " as nvarchar(max))   end) " + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + ",");
                    //                            }
                    //                            else
                    //                            {
                    //                                strExportedFields.Append(" ( Case When Isnull(Cast(Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " as nvarchar(max)),'') != '' Then ( Select top 1 ISNULL(NameField,'') from ViewValuelList tblvaluelist Where tblvaluelist.LanguageID =  " + DefaultLanguageId + "  AND tblvaluelist.FieldDefinitionID = " + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldDefinitionId"]) + "  AND Cast( tblvaluelist.ValueField as nvarchar(max)) = Cast( Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " as nvarchar(max)) collate SQL_Latin1_General_CP1_CI_AS  ) else Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " collate SQL_Latin1_General_CP1_CI_AS end ) " + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + ",");
                    //                            }
                    //                        }
                    //                        else if (ValueList == 3 && !string.IsNullOrEmpty(ValueListQuery))
                    //                        {
                    //                            strExportedFields.Append("( Select top 1 Isnull(EditorListView,'') from (" + ValueListQuery.Trim() + ") tblvaluelist Where Cast( tblvaluelist.ValueField as nvarchar(max)) = Cast( Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + " as nvarchar(max)) collate SQL_Latin1_General_CP1_CI_AS ) " + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + ",");
                    //                        }
                    //                        else
                    //                        {
                    //                            strExportedFields.Append("Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + ",");
                    //                        }
                    //                    }
                    //                }
                    //            }
                    //        }
                    //        else
                    //        {
                    //            strExportedFields.Append(Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + ",");
                    //        }
                    //        //else
                    //        //{
                    //        //    if (Convert.ToString(dtFileExportconfigColumns.Rows[i]["Type"]) == "0" && Convert.ToString(dr["IsMask"]).ToUpper() == "TRUE")
                    //        //    {
                    //        //        strExportedFields.Append("dbo.sf_get_masked_value (" + Convert.ToString(dr["FieldID"]) + ",Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + ") as " + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + ", ");
                    //        //    }
                    //        //    else
                    //        //    {
                    //        //        strExportedFields.Append("Assets." + Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + ",");
                    //        //    }
                    //        //}
                    //    }
                    //    // assetFieldNames += Convert.ToString(dtFileExportconfigColumns.Rows[i]["FieldName"]) + ",";
                    //}

                    #endregion
                    string SFTPHostName = Convert.ToString(dtHeaderData.Rows[0]["SFTPHostName"]);
                    string SFTPUserName = Convert.ToString(dtHeaderData.Rows[0]["SFTPUserName"]);
                    string SFTPPassword = Convert.ToString(dtHeaderData.Rows[0]["SFTPPassword"]);
                    //SftpClient? sftpClient = null;

                    //if (strExportFolderLocationType == "1")
                    //{

                    //    sftpClient = new SftpClient(SFTPHostName, SFTPUserName, SFTPPassword);
                    //}

                    Char strDelimiterCharacter = ',';
                    if (dtHeaderData.Rows[0]["DelimiterCharacter"] != DBNull.Value && dtHeaderData.Rows[0]["DelimiterCharacter"] != null)
                    {
                        strDelimiterCharacter = Convert.ToChar(dtHeaderData.Rows[0]["DelimiterCharacter"]);
                    }

                    DataTable dtFieldMapping = new DataTable();

                    Dictionary<string, Dictionary<string, object>> mappings = new Dictionary<string, Dictionary<string, object>>();

                    var templateTableKeyField = string.Empty;
                    var TableName = string.Empty;
                    byte[] existingFileBytes = Array.Empty<byte>();

                    dtFieldMapping = GetFileIntegrationFrameworkDetailData(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID);

                    TableName = dtFieldMapping.Rows[0]["HeaderTableName"].ToString();

                    if (dtFieldMapping != null && dtFieldMapping.Rows.Count > 0)
                    {

                        string strActualFileName = string.Empty;
                        FileInfo[] strFilteItemlist = null;

                        string patternWithWildcards = "^" + Regex.Escape(FileName).Replace("\\*", ".*").Replace("\\?", ".") + "$";
                        Regex regex = new Regex(patternWithWildcards, RegexOptions.IgnoreCase);

                        string[] strItemList = null;
                        FileInfo[] strFilteredItemList = null;
                        bool existsFile = false;

                        //if (strExportFolderLocationType == "1")//SFTP server
                        //{
                        //    sftpClient.Connect();

                        //    if (sftpClient.IsConnected)
                        //    {
                        //        Console.WriteLine("✅ Connected to SFTP server: " + SFTPHostName);

                        //        var files = sftpClient.ListDirectory(SFTPFolder)
                        //            .Where(f => !f.Name.Equals(".") && !f.Name.Equals(".."))
                        //            .Select(f => f.Name)
                        //            .ToArray();
                        //        strItemList = files;
                        //        Console.WriteLine("✅ Files found in SFTP folder:");
                        //        //sftpClient.Disconnect();
                        //    }
                        //    else
                        //    {
                        //        Console.WriteLine("❌ Failed to connect to SFTP server.");
                        //    }

                        //}
                        //if (strExportFolderLocationType == "2")//NETWORK(LOCAL folder)
                        //{
                        //    DirectoryInfo d = new DirectoryInfo(NetworkFolder);
                        //    strFilteItemlist = d.GetFiles();
                        //    strItemList = strFilteItemlist.Select(f => f.Name).ToArray();
                        //}



                        //foreach (string actualFileName in strItemList)
                        //{
                        //    if (regex.IsMatch(actualFileName))
                        //    {
                        //        existsFile = true;
                        //        strActualFileName = actualFileName;
                        //        string strExtension = System.IO.Path.GetExtension(strActualFileName);
                        //        string strActualFileNameWithoutExtension = Path.GetFileNameWithoutExtension(strActualFileName);
                        //        string strFile;


                        //        if (strExportFolderLocationType == "1")
                        //        {
                        //            //strActualFileName = strActualFileName.TrimStart('/', '\\');
                        //            strFile = Path.Combine(SFTPFolder, strActualFileName);
                        //        }
                        //        else
                        //        {
                        //            //strActualFileName = strActualFileName.TrimStart('/', '\\');
                        //            strFile = Path.Combine(NetworkFolder, strActualFileName);
                        //        }


                        //        DataTable dtFileField = new DataTable();
                        //        dtFileField.Columns.Add(new DataColumn("FileFieldName"));

                        //        MemoryStream memoryStream = new MemoryStream();

                        //        try
                        //        {
                        //            if (strExportFolderLocationType == "1")
                        //            {
                        //                sftpClient.DownloadFile(strFile, memoryStream);
                        //                existingFileBytes = memoryStream.ToArray();
                        //                memoryStream.Position = 0;
                        //            }
                        //            if (strExportFolderLocationType == "2")
                        //            {
                        //                memoryStream = new MemoryStream(File.ReadAllBytes(strFile));
                        //            }
                        //        }
                        //        catch (Exception ex)
                        //        {
                        //            StringBuilder strerrorMsg = new StringBuilder();
                        //            strerrorMsg.AppendLine(ex.Message);
                        //            strerrorMsg.AppendLine(ex.StackTrace);
                        //            if (ex.InnerException != null)
                        //            {
                        //                strerrorMsg.AppendLine(ex.InnerException.Message);
                        //                strerrorMsg.AppendLine(ex.InnerException.StackTrace);
                        //            }
                        //            IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, "Process File Pull Integration : " + strerrorMsg.ToString(), strActualFileName + " : Errors accessing the file in the SFTP Folder");
                        //            ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());
                        //        }

                        //        memoryStream.Seek(0, System.IO.SeekOrigin.Begin);

                        var results = GetMatchedFileStream(
                                      ExportFolderLocationType,   // "1" = SFTP, "2" = Local
                                      SFTPHostName,
                                      SFTPUserName,
                                      SFTPPassword,
                                      SFTPFolder,
                                      NetworkFolder,
                                      regex);
                        if (!string.IsNullOrWhiteSpace(results.FileName) && results.FileStream != null)
                        {
                            // == Replace strExtension to fileExtension ==
                            string fileExtension = System.IO.Path.GetExtension(results.FileName);
                            string strActualFileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(results.FileName);
                            Workbook objMainExcelFile = new Workbook();

                            // Get or add a worksheet
                            Worksheet objExcelWorksheet = objMainExcelFile.Worksheets.Add(); // Adds a new sheet
                            objExcelWorksheet.Name = "Sheet1";

                            List<List<string>> CollectionForCsvFile = new List<List<string>>();
                            DataTable dtFinalValuelist = null;

                            #region CSV file LOAD
                            if (fileExtension.ToLower().EndsWith(".csv"))
                            {
                                dtFinalValuelist = ReadCsvFromStream(results.FileStream);
                            }
                            #endregion

                            #region File Read Using Telerik
                            //if (fileExtension.ToLower().EndsWith(".xlsx"))
                            //{
                            //    // Reset stream position before reading
                            //    results.FileStream.Position = 0; // start from beginning

                            //    // Create a format provider for XLSX
                            //    XlsxFormatProvider xlsxFormatProvider = new XlsxFormatProvider();

                            //    // Import the workbook from the stream
                            //    Workbook workbook = xlsxFormatProvider.Import(results.FileStream);

                            //    // Get the first worksheet
                            //    Worksheet worksheet = workbook.Worksheets[0];

                            //    // Convert to DataTable (Telerik has a DataTableFormatProvider)
                            //    DataTableFormatProvider dataTableFormatProvider = new DataTableFormatProvider();
                            //    dtFinalValuelist = dataTableFormatProvider.Export(worksheet); // assign here
                            //}
                            #endregion

                            #region File Using ClosedXML
                            //if (fileExtension.ToLower().EndsWith(".xlsx"))
                            //{
                            //    // Reset stream position before reading
                            //    results.FileStream.Position = 0;

                            //    // Load workbook from stream
                            //    using (var workbook = new XLWorkbook(results.FileStream))
                            //    {
                            //        // Get the first worksheet
                            //        var worksheet = workbook.Worksheet(1);

                            //        // Convert worksheet to DataTable
                            //        dtFinalValuelist = new DataTable();

                            //        bool firstRow = true;

                            //        foreach (var row in worksheet.RowsUsed())
                            //        {
                            //            // Use first row as column headers
                            //            if (firstRow)
                            //            {
                            //                foreach (var cell in row.Cells())
                            //                {
                            //                    dtFinalValuelist.Columns.Add(cell.GetValue<string>());
                            //                }
                            //                firstRow = false;
                            //            }
                            //            else
                            //            {
                            //                var dataRow = dtFinalValuelist.NewRow();
                            //                int columnIndex = 0;

                            //                foreach (var cell in row.Cells(1, dtFinalValuelist.Columns.Count))
                            //                {
                            //                    dataRow[columnIndex] = cell.Value.ToString();
                            //                    columnIndex++;
                            //                }

                            //                dtFinalValuelist.Rows.Add(dataRow);
                            //            }
                            //        }
                            //    }
                            //}
                            #endregion

                            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                            if (fileExtension.ToLower().EndsWith(".xlsx"))
                            {
                                // Reset stream position before reading
                                results.FileStream.Position = 0;

                                using (var reader = ExcelReaderFactory.CreateReader(results.FileStream))
                                {
                                    var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration()
                                    {
                                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                                        {
                                            UseHeaderRow = true // First row as column headers
                                        }
                                    });

                                    // Get first worksheet as DataTable
                                    dtFinalValuelist = dataSet.Tables[0];
                                }
                            }
                            // Cleanup
                            //memoryStream.Close();
                            //memoryStream.Dispose();

                            Program p = new Program();

                            result = p.processTemplateTableData(
objExcelWorksheet,
objCommonIntegrationData.IntegrationFrameworkHeaderID,
// ✅ dictionary
dtFieldMapping,
objCommonIntegrationData.strConnection,
fileExtension,
strActualFileNameWithoutExtension,
NetworkFolder,
//results.FileStream,
dtFinalValuelist,
strDelimiterCharacter,
CollectionForCsvFile,
//ExportFolderLocationType,
dtHeaderData.Rows[0]["EmailTemplateID"] == null || Convert.ToString(dtHeaderData.Rows[0]["EmailTemplateID"]) == "" ? 0 : Convert.ToInt32(dtHeaderData.Rows[0]["EmailTemplateID"]),
qTransactionID,
errors,
templateTableKeyField,
TableName,
dtHeaderData,
SFTPFolder,
existingFileBytes
);


                        }
                        //}
                        //if (existsFile)
                        //{
                        //    IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, "Process File Pull Integration : File found", string.Empty);
                        //}
                        //else
                        //{
                        //    IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, "Process File Pull Integration : File Not Found", string.Empty);
                        //    IntegrationTask.DeletefileNotFoundEntryfromTaskstatus(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, objCommonIntegrationData.strCustomerID);
                        //    ErrorLog.ErrorCollation(errors, string.Empty, "File Not Found");
                        //    return;
                        //}
                    }
                    else
                    {
                        IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, "Process File Pull Integration : Field Mapping is not Exists", string.Empty);
                        ErrorLog.ErrorCollation(errors, string.Empty, "Field Mapping is not Exists");
                    }
                    //}

                    #region OUTBOUND CODE
                    //if ((Convert.ToInt32(dtHeaderData.Rows[0]["IntegrationDirectionType"])) == 2)//OUTBOUD file
                    //{
                    //    if ((strExportFolderLocationType == "2" && !Directory.Exists(strSFTPFolder))
                    //        || (strExportFolderLocationType != "2" && !sftpClient.DirectoryExists(strSFTPFolder)))
                    //    {
                    //        ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strExportFolderLocationType == "2" ? "Network folder path does not exist." : "SFTP folder path does not exist.");
                    //    }

                    //    if (strExportedFields.Length > 0)
                    //    {
                    //        DataTable dtAssetColumns = GetAssetExportColumns(objCommonIntegrationData.strConnection, strExportedFields, strExportedJoins, objCommonIntegrationData.IntegrationFrameworkHeaderID);
                    //        if (dtAssetColumns != null && dtAssetColumns.Rows.Count > 0)
                    //        {
                    //            ExcelFile ex = new ExcelFile();
                    //            ExcelWorksheet objExcelWorksheet = null;
                    //            objExcelWorksheet = ex.Worksheets.Add("File Export");

                    //            var strDataBaseName = "eQuip_" + objCommonIntegrationData.strCustomerID + "_" + Guid.NewGuid().ToString();

                    //            //if (!eQuipLib.NHibernateConnection._allConnections.Any(x => x.ConnectionName == strDataBaseName && x.ConnectionType == eQuipLib.NHibernateConnection.ConnectionStringType.ReadOnly))
                    //            //{
                    //            //    NHibernate.Cfg.Configuration cfg = new NHibernate.Cfg.Configuration();
                    //            //    cfg.SetProperty(NHibernate.Cfg.Environment.ProxyFactoryFactoryClass, typeof(NHibernate.Bytecode.DefaultProxyFactoryFactory).AssemblyQualifiedName);
                    //            //    cfg.SetProperty(NHibernate.Cfg.Environment.Dialect, typeof(NHibernate.Dialect.MsSql2005Dialect).AssemblyQualifiedName);
                    //            //    cfg.SetProperty("connection.connection_string", objCommonIntegrationData.strConnection);
                    //            //    cfg.SetProperty(NHibernate.Cfg.Environment.FormatSql, "true");
                    //            //    cfg.AddAssembly(System.Reflection.Assembly.GetCallingAssembly());
                    //            //    ISessionFactory Factory = cfg.BuildSessionFactory();

                    //            //    eQuipLib.NHibernateConnection.ConnectionStringProperty objConnectionString = new eQuipLib.NHibernateConnection.ConnectionStringProperty();

                    //            //    objConnectionString.ConnectionName = strDataBaseName;
                    //            //    objConnectionString.ConnectionType = eQuipLib.NHibernateConnection.ConnectionStringType.ReadOnly;
                    //            //    objConnectionString.ConnectionFactory = Factory;
                    //            //    objConnectionString.ConnectionString = objCommonIntegrationData.strConnection;

                    //            //    eQuipLib.NHibernateConnection._allConnections.Add(objConnectionString);
                    //            //}

                    //            //if (!eQuipLib.NHibernateConnection._allConnections.Any(x => x.ConnectionName == strDataBaseName && x.ConnectionType == eQuipLib.NHibernateConnection.ConnectionStringType.ReadWrite))
                    //            //{
                    //            //    eQuipLib.NHibernateConnection.ConnectionStringProperty objConnectionString = new eQuipLib.NHibernateConnection.ConnectionStringProperty();

                    //            //    NHibernate.Cfg.Configuration cfg = new NHibernate.Cfg.Configuration();
                    //            //    cfg.SetProperty(NHibernate.Cfg.Environment.ProxyFactoryFactoryClass, typeof(NHibernate.Bytecode.DefaultProxyFactoryFactory).AssemblyQualifiedName);
                    //            //    cfg.SetProperty(NHibernate.Cfg.Environment.Dialect, typeof(NHibernate.Dialect.MsSql2005Dialect).AssemblyQualifiedName);
                    //            //    cfg.SetProperty("connection.connection_string", objCommonIntegrationData.strConnection);
                    //            //    cfg.SetProperty(NHibernate.Cfg.Environment.FormatSql, "true");
                    //            //    cfg.AddAssembly(System.Reflection.Assembly.GetCallingAssembly());
                    //            //    ISessionFactory Factory = cfg.BuildSessionFactory();

                    //            //    objConnectionString.ConnectionName = strDataBaseName;
                    //            //    objConnectionString.ConnectionType = eQuipLib.NHibernateConnection.ConnectionStringType.ReadWrite;
                    //            //    objConnectionString.ConnectionFactory = Factory;
                    //            //    objConnectionString.ConnectionString = objCommonIntegrationData.strConnection;

                    //            //    eQuipLib.NHibernateConnection._allConnections.Add(objConnectionString);
                    //            //}

                    //            List<string> excludeFields = new List<string>();
                    //            excludeFields.Add("ChangedDate");

                    //            eQuipLib.ExcelWorkSheetAndData excelWorkSheetAndData = eQuipLib.Common.ExtraOperationsAndModifyDataSourceForExcelWorkSheet(strDataBaseName, dtAssetColumns, objExcelWorksheet, excludeFields);
                    //            objExcelWorksheet = excelWorkSheetAndData.ExcelWorksheet;
                    //            dtAssetColumns = excelWorkSheetAndData.Data;

                    //            objExcelWorksheet.InsertDataTable(dtAssetColumns, "A1", true);
                    //            MemoryStream msFile = new MemoryStream();

                    //            string strDownloadFileName = string.Empty;

                    //            if (Convert.ToString(dtHeaderData.Rows[0]["ExportFileType"]) == "Excel")
                    //            {
                    //                strDownloadFileName = Convert.ToString(dtHeaderData.Rows[0]["FileName"]) + "_" + DateTime.Now.ToString("MM-dd-yyyyhhmmss") + "" + ".xlsx";
                    //                //"FileExport_" + DateTime.Now.ToString("MM-dd-yyyyhhmmss") + ".xlsx";
                    //                string strFilepath = Path.Combine(strSFTPFolder, strDownloadFileName);
                    //                if (strExportFolderLocationType == "2")
                    //                {
                    //                    if (!string.IsNullOrEmpty(strSFTPFolder))
                    //                    {
                    //                        ex.SaveXlsx(strFilepath);
                    //                    }
                    //                }
                    //                else
                    //                {
                    //                    ex.SaveXlsx(msFile);
                    //                    msFile.Position = 0;
                    //                    sftpClient.PutFile(msFile, strFilepath);
                    //                    msFile.Close();
                    //                    msFile.Dispose();
                    //                }
                    //            }
                    //            else if (Convert.ToString(dtHeaderData.Rows[0]["ExportFileType"]) == "Csv")
                    //            {
                    //                strDownloadFileName = Convert.ToString(dtHeaderData.Rows[0]["FileName"]) + "_" + DateTime.Now.ToString("MM-dd-yyyyhhmmss") + "" + ".csv";
                    //                //"FileExport_" + DateTime.Now.ToString("MM-dd-yyyyhhmmss") + ".csv";
                    //                if (!string.IsNullOrEmpty(strSFTPFolder))
                    //                {
                    //                    string strFilepath = Path.Combine(strSFTPFolder, strDownloadFileName);
                    //                    if (strExportFolderLocationType == "2")
                    //                    {
                    //                        if (!string.IsNullOrEmpty(strSFTPFolder))
                    //                        {
                    //                            ex.SaveCsv(strFilepath, strDelimiterCharacter);
                    //                        }
                    //                    }
                    //                    else
                    //                    {
                    //                        ex.SaveCsv(msFile, strDelimiterCharacter);
                    //                        msFile.Position = 0;
                    //                        sftpClient.PutFile(msFile, strFilepath);
                    //                        msFile.Close();
                    //                        msFile.Dispose();
                    //                    }
                    //                }
                    //            }
                    //        }
                    //    }
                    //    else
                    //    {
                    //        IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, "Process outbound : Asset export field(s) does not exist.", string.Empty);
                    //        ErrorLog.ErrorCollation(errors, string.Empty, "Asset export field(s) does not exist.");
                    //    }
                    //}


                    #endregion

                    //sftpClient.Disconnect();
                    //sftpClient.Dispose();

                    if (result)
                    {
                        IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(dtHeaderData.Rows[0]["ID"]), DateTime.Now.Date, true, false, 1, dtHeaderData.Rows[0]["IncrementsTime"] != DBNull.Value && dtHeaderData.Rows[0]["IncrementsTime"] != null ? Convert.ToInt32(dtHeaderData.Rows[0]["IncrementsTime"]) : 0, Convert.ToInt32(dtHeaderData.Rows[0]["DirectionType"]), Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]), false);
                    }

                    //ErrorLog.CreateCsvLogFile(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, Convert.ToString(dtHeaderData.Rows[0]["Name"]), IntegrationType.File, Convert.ToInt32(objCommonIntegrationData.strCustomerID), userId, errors);

                    //IntegrationTask.SaveLastRunDateTime(objCommonIntegrationData.strConnection, IntegrationType.File, Convert.ToString(dtHeaderData.Rows[0]["ID"]));
                }
            }
            catch (Exception ex)
            {
                //int intUserID = GetUserID(objCommonIntegrationData.strConnection);
                int intUserID = 1;
                StringBuilder strerrorMsg = new StringBuilder();
                strerrorMsg.AppendLine(ex.Message);
                strerrorMsg.AppendLine(ex.StackTrace);
                if (ex.InnerException != null)
                {
                    strerrorMsg.AppendLine(ex.InnerException.Message);
                    strerrorMsg.AppendLine(ex.InnerException.StackTrace);
                }

                if (result)
                {
                    IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(dtHeaderData.Rows[0]["ID"]), DateTime.Now.Date, true, true, 1, dtHeaderData.Rows[0]["IncrementsTime"] != DBNull.Value && dtHeaderData.Rows[0]["IncrementsTime"] != null ? Convert.ToInt32(dtHeaderData.Rows[0]["IncrementsTime"]) : 0, Convert.ToInt32(dtHeaderData.Rows[0]["DirectionType"]), Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]), false);
                }


                IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, "Process File Pull Integration : " + strerrorMsg.ToString(), "ProcessFilePullIntegrationHeaderData");
                ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());
                ErrorLog.CreateCsvLogFile(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, Convert.ToString(dtHeaderData.Rows[0]["Name"]), IntegrationType.File, Convert.ToInt32(objCommonIntegrationData.strCustomerID), userId, errors);
            }
        }

        public static DataTable GetFileIntegrationFrameworkDetailData(string strConnection, int IntegrationFrameworkHeaderID)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            string ConfigSchema = DatabaseSchema.config.ToString();
            var errors = new List<ErrorLog>();
            DataTable dt = new DataTable();

            //            string strMappingQuery = @"
            //SELECT FileFieldName,FieldDefinitionID
            //FROM FileIntegrationDetail
            //WHERE HeaderConfigurationID = @HeaderId;";

            //            try
            //            {
            //                if (IntegrationFrameworkHeaderID > 0)
            //                {
            //                    // Step 1: Get mapping data
            //                    DataTable dtMapping = new DataTable();
            //                    using (SqlConnection connection = new SqlConnection(strConnection))
            //                    using (SqlCommand sqlcmd = new SqlCommand(strMappingQuery, connection))
            //                    {
            //                        sqlcmd.Parameters.AddWithValue("@HeaderId", IntegrationFrameworkHeaderID);
            //                        connection.Open();
            //                        using (SqlDataAdapter a = new SqlDataAdapter(sqlcmd))
            //                        {
            //                            a.Fill(dtMapping);
            //                        }
            //                    }

            //                    // Step 2: Get field metadata from API
            //                    int entityId = GetEntityId(strConnection, IntegrationFrameworkHeaderID);
            //                    var entityFieldNames = GetEntityFieldsFromAPI(entityId);

            //                    // Step 3: Prepare final table structure
            //                    dt.Columns.Add("FileFieldName");
            //                    dt.Columns.Add("FieldName");
            //                    dt.Columns.Add("HeaderTableName");
            //                    dt.Columns.Add("FieldType");
            //                    dt.Columns.Add("Length", typeof(int));
            //                    dt.Columns.Add("Mandatory", typeof(bool));

            //                    // Step 4: Create dictionary of entity fields by ID for fast lookup
            //                    var fieldDict = entityFieldNames.ToDictionary(f => f.FieldId, f => f);

            //                    // Step 5: Iterate mapping and match with entity fields by ID
            //                    HashSet<string> deduplicationSet = new HashSet<string>(); // optional: prevent duplicate rows

            //                    foreach (DataRow mapRow in dtMapping.Rows)
            //                    {
            //                        string fileFieldName = mapRow["FileFieldName"]?.ToString();
            //                        int? headerFieldId = mapRow["FieldDefinitionID"] as int?;
            //                        //int? detailFieldId = mapRow["DetailTableFieldId"] as int?;

            //                        // Try matching HeaderTableFieldId
            //                        if (headerFieldId.HasValue && fieldDict.TryGetValue(headerFieldId.Value, out var headerField))
            //                        {
            //                            string uniqueKey = $"{fileFieldName}|{headerField.FieldId}";
            //                            if (deduplicationSet.Add(uniqueKey))
            //                            {
            //                                var row = dt.NewRow();
            //                                row["FileFieldName"] = fileFieldName;
            //                                row["FieldName"] = headerField.FieldName;
            //                                row["HeaderTableName"] = headerField.HeaderTableName;
            //                                row["FieldType"] = headerField.FieldType;
            //                                row["Length"] = headerField.Length ?? 0;
            //                                row["Mandatory"] = headerField.Mandatory;
            //                                dt.Rows.Add(row);
            //                            }
            //                        }

            //                        // Try matching DetailTableFieldId
            //                        //if (detailFieldId.HasValue && fieldDict.TryGetValue(detailFieldId.Value, out var detailField))
            //                        //{
            //                        //    string uniqueKey = $"{fileFieldName}|{detailField.FieldId}";
            //                        //    if (deduplicationSet.Add(uniqueKey))
            //                        //    {
            //                        //        var row = dt.NewRow();
            //                        //        row["FileFieldName"] = fileFieldName;
            //                        //        row["FieldName"] = detailField.FieldName;
            //                        //        row["HeaderTableName"] = detailField.HeaderTableName;
            //                        //        row["FieldType"] = detailField.FieldType;
            //                        //        row["Length"] = detailField.Length ?? 0;
            //                        //        row["Mandatory"] = detailField.Mandatory;
            //                        //        dt.Rows.Add(row);
            //                        //    }
            //                        //}
            //                    }

            //                }
            //            }
            try
            {
                string strQuery = $@"SELECT 
    FID.FileFieldName,
    TF.Name AS HeaderTableName,
    FD.Name AS FieldName,
    FT.Name AS FieldType,
    FT.ID AS FieldTypeID,
    ST.Name AS SourceTableName,
    FD_Source.Name AS SourceTextFieldName,
    FD.Mandatory,
    CASE
        WHEN FD.Length IS NULL THEN FD.Max
        ELSE FD.Length
    END AS Length
FROM [{AdminSchema}].FileIntegrationDetail AS FID
INNER JOIN [{AdminSchema}].FileIntegrationHeader AS FIH 
    ON FIH.ID = FID.HeaderConfigurationID
LEFT JOIN [{ConfigSchema}].TableDefination AS TF 
    ON TF.ID = FIH.Entity
LEFT JOIN [{ConfigSchema}].FieldDefination AS FD 
    ON FD.ID = FID.FieldDefinitionID
LEFT JOIN [{ConfigSchema}].FieldType AS FT 
    ON FT.ID = FD.TypeId
LEFT JOIN [{ConfigSchema}].TableDefination AS ST 
    ON ST.ID = FD.SourceTableId
LEFT JOIN [{ConfigSchema}].FieldDefination AS FD_Source 
    ON FD_Source.ID = FD.TextFieldId
WHERE 1 = 1";
                if (IntegrationFrameworkHeaderID > 0)
                {
                    strQuery = strQuery + " AND  FID.HeaderConfigurationID = @IntegrationFrameworkHeaderID";
                }
                //using (SqlConnection connection = new SqlConnection(strConnection))
                //{
                //    SqlCommand sqlcmd = new SqlCommand(strQuery, connection);
                //    connection.Open();
                //    if (IntegrationFrameworkHeaderID > 0)
                //    {
                //        sqlcmd.Parameters.Add(new SqlParameter("@IntegrationFrameworkHeaderID", IntegrationFrameworkHeaderID));
                //    }
                //    sqlcmd.CommandType = CommandType.Text;
                //    sqlcmd.CommandText = strQuery.Trim();
                //    sqlcmd.CommandTimeout = 0;
                //    using (SqlDataAdapter a = new SqlDataAdapter(sqlcmd))
                //    {
                //        a.Fill(dt);
                //    }
                //    connection.Close();
                //}

                using (var connection = new SqlConnection(strConnection))
                {
                    connection.Open();

                    // Define parameters safely
                    var parameters = new DynamicParameters();
                    if (IntegrationFrameworkHeaderID > 0)
                    {
                        parameters.Add("@IntegrationFrameworkHeaderID", IntegrationFrameworkHeaderID);
                    }

                    // Execute query and fill DataTable
                    using (var reader = connection.ExecuteReader(strQuery.Trim(), parameters, commandType: CommandType.Text, commandTimeout: 0))
                    {
                        dt.Load(reader);
                    }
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

                IntegrationTask.InsertIntegrationLog(strConnection, IntegrationFrameworkHeaderID, strerrorMsg.ToString(), "GetXMLFileIntegrationFrameworkDetailData");
                ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());
            }

            return dt;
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
        private static DataTable ReadCsvFromStream(Stream stream)
        {
            DataTable dataTable = new DataTable();
            using (StreamReader reader = new StreamReader(stream))
            {
                string[] headers = reader.ReadLine().Split(',');
                foreach (string header in headers)
                    dataTable.Columns.Add(header.Trim('"').Trim());

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    List<string> fields = ParseCsvLine(line); // your existing parser
                    if (fields.Count != headers.Length) continue;

                    DataRow row = dataTable.NewRow();
                    for (int i = 0; i < headers.Length; i++)
                        row[i] = fields[i];
                    dataTable.Rows.Add(row);
                }
            }
            return dataTable;
        }
        private static string EscapeCsvValue(string? value, char delimiter)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            if (value.Contains(delimiter) || value.Contains("\"") || value.Contains("\n"))
            {
                value = value.Replace("\"", "\"\"");
                return $"\"{value}\"";
            }

            return value;
        }

        public static (string FileName, MemoryStream FileStream) GetMatchedFileStream(int strExportFolderLocationType, string strSFTPHostName, string strSFTPUserName, string strSFTPPassword, string strSFTPFolder, string networkFolder, Regex regex)
        {
            try
            {
                // Map DB value to enum
                var exportLocationType = (ExportFolderLocationType)strExportFolderLocationType;
                string?[] fileList;
                string matchedFile;

                // Get file list 
                switch (exportLocationType)
                {
                    case ExportFolderLocationType.SFTP:
                        SftpClient sftpClient = new SftpClient(strSFTPHostName, strSFTPUserName, strSFTPPassword);

                        sftpClient.Connect();
                        fileList = sftpClient.ListDirectory(strSFTPFolder)
                                             .Where(f => f.Name != "." && f.Name != "..")
                                             .Select(f => f.Name)
                                             .ToArray();

                        // Find matching file
                        matchedFile = fileList.FirstOrDefault(f => regex.IsMatch(f))
                        ?? throw new FileNotFoundException("No matching file found.");

                        Console.WriteLine($"✅ Found file: {matchedFile}");

                        // Download file into MemoryStream
                        var memoryStream = new MemoryStream();
                        string fullPath = System.IO.Path.Combine(strSFTPFolder, matchedFile);
                        sftpClient.DownloadFile(fullPath, memoryStream);
                        memoryStream.Position = 0;

                        return (matchedFile, memoryStream);


                    case ExportFolderLocationType.Local:
                        fileList = Directory.GetFiles(networkFolder)
                                            .Select(System.IO.Path.GetFileName)
                                            .ToArray();

                        matchedFile = fileList.FirstOrDefault(f => regex.IsMatch(f))
                        ?? throw new FileNotFoundException("No matching file found.");

                        string localFullPath = System.IO.Path.Combine(networkFolder, matchedFile);
                        var localStream = new MemoryStream(System.IO.File.ReadAllBytes(localFullPath));

                        return (matchedFile, localStream);

                    default:
                        return (null, null);
                }
            }
            catch (Exception ex)
            {
                // LogSqlException<object>(ex);
                return (null, null);
            }
        }

        private static void ProcessFileOutbound(CommonIntegrationData objCommonIntegrationData, DataTable dtHeaderData)
        {
            string finalFileName = string.Empty;
            string fileExtension = string.Empty;

            //  INSERT PENDING STATUS (status = 1)
            IntegrationTask.SaveIntegrationTaskStatuswithFailure(
                objCommonIntegrationData.strConnection,
                Convert.ToInt32(dtHeaderData.Rows[0]["ID"]).ToString(),
                DateTime.Now.Date,
                false,   // INSERT MODE
                false,   // not failure
                1,
                dtHeaderData.Rows[0]["IncrementsTime"] != DBNull.Value
                    ? Convert.ToInt32(dtHeaderData.Rows[0]["IncrementsTime"])
                    : 0,
                dtHeaderData.Rows[0]["DirectionType"] != DBNull.Value
                    ? Convert.ToInt32(dtHeaderData.Rows[0]["DirectionType"])
                    : 0,
                dtHeaderData.Rows[0]["TaskEnabled"] != DBNull.Value
                    ? Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"])
                    : false,
                      false
            );

            try
            {
                IntegrationTask.InsertIntegrationLog(
                    objCommonIntegrationData.strConnection,
                    objCommonIntegrationData.IntegrationFrameworkHeaderID,
                    $"Starting File OUTBOUND Integration | HeaderID: {objCommonIntegrationData.IntegrationFrameworkHeaderID}",
                    "ProcessFileOutbound"
                );

                //  Read configuration

                string fileNameTemplate = Convert.ToString(dtHeaderData.Rows[0]["FileName"]) ?? string.Empty;
                string networkFolder = Convert.ToString(dtHeaderData.Rows[0]["NetworkFolder"]) ?? string.Empty;

                //  Handle DBNull safely
                int exportFolderType = dtHeaderData.Rows[0]["ExportFolderLocationType"] != DBNull.Value
                    ? Convert.ToInt32(dtHeaderData.Rows[0]["ExportFolderLocationType"])
                    : (int)ExportFolderLocationType.Local; // Default to Local if NULL

                if (string.IsNullOrWhiteSpace(fileNameTemplate))
                    throw new Exception("Outbound FileName is missing.");

                if (exportFolderType == (int)ExportFolderLocationType.Local &&
                    string.IsNullOrWhiteSpace(networkFolder))
                    throw new Exception("NetworkFolder is missing for Local outbound.");

                //NOTE:This below code for the file name generation if we want the date and time at the end of the file name

                //string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                //finalFileName = fileNameTemplate.Contains("{")
                //? fileNameTemplate
                //.Replace("{yyyyMMdd}", DateTime.Now.ToString("yyyyMMdd"))
                //.Replace("{yyyyMMddHHmmss}", timestamp)
                //: $"{Path.GetFileNameWithoutExtension(fileNameTemplate)}_{timestamp}{Path.GetExtension(fileNameTemplate)}";

                //  Generate file name
                finalFileName = fileNameTemplate.Contains("{")
                    ? fileNameTemplate
                        .Replace("{yyyyMMdd}", "")
                        .Replace("{yyyyMMddHHmmss}", "")
                    : fileNameTemplate;   // No timestamp added

                //fileExtension = Path.GetExtension(finalFileName).ToLower();
                var fileType = GetExportFileType(finalFileName);

                IntegrationTask.InsertIntegrationLog(
                    objCommonIntegrationData.strConnection,
                    objCommonIntegrationData.IntegrationFrameworkHeaderID,
                    $"Outbound file name generated | File: {finalFileName}",
                    "ProcessFileOutbound"
                );

                //  Execute query
                DataTable outboundData;

                //  Decide mode
                bool isQueryMode =
                    dtHeaderData.Columns.Contains("QueryId")
                    && dtHeaderData.Rows[0]["QueryId"] != DBNull.Value
                    && Convert.ToInt32(dtHeaderData.Rows[0]["QueryId"]) > 0;

                if (isQueryMode)
                {

                    //  QUERY MODE

                    int queryId = Convert.ToInt32(dtHeaderData.Rows[0]["QueryId"]);

                    string sql = GetQueryTextByQueryId(
                        objCommonIntegrationData.strConnection,
                        queryId
                    );

                    if (string.IsNullOrWhiteSpace(sql))
                        throw new Exception("Query text not found for outbound.");

                    outboundData = new DataTable();
                    using (var conn = new SqlConnection(objCommonIntegrationData.strConnection))
                    {
                        conn.Open();
                        using var reader = conn.ExecuteReader(sql);
                        outboundData.Load(reader);
                    }
                }
                else
                {

                    // ENTITY MODE

                    int entityId = Convert.ToInt32(dtHeaderData.Rows[0]["Entity"]);

                    outboundData = GetEntityDataForExport(
                        objCommonIntegrationData.strConnection,
                        entityId,
                        objCommonIntegrationData.IntegrationFrameworkHeaderID
                    );

                    if (outboundData == null || outboundData.Rows.Count == 0)
                        throw new Exception("No data found for outbound entity export.");
                }

                //  Build CSV
                char delimiter = dtHeaderData.Rows[0]["DelimiterCharacter"] != DBNull.Value
                    ? Convert.ToChar(dtHeaderData.Rows[0]["DelimiterCharacter"])
                    : ',';

                var sb = new StringBuilder();

                sb.AppendLine(string.Join(
                    delimiter,
                    outboundData.Columns.Cast<DataColumn>()
                        .Select(c => EscapeCsvValue(c.ColumnName, delimiter))
                ));

                foreach (DataRow row in outboundData.Rows)
                {
                    sb.AppendLine(string.Join(
                        delimiter,
                        outboundData.Columns.Cast<DataColumn>()
                            .Select(c =>
                            {
                                var value = row[c];

                                if (value == DBNull.Value || value == null)
                                    return string.Empty;

                                //NOTE: This is the code for signature we want to show is same as the DB format

                                //if (value is byte[] bytes)
                                //    return "0x" + BitConverter.ToString(bytes).Replace("-", "");

                                if (value is byte[])
                                    return value.ToString();

                                return EscapeCsvValue(value.ToString(), delimiter);
                            })
                    ));
                }

                if (exportFolderType == (int)ExportFolderLocationType.Local)
                {
                    Directory.CreateDirectory(networkFolder);

                    string fullPath = Path.Combine(networkFolder, finalFileName);
                    //string ext = Path.GetExtension(finalFileName).ToLower();

                    //if (ext == ".csv")
                    if (fileType == ExportFileType.Csv)
                    {
                        File.WriteAllText(fullPath, sb.ToString(), Encoding.UTF8);
                    }
                    //else if (ext == ".xlsx")
                    else if (fileType == ExportFileType.Xlsx)
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var ws = workbook.Worksheets.Add("Sheet1");

                            for (int c = 0; c < outboundData.Columns.Count; c++)
                            {
                                ws.Cell(1, c + 1)
                                    .SetValue(outboundData.Columns[c].ColumnName);
                            }

                            for (int r = 0; r < outboundData.Rows.Count; r++)
                            {
                                for (int c = 0; c < outboundData.Columns.Count; c++)
                                {
                                    var value = outboundData.Rows[r][c];

                                    ws.Cell(r + 2, c + 1)
                                        .SetValue(
                                            value == DBNull.Value
                                                ? string.Empty
                                                : value.ToString()
                                        );
                                }
                            }

                            workbook.SaveAs(fullPath);
                        }
                    }
                    else
                    {
                        throw new Exception("Unsupported export file type.");
                    }
                }
                else if (exportFolderType == (int)ExportFolderLocationType.SFTP)
                {
                    string host = dtHeaderData.Rows[0]["SFTPHostName"]?.ToString() ?? string.Empty;
                    string user = dtHeaderData.Rows[0]["SFTPUserName"]?.ToString() ?? string.Empty;
                    string pass = dtHeaderData.Rows[0]["SFTPPassword"]?.ToString() ?? string.Empty;
                    string remoteFolder = dtHeaderData.Rows[0]["SFTPFolder"]?.ToString() ?? string.Empty;

                    // IMPORTANT FIX (UI → SFTP compatibility)
                    if (remoteFolder.Contains(":\\"))
                    {
                        remoteFolder = "/" + Path.GetFileName(
                            remoteFolder.TrimEnd('\\')
                        );
                    }

                    using var sftp = new SftpClient(host, user, pass);
                    sftp.Connect();

                    if (!sftp.Exists(remoteFolder))
                        sftp.CreateDirectory(remoteFolder);

                    string remotePath = $"{remoteFolder}/{finalFileName}";

                    // CSV
                    //if (fileExtension == ".csv")
                    if (fileType == ExportFileType.Csv)
                    {
                        using var ms = new MemoryStream(
                            Encoding.UTF8.GetBytes(sb.ToString())
                        );
                        sftp.UploadFile(ms, remotePath, true);
                    }

                    // XLSX
                    //else if (fileExtension == ".xlsx")
                    else if (fileType == ExportFileType.Xlsx)
                    {
                        using var ms = new MemoryStream();
                        using (var workbook = new XLWorkbook())
                        {
                            var ws = workbook.Worksheets.Add("Sheet1");

                            // Header    
                            for (int c = 0; c < outboundData.Columns.Count; c++)
                                ws.Cell(1, c + 1)
                                    .SetValue(outboundData.Columns[c].ColumnName);

                            // Data
                            for (int r = 0; r < outboundData.Rows.Count; r++)
                            {
                                for (int c = 0; c < outboundData.Columns.Count; c++)
                                {
                                    ws.Cell(r + 2, c + 1)
                                        .SetValue(
                                            outboundData.Rows[r][c] == DBNull.Value
                                                ? string.Empty
                                                : outboundData.Rows[r][c].ToString()
                                        );
                                }
                            }

                            workbook.SaveAs(ms);
                        }

                        ms.Position = 0;
                        sftp.UploadFile(ms, remotePath, true);
                    }
                    else
                    {
                        throw new Exception("Unsupported export file type.");
                    }

                    sftp.Disconnect();
                }

                //  Success status
                IntegrationTask.SaveIntegrationTaskStatuswithFailure(
                    objCommonIntegrationData.strConnection,
                    Convert.ToInt32(dtHeaderData.Rows[0]["ID"]).ToString(),
                    DateTime.Now.Date,
                    true,
                    false,
                    1,
                    dtHeaderData.Rows[0]["IncrementsTime"] != DBNull.Value
                        ? Convert.ToInt32(dtHeaderData.Rows[0]["IncrementsTime"])
                        : 0,
                    dtHeaderData.Rows[0]["DirectionType"] != DBNull.Value
                        ? Convert.ToInt32(dtHeaderData.Rows[0]["DirectionType"])
                        : 0,
                    dtHeaderData.Rows[0]["TaskEnabled"] != DBNull.Value
                        ? Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"])
                        : false,
                    false
                );

                IntegrationTask.InsertIntegrationLog(
                    objCommonIntegrationData.strConnection,
                    objCommonIntegrationData.IntegrationFrameworkHeaderID,
                    $"Outbound File Integration completed successfully | HeaderID: {objCommonIntegrationData.IntegrationFrameworkHeaderID}",
                    "ProcessFileOutbound"
                );
            }
            catch (Exception ex)
            {
                IntegrationTask.InsertIntegrationLog(
                    objCommonIntegrationData.strConnection,
                    objCommonIntegrationData.IntegrationFrameworkHeaderID,
                    $"Outbound File Integration failed | Error: {ex.Message} | StackTrace: {ex.StackTrace}",
                    "ProcessFileOutbound"
                );

                IntegrationTask.SaveIntegrationTaskStatuswithFailure(
                    objCommonIntegrationData.strConnection,
                    Convert.ToInt32(dtHeaderData.Rows[0]["ID"]).ToString(),
                    DateTime.Now.Date,
                    true,
                    true,
                    1,
                    dtHeaderData.Rows[0]["IncrementsTime"] != DBNull.Value
                        ? Convert.ToInt32(dtHeaderData.Rows[0]["IncrementsTime"])
                        : 0,
                    dtHeaderData.Rows[0]["DirectionType"] != DBNull.Value
                        ? Convert.ToInt32(dtHeaderData.Rows[0]["DirectionType"])
                        : 0,
                    dtHeaderData.Rows[0]["TaskEnabled"] != DBNull.Value
                        ? Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"])
                        : false,
                    false
                );

                throw;
            }
        }
        private static ExportFileType GetExportFileType(string fileName)
        {
            string ext = Path.GetExtension(fileName).ToLower();

            return ext switch
            {
                ".csv" => ExportFileType.Csv,
                ".xlsx" => ExportFileType.Xlsx,
                _ => throw new Exception("Unsupported export file type.")
            };
        }


        private static string GetQueryTextByQueryId(string connectionString, int queryId)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new Exception("Connection string missing while reading query.");

            using var conn = new SqlConnection(connectionString);
            conn.Open();

            string sql = @"SELECT DynamicQuery FROM admin.PredefinedQueries WHERE ID = @QueryId ";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@QueryId", queryId);

            var result = cmd.ExecuteScalar();

            if (result is not string queryText || string.IsNullOrWhiteSpace(queryText))
                throw new Exception($"No query found in admin.PredefinedQueries for QueryId = {queryId}");

            return queryText;
        }

        private static DataTable GetEntityDataForExport(string connectionString, int entityId, int integrationHeaderId)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new Exception("Connection string missing for entity export.");

            string entityName;

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string entityQuery = @"SELECT Name FROM config.TableDefination WHERE ID = @EntityId";

                using var cmd = new SqlCommand(entityQuery, conn);
                cmd.Parameters.AddWithValue("@EntityId", entityId);

                var result = cmd.ExecuteScalar();

                entityName = result?.ToString() ?? string.Empty;
            }

            if (string.IsNullOrWhiteSpace(entityName))
                throw new Exception("Entity table not found.");

            var mappedColumns = GetMappedColumnsForOutbound(connectionString, integrationHeaderId);

            if (mappedColumns == null || mappedColumns.Count == 0)
                throw new Exception("No mapped columns found for outbound entity export.");

            DataTable resultTable = new DataTable();

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                foreach (var column in mappedColumns)
                {
                    string mappingTableName = $"{entityName}_{column}";

                    // Check if mapping table exists
                    string tableCheckQuery = @" SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @TableName";

                    using var checkCmd = new SqlCommand(tableCheckQuery, conn);
                    checkCmd.Parameters.AddWithValue("@TableName", mappingTableName);

                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        //  This is CheckboxGroup or MultiSelect
                        string sql = $@"SELECT * FROM [app].[{mappingTableName}]";

                        using var da = new SqlDataAdapter(sql, conn);
                        da.Fill(resultTable);

                        return resultTable; // return immediately (separate file logic)
                    }
                }

                //  If no mapping table found → normal entity export
                string columnList = string.Join(", ", mappedColumns.Select(c => $"[{c}]"));

                string mainSql = $@"SELECT {columnList} FROM [app].[{entityName}]";

                using var daMain = new SqlDataAdapter(mainSql, conn);
                daMain.Fill(resultTable);
            }

            return resultTable;
        }

        private static List<string> GetMappedColumnsForOutbound(string connectionString, int integrationHeaderId)
        {
            var columns = new List<string>();

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
        SELECT FD.Name
        FROM admin.FileIntegrationDetail FID
        INNER JOIN config.FieldDefination FD
            ON FD.ID = FID.FieldDefinitionID
        WHERE FID.HeaderConfigurationID = @HeaderId
        ORDER BY FID.ID ";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@HeaderId", integrationHeaderId);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    columns.Add(reader.GetString(0));
                }
            }

            return columns;
        }

        #endregion

        #region RestpullIntegration
        private static void ProcessRESTPullIntegration(CommonIntegrationData objCommonIntegrationData)
        {
            var errors = new List<ErrorLog>();
            bool isProcessed = false;

            DataTable dtHeaderData = IntegrationTask.GetRESTPullIntegrationFrameworkHeaderData(objCommonIntegrationData.strConnection, objCommonIntegrationData.HeaderID);
            if (dtHeaderData != null && dtHeaderData.Rows.Count > 0)
            {
                var intUserID = 0;
                try
                {
                    //intUserID = GetUserID(objCommonIntegrationData.strConnection);
                    //var DefaultLanguageId = GetLanguageIDByUserID(objCommonIntegrationData.strConnection, intUserID);
                    DateTime minDate = new DateTime(1753, 1, 1);
                    var lastRunDate = Convert.ToString(dtHeaderData.Rows[0]["LastRun"]) == "" ? minDate.ToString() : Convert.ToString(dtHeaderData.Rows[0]["LastRun"]);

                    int intAuthenticationType = Convert.ToInt16(dtHeaderData.Rows[0]["AuthenticationType"]);
                    string strAuthenticationTypeName = string.Empty;
                    if (intAuthenticationType == Convert.ToInt16(AuthenticationType.NoAuth))
                    {
                        strAuthenticationTypeName = "NoAuth";
                    }
                    else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.APIKey))
                    {
                        strAuthenticationTypeName = "APIKey";
                    }
                    else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.UserNamePassword))
                    {
                        strAuthenticationTypeName = "UserNamePassword";
                    }
                    else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.OAUTH))
                    {
                        strAuthenticationTypeName = "OAUTH";
                    }
                    else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.BasicAuth))
                    {
                        strAuthenticationTypeName = "Basic Authentication";
                    }

                    if (!string.IsNullOrEmpty(objCommonIntegrationData.strCustomerID))
                    {
                        Console.WriteLine("Process REST Pull Integration (For CustomerID : " + objCommonIntegrationData.strCustomerID + ") : " + Convert.ToString(dtHeaderData.Rows[0]["Name"]).Trim() + " AuthenticationType: " + strAuthenticationTypeName);
                    }
                    else
                    {
                        Console.WriteLine("Process REST Pull Integration : " + Convert.ToString(dtHeaderData.Rows[0]["Name"]) + " AuthenticationType: " + strAuthenticationTypeName);
                    }

                    DataTable dtDetail = IntegrationTask.GetRESTPullIntegrationFrameworkDetailData(objCommonIntegrationData.strConnection, objCommonIntegrationData.HeaderID);

                    Console.WriteLine($"\n[MAPPING-CONFIG] ========== Field Mappings Loaded ==========");
                    Console.WriteLine($"[MAPPING-CONFIG] Total mapping rows: {dtDetail?.Rows.Count ?? 0}");

                    if (dtDetail != null && dtDetail.Rows.Count > 0)
                    {
                        Console.WriteLine($"[MAPPING-CONFIG] Mapping details:");
                        foreach (DataRow row in dtDetail.Rows)
                        {
                            string respField = row["ResponseField"]?.ToString() ?? "";
                            string entityFieldId = row["EntityFieldId"]?.ToString() ?? "";
                            string detailEntityFieldId = row["DetailEntityFieldId"]?.ToString() ?? "";
                            string detailTableId = row["DetailTableId"]?.ToString() ?? "";
                            string mappingType = row["MappingType"]?.ToString() ?? "";

                            Console.WriteLine($"  ResponseField: '{respField}', EntityFieldId: {entityFieldId}, DetailEntityFieldId: {detailEntityFieldId}, DetailTableId: {detailTableId}, MappingType: {mappingType}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"[MAPPING-CONFIG] ❌ WARNING: No field mappings found!");
                    }
                    Console.WriteLine($"[MAPPING-CONFIG] ==========================================\n");

                    // Get Header mappings

                    //DataTable dtDetail = new DataTable();
                    DataTable Detail = new DataTable();
                    string TemplateTableID = "2"; // ideally from DB/config

                    //DataTable dtDetail = IntegrationTask.GetRESTPullIntegrationFrameworkDetailData(objCommonIntegrationData.strConnection, objCommonIntegrationData.HeaderID);
                    DataTable dtReqParams = IntegrationTask.GetRESTAPIsRequestParameters(objCommonIntegrationData.strConnection, objCommonIntegrationData.HeaderID);
                    DataTable dtGraphQLParams = new DataTable();
                    DataTable dtWithoutGraphQLParams = new DataTable();

                    // Filter GraphQL parameters (ParameterType = 'GraphQL')
                    var rowsGraphQLParams = dtReqParams.AsEnumerable().Where(x =>
                        x.Field<string>("ParameterType")?.Equals("GraphQL", StringComparison.OrdinalIgnoreCase) == true);
                    if (rowsGraphQLParams.Any())
                    {
                        dtGraphQLParams = rowsGraphQLParams.CopyToDataTable();
                    }

                    // Filter non-GraphQL parameters
                    var rowsWithoutGraphQLParams = dtReqParams.AsEnumerable().Where(x =>
                        !string.Equals(x.Field<string>("ParameterType"), "GraphQL", StringComparison.OrdinalIgnoreCase));
                    if (rowsWithoutGraphQLParams.Any())
                    {
                        dtWithoutGraphQLParams = rowsWithoutGraphQLParams.CopyToDataTable();
                    }
                    DataTable objLogin;
                    var fieldCollectionlist = new List<FieldCollections>();
                    if (dtDetail != null && dtDetail.Rows.Count > 0)
                    {

                        var entityId = Convert.ToInt32(dtHeaderData.Rows[0]["Entity"]);
                        var tableName = GetEntityTableName(objCommonIntegrationData.strConnection, entityId);


                        int taskStatusId = IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(dtHeaderData.Rows[0]["ID"]), DateTime.Now.Date, false, false, 2, 0, 0, Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]), false);

                        bool IsExist = (taskStatusId > 0);
                        IsExist = false;
                        if (!IsExist)
                        {
                            try
                            {

                                objLogin = new DataTable();

                                string strTableName = tableName;

                                DataTable dt = dtDetail;
                                if (dt != null && dt.Rows.Count > 0)
                                {
                                    string strAPIURL = Convert.ToString(dtHeaderData.Rows[0]["APIURL"]).Trim();
                                    string strAPIKeyName = Convert.ToString(dtHeaderData.Rows[0]["APIKeyName"]).Trim();
                                    string strAPIKeyValue = Convert.ToString(dtHeaderData.Rows[0]["APIKeyValue"]).Trim();

                                    if (dtGraphQLParams != null && dtGraphQLParams.Rows.Count > 0)
                                    {
                                        if (Convert.ToBoolean(dtHeaderData.Rows[0]["ParameterType"]) == Convert.ToBoolean(RESTPullAPIParameterType.URLParameter))
                                        {
                                            if (!string.IsNullOrEmpty(strAPIKeyValue.Trim()))
                                            {
                                                strAPIURL = strAPIURL + "/" + strAPIKeyValue;
                                            }
                                        }
                                        else
                                        {
                                            strAPIURL = strAPIURL.TrimEnd('/') + "?" + strAPIKeyName + "=" + strAPIKeyValue;
                                        }

                                        object inputJson = CallGraphQLAsync(strAPIURL, Convert.ToString(dtGraphQLParams.Rows[0]["GraphQLQuery"]).Trim()).Result;

                                        if (inputJson != DBNull.Value)
                                        {
                                            string strAPIResponse = Convert.ToString(inputJson);
                                            //string strAPIResponse = Convert.ToString(dtHeaderData.Rows[0]["RestPullResponse"]).Trim();
                                            dynamic apiResponse = Newtonsoft.Json.JsonConvert.DeserializeObject(strAPIResponse);

                                            ExceptionWriter.WriteLogEntry("Rest Pull GraphQL Response for customer ID " + objCommonIntegrationData.strCustomerID + " " + DateTime.Now.ToString());
                                            ExceptionWriter.WriteLogEntry("Rest Pull GraphQL Response " + Convert.ToString(apiResponse) + " " + DateTime.Now.ToString());

                                            if (apiResponse != null)
                                            {
                                                if (apiResponse.GetType() == typeof(Newtonsoft.Json.Linq.JObject) || apiResponse.GetType() == typeof(Newtonsoft.Json.Linq.JValue) || apiResponse == null)
                                                {
                                                    var properties = apiResponse.Properties();
                                                    foreach (var property in properties)
                                                    {
                                                        if (property.Value.GetType() == typeof(Newtonsoft.Json.Linq.JObject) || property.Value.GetType() == typeof(Newtonsoft.Json.Linq.JArray))
                                                        {
                                                            Newtonsoft.Json.Linq.JArray array = Newtonsoft.Json.Linq.JArray.Parse(property.Value.ToString());
                                                            foreach (Newtonsoft.Json.Linq.JToken jToken in array)
                                                            {
                                                                Newtonsoft.Json.Linq.JObject ObjinputValues = Newtonsoft.Json.Linq.JObject.FromObject(jToken);
                                                                List<Tuple<string, string>> fieldNames = SaveRESTPullIntegrationData(ObjinputValues, dt, strTableName, objCommonIntegrationData.strConnection, intUserID, objCommonIntegrationData.HeaderID, Convert.ToInt32(objCommonIntegrationData.strCustomerID), fieldCollectionlist, errors);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            List<Tuple<string, string>> fieldNames = SaveRESTPullIntegrationData(property, dt, strTableName, objCommonIntegrationData.strConnection, intUserID, objCommonIntegrationData.HeaderID, Convert.ToInt32(objCommonIntegrationData.strCustomerID), fieldCollectionlist, errors);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    List<Tuple<string, string>> fieldNames = SaveRESTPullIntegrationData(apiResponse, dt, strTableName, objCommonIntegrationData.strConnection, intUserID, objCommonIntegrationData.HeaderID, Convert.ToInt32(objCommonIntegrationData.strCustomerID), fieldCollectionlist, errors);
                                                }
                                            }
                                        }
                                    }

                                    #region NoAuth
                                    if (intAuthenticationType == Convert.ToInt16(AuthenticationType.NoAuth))
                                    {
                                        Console.WriteLine("[NoAuth] Processing request without authentication...");

                                        // Build URL with parameters if any
                                        string apiUrl = strAPIURL;

                                        if (dtWithoutGraphQLParams != null && dtWithoutGraphQLParams.Rows.Count > 0)
                                        {
                                            StringBuilder strURLParameters = new StringBuilder();
                                            foreach (DataRow drparms in dtWithoutGraphQLParams.Rows)
                                            {
                                                string strFName = Convert.ToString(drparms["ParameterName"]).Trim();
                                                string strParameterValue = string.Empty;

                                                if (!string.IsNullOrEmpty(drparms["DataType"].ToString().Trim()))
                                                {
                                                    int Offset = (!string.IsNullOrEmpty(drparms["Offset"].ToString().Trim())) ? Convert.ToInt32(drparms["Offset"].ToString()) : 0;

                                                    if (drparms["DataType"].ToString() == "Date")
                                                    {
                                                        int Typeindex = Convert.ToInt32(drparms["DateType"].ToString());
                                                        if (Typeindex == 1) // Specified Date
                                                        {
                                                            if (Offset != 0)
                                                            {
                                                                DateTime value = Convert.ToDateTime(Convert.ToString(drparms["ParameterValue"]));
                                                                var endDate = value.AddDays(Offset);
                                                                strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                            }
                                                            else
                                                            {
                                                                strParameterValue = Convert.ToDateTime(Convert.ToString(drparms["ParameterValue"])).ToString("yyyy-MM-dd");
                                                            }
                                                        }
                                                        else if (Typeindex == 2) // Current Date
                                                        {
                                                            if (Offset != 0)
                                                            {
                                                                DateTime value = DateTime.Now;
                                                                var endDate = value.AddDays(Offset);
                                                                strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                            }
                                                            else
                                                            {
                                                                strParameterValue = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                            }
                                                        }
                                                        else if (Typeindex == 3) // Beginning Of Month
                                                        {
                                                            if (Offset != 0)
                                                            {
                                                                DateTime currunt = DateTime.Now;
                                                                var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                var endDate = startDate.AddDays(Offset);
                                                                strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                            }
                                                            else
                                                            {
                                                                DateTime currunt = DateTime.Now;
                                                                var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                strParameterValue = Convert.ToDateTime(startDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                            }
                                                        }
                                                        else if (Typeindex == 4) // End Of Month
                                                        {
                                                            if (Offset != 0)
                                                            {
                                                                DateTime currunt = DateTime.Now;
                                                                var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                var endDate = startDate.AddMonths(1).AddDays(-1);
                                                                var finalDate = endDate.AddDays(Offset);
                                                                strParameterValue = Convert.ToDateTime(finalDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                            }
                                                            else
                                                            {
                                                                DateTime currunt = DateTime.Now;
                                                                var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                var endDate = startDate.AddMonths(1).AddDays(-1);
                                                                strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                            }
                                                        }
                                                        else if (Typeindex == 5) // Last Run (DateTime)
                                                        {
                                                            DateTime lastRunDateTime = Convert.ToDateTime(lastRunDate);
                                                            lastRunDateTime = DateTime.SpecifyKind(lastRunDateTime, DateTimeKind.Utc);
                                                            if (Offset != 0)
                                                            {
                                                                var _lastRunDate = lastRunDateTime.AddDays(Offset);
                                                                strParameterValue = Convert.ToDateTime(_lastRunDate).ToString("yyyy-MM-dd hh:mm:ss", CultureInfo.InvariantCulture);
                                                            }
                                                            else
                                                            {
                                                                strParameterValue = lastRunDateTime.ToString("yyyy-MM-dd hh:mm:ss", CultureInfo.InvariantCulture);
                                                            }
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    strParameterValue = Convert.ToString(drparms["ParameterValue"]);
                                                }

                                                strURLParameters.AppendLine("&" + strFName + "=" + strParameterValue);
                                            }

                                            if (!string.IsNullOrEmpty(Convert.ToString(strURLParameters)))
                                            {
                                                char separator = apiUrl.Contains('?') ? '&' : '?';
                                                apiUrl = apiUrl.TrimEnd('/') + separator + Convert.ToString(strURLParameters).Trim().Replace("\r\n", "").TrimStart('&');
                                            }
                                        }

                                        // Add format=json if not present
                                        if (!apiUrl.Contains("format=json"))
                                        {
                                            char separator = apiUrl.Contains('?') ? '&' : '?';
                                            apiUrl = apiUrl + separator + "format=json";
                                        }

                                        Console.WriteLine($"[NoAuth] Making API call to: {apiUrl}");

                                        // Make the API call without authentication
                                        object objAPI = GetNoAuthAPI<object>(apiUrl).GetAwaiter().GetResult();

                                        if (objAPI != DBNull.Value)
                                        {
                                            var jsonText = objAPI.ToString().Trim();
                                            Console.WriteLine($"\n[NoAuth-RESPONSE] ========== API Response Received ==========");
                                            Console.WriteLine($"[NoAuth-RESPONSE] Response length: {jsonText.Length} characters");
                                            Console.WriteLine($"[NoAuth-RESPONSE] First 500 chars: {jsonText.Substring(0, Math.Min(500, jsonText.Length))}");

                                            if (string.IsNullOrWhiteSpace(jsonText))
                                            {
                                                Console.WriteLine("[NoAuth-RESPONSE] ❌ Empty or null JSON response.");
                                                return;
                                            }

                                            JToken inputJson;
                                            try
                                            {
                                                inputJson = JToken.Parse(jsonText);
                                                Console.WriteLine($"[NoAuth-RESPONSE] ✓ JSON parsed successfully");
                                                Console.WriteLine($"[NoAuth-RESPONSE] JSON Type: {inputJson.Type}");
                                                Console.WriteLine($"[NoAuth-RESPONSE] Is Array: {inputJson is JArray}, Is Object: {inputJson is JObject}");
                                            }
                                            catch (Exception parseEx)
                                            {
                                                Console.WriteLine($"[NoAuth-RESPONSE] ❌ Invalid JSON received: {parseEx.Message}");
                                                Console.WriteLine($"[NoAuth-RESPONSE] JSON content: {jsonText}");
                                                return;
                                            }

                                            if (inputJson is JArray array)
                                            {
                                                Console.WriteLine($"[NoAuth-RESPONSE] Processing as ARRAY with {array.Count} items");
                                                int itemIndex = 0;
                                                foreach (var item in array.OfType<JObject>())
                                                {
                                                    itemIndex++;
                                                    Console.WriteLine($"[NoAuth-RESPONSE] Saving array item #{itemIndex}...");
                                                    SaveRESTPullIntegrationData(item, dtDetail, strTableName,
                                                        objCommonIntegrationData.strConnection, intUserID,
                                                        objCommonIntegrationData.HeaderID,
                                                        Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                        fieldCollectionlist, errors);
                                                }
                                                Console.WriteLine($"[NoAuth-RESPONSE] ✓ Processed {itemIndex} array items");
                                            }
                                            else if (inputJson is JObject obj)
                                            {
                                                Console.WriteLine($"[NoAuth-RESPONSE] Processing as OBJECT with {obj.Properties().Count()} properties");
                                                foreach (var prop in obj.Properties())
                                                {
                                                    Console.WriteLine($"[NoAuth-RESPONSE] Property: '{prop.Name}', Type: {prop.Value.Type}");

                                                    if (prop.Value is JArray propArray)
                                                    {
                                                        Console.WriteLine($"[NoAuth-RESPONSE] Property '{prop.Name}' is an ARRAY with {propArray.Count} items");
                                                        int itemIndex = 0;
                                                        foreach (var item in propArray.OfType<JObject>())
                                                        {
                                                            itemIndex++;
                                                            Console.WriteLine($"[NoAuth-RESPONSE] Saving nested array item #{itemIndex} from property '{prop.Name}'...");
                                                            SaveRESTPullIntegrationData(item, dtDetail, strTableName,
                                                                objCommonIntegrationData.strConnection, intUserID,
                                                                objCommonIntegrationData.HeaderID,
                                                                Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                                fieldCollectionlist, errors);
                                                        }
                                                        Console.WriteLine($"[NoAuth-RESPONSE] ✓ Processed {itemIndex} items from property '{prop.Name}'");
                                                    }
                                                    else if (prop.Value is JObject singleObj)
                                                    {
                                                        Console.WriteLine($"[NoAuth-RESPONSE] Property '{prop.Name}' is a single OBJECT, saving...");
                                                        SaveRESTPullIntegrationData(singleObj, dtDetail, strTableName,
                                                            objCommonIntegrationData.strConnection, intUserID,
                                                            objCommonIntegrationData.HeaderID,
                                                            Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                            fieldCollectionlist, errors);
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine($"[NoAuth-RESPONSE] Skipping property '{prop.Name}' - not an object or array (Type: {prop.Value.Type})");
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                Console.WriteLine($"[NoAuth-RESPONSE] ❌ Unsupported JSON structure received. Type: {inputJson?.Type}");
                                            }

                                            Console.WriteLine($"[NoAuth-RESPONSE] ========== API Response Processing Complete ==========");
                                        }
                                        else
                                        {
                                            Console.WriteLine($"[NoAuth] ERROR: API returned DBNull.Value");
                                        }
                                    }
                                    #endregion

                                    #region APIKey & UserNamePassword
                                    else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.BasicAuth) || intAuthenticationType == Convert.ToInt16(AuthenticationType.APIKey) ||
                                        Convert.ToInt16(dtHeaderData.Rows[0]["AuthenticationType"]) == Convert.ToInt16(AuthenticationType.UserNamePassword))
                                    {
                                        string basicusername = Convert.ToString(dtHeaderData.Rows[0]["BasicAuthUsername"]).Trim();
                                        string basicpassword = Convert.ToString(dtHeaderData.Rows[0]["BasicAuthPassword"]).Trim();
                                        string KeyNameOfUserName = Convert.ToString(dtHeaderData.Rows[0]["KeyNameOfUserName"]).Trim();
                                        string KeyValueOfUserName = Convert.ToString(dtHeaderData.Rows[0]["KeyValueOfUserName"]).Trim();
                                        string KeyNameOfPassword = Convert.ToString(dtHeaderData.Rows[0]["KeyNameOfPassword"]).Trim();
                                        string KeyValueOfPassword = Convert.ToString(dtHeaderData.Rows[0]["KeyValueOfPassword"]).Trim();
                                        string strLoginAPIURL = Convert.ToString(dtHeaderData.Rows[0]["LoginAPIURL"]).Trim();

                                        if (intAuthenticationType == Convert.ToInt16(AuthenticationType.APIKey))
                                        {
                                            if (Convert.ToBoolean(dtHeaderData.Rows[0]["ParameterType"]) == Convert.ToBoolean(RESTPullAPIParameterType.URLParameter))
                                            {

                                                if (dtWithoutGraphQLParams != null && dtWithoutGraphQLParams.Rows.Count > 0)
                                                {
                                                    StringBuilder strURLParameters = new StringBuilder();
                                                    foreach (DataRow drparms in dtWithoutGraphQLParams.Rows)
                                                    {
                                                        string strFName = Convert.ToString(drparms["ParameterName"]).Trim();
                                                        string strParameterValue = string.Empty;
                                                        string strDataType = string.Empty;

                                                        if (!string.IsNullOrEmpty(drparms["DataType"].ToString().Trim()))
                                                        {
                                                            int Offset = (!string.IsNullOrEmpty(drparms["Offset"].ToString().Trim())) ? Convert.ToInt32(drparms["Offset"].ToString()) : 0;

                                                            if (drparms["DataType"].ToString() == "Date")//Data Type =Date
                                                            {
                                                                int Typeindex = Convert.ToInt32(drparms["DateType"].ToString());
                                                                if (Typeindex == 1)//"Specified Date"
                                                                {
                                                                    if (Offset != 0)
                                                                    {
                                                                        DateTime value = Convert.ToDateTime(Convert.ToString(drparms["ParameterValue"]));
                                                                        var endDate = value.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        strParameterValue = Convert.ToDateTime(Convert.ToString(drparms["ParameterValue"])).ToString("yyyy-MM-dd");
                                                                    }
                                                                }
                                                                else if (Typeindex == 2)//"Current Date"
                                                                {
                                                                    if (Offset != 0)
                                                                    {
                                                                        DateTime value = DateTime.Now;
                                                                        var endDate = value.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        strParameterValue = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                }
                                                                else if (Typeindex == 3)//"Beginning Of Month"
                                                                {
                                                                    if (Offset != 0)
                                                                    {
                                                                        DateTime currunt = DateTime.Now;
                                                                        var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                        var endDate = startDate.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        DateTime currunt = DateTime.Now;
                                                                        var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                        strParameterValue = Convert.ToDateTime(startDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                }
                                                                else if (Typeindex == 4)//"End Of Month"
                                                                {
                                                                    if (Offset != 0)
                                                                    {
                                                                        DateTime currunt = DateTime.Now;
                                                                        var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                        var endDate = startDate.AddMonths(1).AddDays(-1);
                                                                        var finalDate = endDate.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(finalDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        DateTime currunt = DateTime.Now;
                                                                        var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                        var endDate = startDate.AddMonths(1).AddDays(-1);
                                                                        strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }

                                                                }
                                                                else if (Typeindex == 5)//"Last Run (DateTime)"
                                                                {
                                                                    DateTime lastRunDateTime = Convert.ToDateTime(lastRunDate);
                                                                    lastRunDateTime = DateTime.SpecifyKind(lastRunDateTime, DateTimeKind.Utc);
                                                                    if (Offset != 0)
                                                                    {
                                                                        var _lastRunDate = lastRunDateTime.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(_lastRunDate).ToString("yyyy-MM-dd hh:mm:ss", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        strParameterValue = lastRunDateTime.ToString("yyyy-MM-dd hh:mm:ss", CultureInfo.InvariantCulture);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            strParameterValue = Convert.ToString(drparms["ParameterValue"]);
                                                        }

                                                        strURLParameters.AppendLine("&" + strFName + "=" + strParameterValue);
                                                    }
                                                    if (!string.IsNullOrEmpty(Convert.ToString(strURLParameters)))
                                                    {
                                                        strAPIURL = strAPIURL.TrimEnd('/') + "?" + strAPIKeyName + "=" + strAPIKeyValue + Convert.ToString(strURLParameters).Trim().Replace("\r\n", "") + "&format=json";
                                                    }
                                                }
                                                else
                                                {
                                                    strAPIURL = strAPIURL.TrimEnd('/') + "?" + strAPIKeyName + "=" + strAPIKeyValue + "&format=json";
                                                }
                                            }
                                            else
                                            {
                                                objLogin.Columns.Add(strAPIKeyName);
                                                DataRow drHeaderParms;
                                                drHeaderParms = objLogin.NewRow();

                                                drHeaderParms[strAPIKeyName] = strAPIKeyValue;
                                                objLogin.Rows.Add(drHeaderParms);

                                                if (dtWithoutGraphQLParams != null && dtWithoutGraphQLParams.Rows.Count > 0)
                                                {
                                                    StringBuilder strURLParameters = new StringBuilder();
                                                    foreach (DataRow drparms in dtWithoutGraphQLParams.Rows)
                                                    {
                                                        string strFName = Convert.ToString(drparms["ParameterName"]).Trim();
                                                        string strParameterValue = string.Empty;
                                                        string strDataType = string.Empty;

                                                        if (!string.IsNullOrEmpty(drparms["DataType"].ToString().Trim()))
                                                        {
                                                            int Offset = (!string.IsNullOrEmpty(drparms["Offset"].ToString().Trim())) ? Convert.ToInt32(drparms["Offset"].ToString()) : 0;

                                                            if (drparms["DataType"].ToString() == "Date")//Data Type =Date
                                                            {
                                                                int Typeindex = Convert.ToInt32(drparms["DateType"].ToString());
                                                                if (Typeindex == 1)//"Specified Date"
                                                                {
                                                                    if (Offset != 0)
                                                                    {
                                                                        DateTime value = Convert.ToDateTime(Convert.ToString(drparms["ParameterValue"]));
                                                                        var endDate = value.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        strParameterValue = Convert.ToDateTime(Convert.ToString(drparms["ParameterValue"])).ToString("yyyy-MM-dd");
                                                                    }
                                                                }
                                                                else if (Typeindex == 2)//"Current Date"
                                                                {
                                                                    if (Offset != 0)
                                                                    {
                                                                        DateTime value = DateTime.Now;
                                                                        var endDate = value.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        strParameterValue = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                }
                                                                else if (Typeindex == 3)//"Beginning Of Month"
                                                                {
                                                                    if (Offset != 0)
                                                                    {
                                                                        DateTime currunt = DateTime.Now;
                                                                        var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                        var endDate = startDate.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        DateTime currunt = DateTime.Now;
                                                                        var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                        strParameterValue = Convert.ToDateTime(startDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                }
                                                                else if (Typeindex == 4)//"End Of Month"
                                                                {
                                                                    if (Offset != 0)
                                                                    {
                                                                        DateTime currunt = DateTime.Now;
                                                                        var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                        var endDate = startDate.AddMonths(1).AddDays(-1);
                                                                        var finalDate = endDate.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(finalDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        DateTime currunt = DateTime.Now;
                                                                        var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                        var endDate = startDate.AddMonths(1).AddDays(-1);
                                                                        strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }

                                                                }
                                                                else if (Typeindex == 5)//"Last Run (DateTime)"
                                                                {
                                                                    DateTime lastRunDateTime = Convert.ToDateTime(lastRunDate);
                                                                    lastRunDateTime = DateTime.SpecifyKind(lastRunDateTime, DateTimeKind.Utc);
                                                                    if (Offset != 0)
                                                                    {
                                                                        var _lastRunDate = lastRunDateTime.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(_lastRunDate).ToString("yyyy-MM-dd hh:mm:ss", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        strParameterValue = lastRunDateTime.ToString("yyyy-MM-dd hh:mm:ss", CultureInfo.InvariantCulture);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            strParameterValue = Convert.ToString(drparms["ParameterValue"]);
                                                        }

                                                        if (Convert.ToInt32(drparms["RequestParameterType"]) == (int)EnumRequestParameterType.URLParameter)
                                                        {
                                                            strURLParameters.AppendLine("&" + strFName + "=" + strParameterValue.Trim().Replace("\r\n", ""));
                                                        }
                                                        else
                                                        {
                                                            objLogin.Columns.Add(strFName);
                                                            //drHeaderParms = objLogin.NewRow();
                                                            drHeaderParms[strFName] = strParameterValue.Trim();
                                                            //objLogin.Rows.Add(drHeaderParms);
                                                            objLogin.AcceptChanges();
                                                        }
                                                    }
                                                    if (!string.IsNullOrEmpty(Convert.ToString(strURLParameters)))
                                                    {
                                                        strAPIURL = strAPIURL.TrimEnd('/') + "?" + strAPIKeyName + "=" + strAPIKeyValue + Convert.ToString(strURLParameters).Trim().Replace("\r\n", "") + "&format=json";
                                                    }
                                                }
                                            }
                                            var apiUrl = strAPIURL;
                                            if (!apiUrl.Contains("format=json"))
                                            {
                                                apiUrl = apiUrl.Contains("?") ? $"{apiUrl}&format=json" : $"{apiUrl}?format=json";
                                            }

                                            object objAPI = GetLoginAPISingle<object>(apiUrl, Convert.ToBoolean(dtHeaderData.Rows[0]["ParameterType"]), objLogin, AuthenticationType.APIKey).GetAwaiter().GetResult();

                                            if (objAPI != DBNull.Value)
                                            {
                                                var jsonText = objAPI.ToString().Trim();
                                                Console.WriteLine($"\n[API-RESPONSE] ========== API Response Received ==========");
                                                Console.WriteLine($"[API-RESPONSE] Response length: {jsonText.Length} characters");
                                                Console.WriteLine($"[API-RESPONSE] First 500 chars: {jsonText.Substring(0, Math.Min(500, jsonText.Length))}");

                                                if (string.IsNullOrWhiteSpace(jsonText))
                                                {
                                                    Console.WriteLine("[API-RESPONSE] ❌ Empty or null JSON response.");
                                                    return;
                                                }

                                                JToken inputJson;

                                                try
                                                {
                                                    inputJson = JToken.Parse(jsonText);
                                                    Console.WriteLine($"[API-RESPONSE] ✓ JSON parsed successfully");
                                                    Console.WriteLine($"[API-RESPONSE] JSON Type: {inputJson.Type}");
                                                    Console.WriteLine($"[API-RESPONSE] Is Array: {inputJson is JArray}, Is Object: {inputJson is JObject}");
                                                }
                                                catch (Exception parseEx)
                                                {
                                                    Console.WriteLine($"[API-RESPONSE] ❌ Invalid JSON received: {parseEx.Message}");
                                                    Console.WriteLine($"[API-RESPONSE] JSON content: {jsonText}");
                                                    return;
                                                }

                                                if (inputJson is JArray array)
                                                {
                                                    Console.WriteLine($"[API-RESPONSE] Processing as ARRAY with {array.Count} items");
                                                    int itemIndex = 0;
                                                    foreach (var item in array.OfType<JObject>())
                                                    {
                                                        itemIndex++;
                                                        Console.WriteLine($"[API-RESPONSE] Saving array item #{itemIndex}...");
                                                        SaveRESTPullIntegrationData(item, dtDetail, strTableName,
                                                            objCommonIntegrationData.strConnection, intUserID,
                                                            objCommonIntegrationData.HeaderID,
                                                            Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                            fieldCollectionlist, errors);
                                                    }
                                                    Console.WriteLine($"[API-RESPONSE] ✓ Processed {itemIndex} array items");
                                                }
                                                else if (inputJson is JObject obj)
                                                {
                                                    Console.WriteLine($"[API-RESPONSE] Processing as OBJECT with {obj.Properties().Count()} properties");
                                                    foreach (var prop in obj.Properties())
                                                    {
                                                        Console.WriteLine($"[API-RESPONSE] Property: '{prop.Name}', Type: {prop.Value.Type}");

                                                        if (prop.Value is JArray propArray)
                                                        {
                                                            Console.WriteLine($"[API-RESPONSE] Property '{prop.Name}' is an ARRAY with {propArray.Count} items");
                                                            int itemIndex = 0;
                                                            foreach (var item in propArray.OfType<JObject>())
                                                            {
                                                                itemIndex++;
                                                                Console.WriteLine($"[API-RESPONSE] Saving nested array item #{itemIndex} from property '{prop.Name}'...");
                                                                SaveRESTPullIntegrationData(item, dtDetail, strTableName,
                                                                    objCommonIntegrationData.strConnection, intUserID,
                                                                    objCommonIntegrationData.HeaderID,
                                                                    Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                                    fieldCollectionlist, errors);
                                                            }
                                                            Console.WriteLine($"[API-RESPONSE] ✓ Processed {itemIndex} items from property '{prop.Name}'");
                                                        }
                                                        else if (prop.Value is JObject singleObj)
                                                        {
                                                            Console.WriteLine($"[API-RESPONSE] Property '{prop.Name}' is a single OBJECT, saving...");
                                                            SaveRESTPullIntegrationData(singleObj, dtDetail, strTableName,
                                                                objCommonIntegrationData.strConnection, intUserID,
                                                                objCommonIntegrationData.HeaderID,
                                                                Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                                fieldCollectionlist, errors);
                                                        }
                                                        else
                                                        {
                                                            Console.WriteLine($"[API-RESPONSE] Skipping property '{prop.Name}' - not an object or array (Type: {prop.Value.Type})");
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    Console.WriteLine($"[API-RESPONSE] ❌ Unsupported JSON structure received. Type: {inputJson?.Type}");
                                                }

                                                Console.WriteLine($"[API-RESPONSE] ========== API Response Processing Complete ==========");
                                            }

                                        }
                                        else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.UserNamePassword))
                                        {
                                            string strDecryptedADPassword = string.Empty;
                                            if (!string.IsNullOrEmpty(KeyValueOfPassword.Trim()))
                                            {
                                                try
                                                {
                                                    strDecryptedADPassword = Decrypt(objCommonIntegrationData.strConnection, KeyValueOfPassword, "1234");
                                                }
                                                catch
                                                {
                                                    strDecryptedADPassword = KeyValueOfPassword;
                                                }
                                            }

                                            bool paramTypeForLoginAPI = dtHeaderData.Rows[0]["ParameterTypeForLoginAPI"] != DBNull.Value && Convert.ToBoolean(dtHeaderData.Rows[0]["ParameterTypeForLoginAPI"]);

                                            if (paramTypeForLoginAPI)
                                            {
                                                strLoginAPIURL = strLoginAPIURL + "/" + KeyValueOfUserName + "/" + strDecryptedADPassword;
                                            }
                                            else
                                            {
                                                string colUserName = !string.IsNullOrWhiteSpace(KeyNameOfUserName) ? KeyNameOfUserName : "username";
                                                string colPassword = !string.IsNullOrWhiteSpace(KeyNameOfPassword) ? KeyNameOfPassword : "password";

                                                if (!objLogin.Columns.Contains(colUserName))
                                                    objLogin.Columns.Add(colUserName);
                                                if (!objLogin.Columns.Contains(colPassword))
                                                    objLogin.Columns.Add(colPassword);

                                                DataRow drLogin = objLogin.NewRow();
                                                drLogin[colUserName] = KeyValueOfUserName;
                                                drLogin[colPassword] = strDecryptedADPassword;
                                                objLogin.Rows.Add(drLogin);
                                            }

                                            strLoginAPIURL = strLoginAPIURL + "?format=json";

                                            object objLoginAPI = GetLoginAPISingle<object>(
                                                strLoginAPIURL,
                                                paramTypeForLoginAPI,
                                                objLogin,
                                                AuthenticationType.UserNamePassword
                                            ).GetAwaiter().GetResult();

                                            Console.WriteLine("[UserNamePassword] Login API call completed");
                                            objLogin = new DataTable();

                                            if (objLoginAPI != DBNull.Value)
                                            {
                                                Console.WriteLine("[UserNamePassword] Login response received, extracting token...");
                                                dynamic objLogindata = Newtonsoft.Json.Linq.JObject.Parse(objLoginAPI.ToString());
                                                string tokenKeyName = Convert.ToString(dtHeaderData.Rows[0]["TokenKeyNameAfterLogin"]);
                                                Console.WriteLine($"[UserNamePassword] Looking for token key: {tokenKeyName}");
                                                string authorization = null;

                                                try
                                                {
                                                    authorization = objLogindata[tokenKeyName];
                                                    Console.WriteLine($"[UserNamePassword] Token found at root level");
                                                }
                                                catch
                                                {
                                                    Console.WriteLine($"[UserNamePassword] Token not at root, checking nested 'data' object");
                                                    if (objLogindata["data"] != null)
                                                    {
                                                        authorization = objLogindata["data"][tokenKeyName];
                                                        Console.WriteLine($"[UserNamePassword] Token found in data object");
                                                    }
                                                }

                                                if (string.IsNullOrEmpty(authorization))
                                                {
                                                    Console.WriteLine($"[UserNamePassword] ERROR: Token key '{tokenKeyName}' not found in login response");
                                                    Console.WriteLine($"[UserNamePassword] Login response: {objLoginAPI.ToString()}");
                                                    throw new Exception($"Token key '{tokenKeyName}' not found in login response");
                                                }

                                                Console.WriteLine($"[UserNamePassword] Token extracted successfully (length: {authorization.Length})");
                                                strAPIKeyName = "Authorization";
                                                objLogin.Columns.Add(strAPIKeyName);
                                                DataRow drHeaderParms = objLogin.NewRow();
                                                drHeaderParms[strAPIKeyName] = authorization;
                                                objLogin.Rows.Add(drHeaderParms);

                                                if (dtGraphQLParams != null && dtGraphQLParams.Rows.Count > 0)
                                                {
                                                    foreach (DataRow drparms in dtGraphQLParams.Rows)
                                                    {
                                                        string strFName = Convert.ToString(drparms["ParameterName"]).Trim();
                                                        string strParameterValue = string.Empty;
                                                        if (!string.IsNullOrEmpty(Convert.ToString(drparms["ParameterValue"])))
                                                        {
                                                            strParameterValue = Convert.ToString(drparms["ParameterValue"]).Trim();
                                                        }
                                                        objLogin.Columns.Add(strFName);

                                                        drHeaderParms = objLogin.NewRow();

                                                        drHeaderParms[strFName] = strParameterValue;
                                                        objLogin.Rows.Add(drHeaderParms);
                                                    }
                                                }
                                                //}

                                                if (dtWithoutGraphQLParams != null && dtWithoutGraphQLParams.Rows.Count > 0)
                                                {
                                                    StringBuilder strURLParameters = new StringBuilder();
                                                    foreach (DataRow drparms in dtWithoutGraphQLParams.Rows)
                                                    {
                                                        string strFName = Convert.ToString(drparms["ParameterName"]).Trim();
                                                        string strParameterValue = string.Empty;
                                                        string strDataType = string.Empty;

                                                        if (!string.IsNullOrEmpty(drparms["DataType"].ToString().Trim()))
                                                        {
                                                            int Offset = (!string.IsNullOrEmpty(drparms["Offset"].ToString().Trim())) ? Convert.ToInt32(drparms["Offset"].ToString()) : 0;

                                                            if (drparms["DataType"].ToString() == "Date")//Data Type =Date
                                                            {
                                                                int Typeindex = Convert.ToInt32(drparms["DateType"].ToString());
                                                                if (Typeindex == 1)//"Specified Date"
                                                                {
                                                                    if (Offset != 0)
                                                                    {
                                                                        DateTime value = Convert.ToDateTime(Convert.ToString(drparms["ParameterValue"]));
                                                                        var endDate = value.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        strParameterValue = Convert.ToDateTime(Convert.ToString(drparms["ParameterValue"])).ToString("yyyy-MM-dd");
                                                                    }
                                                                }
                                                                else if (Typeindex == 2)//"Current Date"
                                                                {
                                                                    if (Offset != 0)
                                                                    {
                                                                        DateTime value = DateTime.Now;
                                                                        var endDate = value.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        strParameterValue = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                }
                                                                else if (Typeindex == 3)//"Beginning Of Month"
                                                                {
                                                                    if (Offset != 0)
                                                                    {
                                                                        DateTime currunt = DateTime.Now;
                                                                        var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                        var endDate = startDate.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        DateTime currunt = DateTime.Now;
                                                                        var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                        strParameterValue = Convert.ToDateTime(startDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                }
                                                                else if (Typeindex == 4)//"End Of Month"
                                                                {
                                                                    if (Offset != 0)
                                                                    {
                                                                        DateTime currunt = DateTime.Now;
                                                                        var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                        var endDate = startDate.AddMonths(1).AddDays(-1);
                                                                        var finalDate = endDate.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(finalDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        DateTime currunt = DateTime.Now;
                                                                        var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                                                        var endDate = startDate.AddMonths(1).AddDays(-1);
                                                                        strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                                                                    }

                                                                }
                                                                else if (Typeindex == 5)//"Last Run (DateTime)"
                                                                {
                                                                    DateTime lastRunDateTime = Convert.ToDateTime(lastRunDate);
                                                                    lastRunDateTime = DateTime.SpecifyKind(lastRunDateTime, DateTimeKind.Utc);
                                                                    if (Offset != 0)
                                                                    {
                                                                        var _lastRunDate = lastRunDateTime.AddDays(Offset);
                                                                        strParameterValue = Convert.ToDateTime(_lastRunDate).ToString("yyyy-MM-dd hh:mm:ss", CultureInfo.InvariantCulture);
                                                                    }
                                                                    else
                                                                    {
                                                                        strParameterValue = lastRunDateTime.ToString("yyyy-MM-dd hh:mm:ss", CultureInfo.InvariantCulture);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            strParameterValue = Convert.ToString(drparms["ParameterValue"]);
                                                        }

                                                        if (Convert.ToInt32(drparms["RequestParameterType"]) == (int)EnumRequestParameterType.URLParameter)
                                                        {
                                                            strURLParameters.AppendLine("&" + strFName + "=" + strParameterValue.Trim().Replace("\r\n", ""));
                                                        }
                                                        else
                                                        {
                                                            objLogin.Columns.Add(strFName);
                                                            //drHeaderParms = objLogin.NewRow();
                                                            drHeaderParms[strFName] = strParameterValue.Trim();
                                                            //objLogin.Rows.Add(drHeaderParms);
                                                            objLogin.AcceptChanges();
                                                        }
                                                    }

                                                    if (!string.IsNullOrEmpty(Convert.ToString(strURLParameters)))
                                                    {
                                                        strAPIURL = strAPIURL.TrimEnd('/') + "?" + strAPIKeyName + "=" + authorization + Convert.ToString(strURLParameters).Trim().Replace("\r\n", "") + "&format=json";
                                                    }
                                                }
                                                else
                                                {
                                                    strAPIURL = strAPIURL.TrimEnd('/') + "?" + strAPIKeyName + "=" + authorization + "&format=json";
                                                }

                                                var apiUrl = strAPIURL;
                                                if (!apiUrl.Contains("format=json"))
                                                {
                                                    apiUrl = apiUrl.Contains("?") ? $"{apiUrl}&format=json" : $"{apiUrl}?format=json";
                                                }

                                                Console.WriteLine($"[UserNamePassword] Calling actual API with token: {apiUrl}");
                                                Console.WriteLine($"[UserNamePassword] Token will be sent as Authorization header");
                                                object objAPI = GetLoginAPISingle<object>(apiUrl, false, objLogin, AuthenticationType.APIKey).GetAwaiter().GetResult();
                                                Console.WriteLine($"[UserNamePassword] API call completed");

                                                if (objAPI != DBNull.Value)
                                                {
                                                    var jsonText = objAPI.ToString().Trim();
                                                    Console.WriteLine($"\n[API-RESPONSE-UserPass] ========== API Response Received ==========");
                                                    Console.WriteLine($"[API-RESPONSE-UserPass] Response length: {jsonText.Length}");
                                                    Console.WriteLine($"[API-RESPONSE-UserPass] Response preview: {jsonText.Substring(0, Math.Min(500, jsonText.Length))}");

                                                    if (string.IsNullOrWhiteSpace(jsonText))
                                                    {
                                                        Console.WriteLine("[UserNamePassword] Empty or null JSON response.");
                                                        return;
                                                    }

                                                    JToken inputJson;
                                                    try
                                                    {
                                                        inputJson = JToken.Parse(jsonText);
                                                        Console.WriteLine($"[UserNamePassword] JSON parsed successfully. Type: {inputJson.Type}");
                                                    }
                                                    catch (Exception parseEx)
                                                    {
                                                        Console.WriteLine($"[UserNamePassword] Invalid JSON received: {parseEx.Message}");
                                                        return;
                                                    }

                                                    if (inputJson is JArray array)
                                                    {
                                                        Console.WriteLine($"[UserNamePassword] Processing JArray with {array.Count} items");
                                                        foreach (var item in array.OfType<JObject>())
                                                        {
                                                            SaveRESTPullIntegrationData(item, dtDetail, strTableName,
                                                                objCommonIntegrationData.strConnection, intUserID,
                                                                objCommonIntegrationData.HeaderID,
                                                                Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                                fieldCollectionlist, errors);
                                                        }
                                                        Console.WriteLine($"[UserNamePassword] Processed {array.Count} items from array");
                                                    }
                                                    else if (inputJson is JObject obj)
                                                    {
                                                        Console.WriteLine($"[UserNamePassword] Processing JObject with {obj.Properties().Count()} properties");
                                                        foreach (var prop in obj.Properties())
                                                        {
                                                            if (prop.Value is JArray propArray)
                                                            {
                                                                Console.WriteLine($"[UserNamePassword] Found array property '{prop.Name}' with {propArray.Count} items");
                                                                foreach (var item in propArray.OfType<JObject>())
                                                                {
                                                                    SaveRESTPullIntegrationData(item, dtDetail, strTableName,
                                                                        objCommonIntegrationData.strConnection, intUserID,
                                                                        objCommonIntegrationData.HeaderID,
                                                                        Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                                        fieldCollectionlist, errors);
                                                                }
                                                                Console.WriteLine($"[UserNamePassword] Processed {propArray.Count} items from property '{prop.Name}'");
                                                            }
                                                            else if (prop.Value is JObject singleObj)
                                                            {
                                                                Console.WriteLine($"[UserNamePassword] Found object property '{prop.Name}', processing...");
                                                                SaveRESTPullIntegrationData(singleObj, dtDetail, strTableName,
                                                                    objCommonIntegrationData.strConnection, intUserID,
                                                                    objCommonIntegrationData.HeaderID,
                                                                    Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                                    fieldCollectionlist, errors);
                                                            }
                                                            else
                                                            {
                                                                Console.WriteLine($"[UserNamePassword] Skipping non-JSON property: {prop.Name}");
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("[UserNamePassword] Unsupported JSON structure received.");
                                                    }

                                                    Console.WriteLine($"[UserNamePassword] Data processing completed");
                                                }
                                                else
                                                {
                                                    Console.WriteLine($"[UserNamePassword] ERROR: API returned DBNull.Value");
                                                }
                                            }
                                        }

                                        else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.BasicAuth))
                                        {
                                            // Build URL exactly like you built for APIKey  
                                            string apiUrl = strAPIURL;

                                            if (!apiUrl.Contains("format=json"))
                                            {
                                                apiUrl = apiUrl.Contains("?") ? $"{apiUrl}&format=json" : $"{apiUrl}?format=json";
                                            }

                                            // Call API using Basic Auth  
                                            object resultObj = CallAPIUsingBasicAuth<object>(
                                                apiUrl,
                                                basicusername,
                                                basicpassword
                                            ).GetAwaiter().GetResult();

                                            if (resultObj != DBNull.Value)
                                            {
                                                string jsonText = resultObj.ToString().Trim();

                                                if (!string.IsNullOrWhiteSpace(jsonText))
                                                {
                                                    JToken inputJson = JToken.Parse(jsonText);

                                                    // Same parsing logic you used for API Key
                                                    if (inputJson is JArray array)
                                                    {
                                                        foreach (var item in array.OfType<JObject>())
                                                        {
                                                            SaveRESTPullIntegrationData(
                                                                item, dtDetail, strTableName,
                                                                objCommonIntegrationData.strConnection, intUserID,
                                                                objCommonIntegrationData.HeaderID,
                                                                Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                                fieldCollectionlist, errors
                                                            );
                                                        }
                                                    }
                                                    else if (inputJson is JObject obj)
                                                    {
                                                        foreach (var prop in obj.Properties())
                                                        {
                                                            if (prop.Value is JArray arr)
                                                            {
                                                                foreach (var item in arr.OfType<JObject>())
                                                                {
                                                                    SaveRESTPullIntegrationData(
                                                                        item, dtDetail, strTableName,
                                                                        objCommonIntegrationData.strConnection, intUserID,
                                                                        objCommonIntegrationData.HeaderID,
                                                                        Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                                        fieldCollectionlist, errors
                                                                    );
                                                                }
                                                            }
                                                            else if (prop.Value is JObject jObj)
                                                            {
                                                                SaveRESTPullIntegrationData(
                                                                    jObj, dtDetail, strTableName,
                                                                    objCommonIntegrationData.strConnection, intUserID,
                                                                    objCommonIntegrationData.HeaderID,
                                                                    Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                                    fieldCollectionlist, errors
                                                                );
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }


                                    }



                                    #endregion

                                    #region OAuth and Basic Authentication
                                    else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.OAUTH) || intAuthenticationType == Convert.ToInt16(AuthenticationType.BasicAuth))
                                    {
                                        Console.WriteLine($"Processing {strAuthenticationTypeName} authentication...");
                                        var apiUrlVerb = dtHeaderData.Rows[0]["ApiUrlverb"] != DBNull.Value && dtHeaderData.Rows[0]["ApiUrlverb"] != null
                                           ? Convert.ToString(dtHeaderData.Rows[0]["ApiUrlverb"]).Trim()
                                           : "GET";

                                        Method methodForUrl = apiUrlVerb.ToLower() == "POST".ToLower() ? Method.Post : Method.Get;

                                        var tokenizedRequestTemplate = dtHeaderData.Rows[0]["TokenizedRequestTemplate"] != DBNull.Value && dtHeaderData.Rows[0]["TokenizedRequestTemplate"] != null
                                            ? Convert.ToString(dtHeaderData.Rows[0]["TokenizedRequestTemplate"]).Trim()
                                            : "";

                                        dtReqParams = dtReqParams ?? new DataTable();

                                        var body = tokenizedRequestTemplate;
                                        var defaultContentType = "";

                                        if (methodForUrl != Method.Get)
                                        {
                                            defaultContentType = "application/json";
                                        }

                                        var contentType = "";
                                        var pageNumberParameterName = "";
                                        var startPageNumber = 1;

                                        var urlParameters = new Dictionary<string, Object>();
                                        var bodyParameters = new Dictionary<string, Object>();
                                        var headerParameters = new Dictionary<string, Object>();
                                        var stringTokenParameters = new Dictionary<string, Object>();

                                        foreach (DataRow drParam in dtReqParams.Rows)
                                        {
                                            var strParameterName = Convert.ToString(drParam["ParameterName"]).Trim();
                                            var strParameterValue = string.Empty;

                                            //if (!string.IsNullOrEmpty(drParam["DataType"].ToString().Trim()))
                                            //{
                                            //    var Offset = (!string.IsNullOrEmpty(drParam["Offset"].ToString().Trim())) ? Convert.ToInt32(drParam["Offset"].ToString()) : 0;

                                            //    if (drParam["DataType"].ToString() == "Date")//Data Type =Date
                                            //    {
                                            //        var Typeindex = Convert.ToInt32(drParam["DateType"].ToString());
                                            //        if (Typeindex == 1)//"Specified Date"
                                            //        {
                                            //            if (Offset != 0)
                                            //            {
                                            //                DateTime value = Convert.ToDateTime(Convert.ToString(drParam["ParameterValue"]));
                                            //                var endDate = value.AddDays(Offset);
                                            //                strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-ddT00:00:00.000000000", CultureInfo.InvariantCulture);
                                            //            }
                                            //            else
                                            //            {
                                            //                strParameterValue = Convert.ToDateTime(Convert.ToString(drParam["ParameterValue"])).ToString("yyyy-MM-ddT00:00:00.000000000");
                                            //            }
                                            //        }
                                            //        else if (Typeindex == 2)//"Current Date"
                                            //        {
                                            //            if (Offset != 0)
                                            //            {
                                            //                DateTime value = DateTime.Now;
                                            //                var endDate = value.AddDays(Offset);
                                            //                strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-ddT00:00:00.000000000", CultureInfo.InvariantCulture);
                                            //            }
                                            //            else
                                            //            {
                                            //                strParameterValue = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-ddT00:00:00.000000000", CultureInfo.InvariantCulture);
                                            //            }
                                            //        }
                                            //        else if (Typeindex == 3)//"Beginning Of Month"
                                            //        {
                                            //            if (Offset != 0)
                                            //            {
                                            //                DateTime currunt = DateTime.Now;
                                            //                var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                            //                var endDate = startDate.AddDays(Offset);
                                            //                strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-ddT00:00:00.000000000", CultureInfo.InvariantCulture);
                                            //            }
                                            //            else
                                            //            {
                                            //                DateTime currunt = DateTime.Now;
                                            //                var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                            //                strParameterValue = Convert.ToDateTime(startDate).ToString("yyyy-MM-ddT00:00:00.000000000", CultureInfo.InvariantCulture);
                                            //            }
                                            //        }
                                            //        else if (Typeindex == 4)//"End Of Month"
                                            //        {
                                            //            if (Offset != 0)
                                            //            {
                                            //                DateTime currunt = DateTime.Now;
                                            //                var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                            //                var endDate = startDate.AddMonths(1).AddDays(-1);
                                            //                var finalDate = endDate.AddDays(Offset);
                                            //                strParameterValue = Convert.ToDateTime(finalDate).ToString("yyyy-MM-ddT00:00:00.000000000", CultureInfo.InvariantCulture);
                                            //            }
                                            //            else
                                            //            {
                                            //                DateTime currunt = DateTime.Now;
                                            //                var startDate = new DateTime(currunt.Year, currunt.Month, 1);
                                            //                var endDate = startDate.AddMonths(1).AddDays(-1);
                                            //                strParameterValue = Convert.ToDateTime(endDate).ToString("yyyy-MM-ddT00:00:00.000000000", CultureInfo.InvariantCulture);
                                            //            }

                                            //        }
                                            //        else if (Typeindex == 5)//"Last Run (DateTime)"
                                            //        {
                                            //            DateTime lastRunDateTime = Convert.ToDateTime(lastRunDate);
                                            //            lastRunDateTime = DateTime.SpecifyKind(lastRunDateTime, DateTimeKind.Utc);
                                            //            if (Offset != 0)
                                            //            {
                                            //                var _lastRunDate = lastRunDateTime.AddDays(Offset);
                                            //                strParameterValue = Convert.ToDateTime(_lastRunDate).ToString("yyyy-MM-ddThh:mm:ss.000000000", CultureInfo.InvariantCulture);
                                            //            }
                                            //            else
                                            //            {
                                            //                strParameterValue = lastRunDateTime.ToString("yyyy-MM-ddThh:mm:ss.000000000", CultureInfo.InvariantCulture);
                                            //            }
                                            //        }
                                            //    }
                                            //    else
                                            //    {
                                            //        strParameterValue = Convert.ToString(drParam["ParameterValue"]);
                                            //    }

                                            //    if (drParam["DataType"].ToString().ToLower() == "PageNumber".ToLower())
                                            //    {
                                            //        pageNumberParameterName = strParameterName;
                                            //        Int32.TryParse(Convert.ToString(drParam["ParameterValue"]), out startPageNumber);
                                            //    }
                                            //}
                                            //else
                                            //{
                                            //    strParameterValue = Convert.ToString(drParam["ParameterValue"]);
                                            //}

                                            if (Convert.ToString(drParam["ParamType"]).Trim() == "1")
                                            {
                                                bodyParameters.Add(strParameterName, strParameterValue.Trim().Replace("\r\n", ""));
                                            }
                                            else if (Convert.ToString(drParam["ParamType"]).Trim() == "2")
                                            {
                                                urlParameters.Add(strParameterName, strParameterValue.Trim().Replace("\r\n", ""));
                                            }
                                            else if (Convert.ToString(drParam["ParamType"]).Trim() == "3")
                                            {
                                                stringTokenParameters.Add(strParameterName, strParameterValue.Trim().Replace("\r\n", ""));
                                            }
                                            else if (Convert.ToString(drParam["ParamType"]).Trim() == "4" && strParameterName.ToLower() != "Content-Type".ToLower())
                                            {
                                                headerParameters.Add(strParameterName, strParameterValue.Trim().Replace("\r\n", ""));
                                            }

                                            if (strParameterName.ToLower() == "Content-Type".ToLower())
                                            {
                                                contentType = strParameterValue;
                                            }

                                        }

                                        contentType = !string.IsNullOrEmpty(contentType) ? contentType : defaultContentType;

                                        if (!string.IsNullOrEmpty(contentType.Trim()) && !contentType.ToUpper().Equals(defaultContentType.ToUpper()))
                                        {
                                            System.Net.Mime.ContentType ct = new System.Net.Mime.ContentType(contentType);
                                            contentType = ct.MediaType != null ? ct.MediaType : defaultContentType;
                                        }

                                        var actualBody = body;

                                        while (startPageNumber > 0)
                                        {
                                            isProcessed = false;
                                            body = actualBody;

                                            var urlParams = "";

                                            if (urlParameters.Count > 0)
                                            {
                                                foreach (var item in urlParameters)
                                                {
                                                    var value = item.Value;
                                                    if (pageNumberParameterName.ToLower() == item.Key.ToLower())
                                                    {
                                                        value = startPageNumber;
                                                    }
                                                    urlParams += (string.IsNullOrEmpty(urlParams) && !strAPIURL.Contains("?") ? "?" : "&") + item.Key + "=" + value;
                                                }
                                            }

                                            strAPIURL = strAPIURL + urlParams;
                                            var client = new RestClient();
                                            var request = new RestRequest(strAPIURL, methodForUrl);

                                            if (!string.IsNullOrEmpty(contentType))
                                            {
                                                request.AddHeader("Content-Type", contentType);
                                            }

                                            if (headerParameters.Count > 0)
                                            {
                                                foreach (var item in headerParameters)
                                                {
                                                    request.AddHeader(item.Key, Convert.ToString(item.Value));
                                                }
                                            }

                                            string authHeader = GetAuthorizationHeader(objCommonIntegrationData.strConnection, intAuthenticationType, dtHeaderData, objCommonIntegrationData.HeaderID, errors);
                                            if (!string.IsNullOrEmpty(authHeader))
                                            {
                                                Console.WriteLine($"[{strAuthenticationTypeName}] Adding Authorization header to request");
                                                request.AddHeader("Authorization", authHeader);
                                            }
                                            else
                                            {
                                                Console.WriteLine($"[{strAuthenticationTypeName}] WARNING: No authorization header obtained!");
                                            }

                                            Console.WriteLine($"[{strAuthenticationTypeName}] Making API request to: {strAPIURL}");

                                            if (bodyParameters.Count > 0)
                                            {
                                                request.AlwaysMultipartFormData = true;
                                                var modifiedBodyParameters = new Dictionary<string, Object>();
                                                foreach (var item in bodyParameters)
                                                {
                                                    var value = item.Value;
                                                    if (pageNumberParameterName.ToLower() == item.Key.ToLower())
                                                    {
                                                        value = startPageNumber;
                                                    }
                                                    modifiedBodyParameters.Add(item.Key, value);
                                                }
                                                request.AddBody(modifiedBodyParameters);
                                            }

                                            if (stringTokenParameters.Count > 0 && !string.IsNullOrEmpty(body))
                                            {
                                                foreach (var item in stringTokenParameters)
                                                {
                                                    var value = item.Value;
                                                    if (pageNumberParameterName.ToLower() == item.Key.ToLower())
                                                    {
                                                        value = startPageNumber;
                                                    }
                                                    body = Regex.Replace(body, $@"@\b{item.Key}\b", Convert.ToString(value));
                                                }
                                            }

                                            if (!string.IsNullOrEmpty(body))
                                            {
                                                request.AddStringBody(body, DataFormat.Json);
                                            }

                                            RestResponse response = client.Execute(request);
                                            Console.WriteLine($"[{strAuthenticationTypeName}] Response received - Status: {response?.StatusCode}, ResponseStatus: {response?.ResponseStatus}");
                                            Console.WriteLine($"[{strAuthenticationTypeName}] Response content length: {response?.Content?.Length ?? 0}");

                                            if (response != null && !string.IsNullOrEmpty(response.Content) && response.ResponseStatus == ResponseStatus.Completed)
                                            {
                                                Console.WriteLine($"[{strAuthenticationTypeName}] SUCCESS: Received valid response, processing data...");
                                                Console.WriteLine($"[{strAuthenticationTypeName}] Response preview: {response.Content.Substring(0, Math.Min(200, response.Content.Length))}");

                                                // Use the same data saving method as other authentication types
                                                var jsonText = response.Content.Trim();
                                                if (!string.IsNullOrWhiteSpace(jsonText))
                                                {
                                                    // Handle double-serialized JSON (wrapped in quotes)
                                                    if (jsonText.StartsWith("\"") && jsonText.EndsWith("\""))
                                                    {
                                                        Console.WriteLine($"[{strAuthenticationTypeName}] JSON appears to be double-serialized, unwrapping...");
                                                        try
                                                        {
                                                            jsonText = JsonConvert.DeserializeObject<string>(jsonText);
                                                            Console.WriteLine($"[{strAuthenticationTypeName}] JSON unwrapped successfully");
                                                        }
                                                        catch (Exception unwrapEx)
                                                        {
                                                            Console.WriteLine($"[{strAuthenticationTypeName}] Failed to unwrap JSON: {unwrapEx.Message}");
                                                            // Try manual unwrapping as fallback
                                                            jsonText = jsonText.Substring(1, jsonText.Length - 2)
                                                                .Replace("\\\"", "\"")
                                                                .Replace("\\n", "\n")
                                                                .Replace("\\r", "\r")
                                                                .Replace("\\t", "\t")
                                                                .Replace("\\\\", "\\");
                                                        }
                                                    }

                                                    JToken inputJson;
                                                    try
                                                    {
                                                        inputJson = JToken.Parse(jsonText);
                                                        Console.WriteLine($"[{strAuthenticationTypeName}] JSON parsed successfully. Type: {inputJson.Type}");
                                                    }
                                                    catch (Exception parseEx)
                                                    {
                                                        Console.WriteLine($"[{strAuthenticationTypeName}] ❌ Invalid JSON received: {parseEx.Message}");
                                                        Console.WriteLine($"[{strAuthenticationTypeName}] JSON content: {jsonText.Substring(0, Math.Min(500, jsonText.Length))}");
                                                        break;
                                                    }

                                                    if (inputJson is JArray array)
                                                    {
                                                        Console.WriteLine($"[{strAuthenticationTypeName}] Processing JArray with {array.Count} items");
                                                        foreach (var item in array.OfType<JObject>())
                                                        {
                                                            SaveRESTPullIntegrationData(item, dtDetail, strTableName,
                                                                objCommonIntegrationData.strConnection, intUserID,
                                                                objCommonIntegrationData.HeaderID,
                                                                Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                                fieldCollectionlist, errors);
                                                        }
                                                        Console.WriteLine($"[{strAuthenticationTypeName}] Processed {array.Count} items from array");
                                                    }
                                                    else if (inputJson is JObject obj)
                                                    {
                                                        Console.WriteLine($"[{strAuthenticationTypeName}] Processing JObject with {obj.Properties().Count()} properties");
                                                        foreach (var prop in obj.Properties())
                                                        {
                                                            if (prop.Value is JArray propArray)
                                                            {
                                                                Console.WriteLine($"[{strAuthenticationTypeName}] Found array property '{prop.Name}' with {propArray.Count} items");
                                                                foreach (var item in propArray.OfType<JObject>())
                                                                {
                                                                    SaveRESTPullIntegrationData(item, dtDetail, strTableName,
                                                                        objCommonIntegrationData.strConnection, intUserID,
                                                                        objCommonIntegrationData.HeaderID,
                                                                        Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                                        fieldCollectionlist, errors);
                                                                }
                                                                Console.WriteLine($"[{strAuthenticationTypeName}] Processed {propArray.Count} items from property '{prop.Name}'");
                                                            }
                                                            else if (prop.Value is JObject singleObj)
                                                            {
                                                                Console.WriteLine($"[{strAuthenticationTypeName}] Found object property '{prop.Name}', processing...");
                                                                SaveRESTPullIntegrationData(singleObj, dtDetail, strTableName,
                                                                    objCommonIntegrationData.strConnection, intUserID,
                                                                    objCommonIntegrationData.HeaderID,
                                                                    Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                                                    fieldCollectionlist, errors);
                                                            }
                                                            else
                                                            {
                                                                Console.WriteLine($"[{strAuthenticationTypeName}] Skipping non-JSON property: {prop.Name}");
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine($"[{strAuthenticationTypeName}] Unsupported JSON structure received.");
                                                    }
                                                }

                                                if (string.IsNullOrEmpty(pageNumberParameterName) || !isProcessed)
                                                {
                                                    startPageNumber = -1;
                                                    break;
                                                }

                                                startPageNumber++;
                                            }
                                            else
                                            {
                                                Console.WriteLine($"[{strAuthenticationTypeName}] ERROR: Invalid or empty response");
                                                var errorMessage = new StringBuilder();
                                                errorMessage.AppendLine($"Response Status: {response.ResponseStatus.ToString()}");

                                                if (!string.IsNullOrEmpty(response.Content))
                                                {
                                                    errorMessage.AppendLine($"Response Content: {response.Content}");
                                                }

                                                if (!string.IsNullOrEmpty(response.ErrorMessage))
                                                {
                                                    errorMessage.AppendLine($"Error Message: {response.ErrorMessage}");
                                                }

                                                if (response.ErrorException != null)
                                                {
                                                    errorMessage.AppendLine($"Error Exception Message: {response.ErrorException.Message}");
                                                }

                                                ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, errorMessage.ToString());

                                                IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.HeaderID, errorMessage.ToString(), "Error occured while getting response.");

                                                startPageNumber = -1;
                                                break;
                                            }
                                        }
                                    }
                                    #endregion
                                }
                                //if (tableName.ToUpper() == "PEOPLE")
                                //{
                                //IntegrationTask.SaveLastRunDateTime(objCommonIntegrationData.strConnection, IntegrationType.RestGet, Convert.ToString(dtHeaderData.Rows[0]["HeaderID"]));
                                //}
                            }
                            catch (Exception ex)  // Your existing catch block
                            {
                                StringBuilder strerrorMsg = new StringBuilder();
                                strerrorMsg.AppendLine(ex.Message);
                                strerrorMsg.AppendLine(ex.StackTrace);
                                if (ex.InnerException != null)
                                {
                                    strerrorMsg.AppendLine(ex.InnerException.Message);
                                    strerrorMsg.AppendLine(ex.InnerException.StackTrace);
                                }

                                IntegrationTask.InsertIntegrationLog(
                                    objCommonIntegrationData.strConnection,
                                    objCommonIntegrationData.HeaderID,
                                    strerrorMsg.ToString(),
                                    "Error occured while saving data into table", taskStatusId
                                );

                                ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());
                            }

                            // ✅ AFTER THE TRY-CATCH: Generate CSV if there are errors
                            if (errors.Any())
                            {
                                ErrorLog.CreateCsvLogFile(
                                    objCommonIntegrationData.strConnection,
                                    objCommonIntegrationData.HeaderID,
                                    Convert.ToString(dtHeaderData.Rows[0]["Name"]),
                                    IntegrationType.RestGet,
                                    Convert.ToInt32(objCommonIntegrationData.strCustomerID),
                                    intUserID,
                                    errors
                                );

                                Console.WriteLine($"CSV rejection file created with {errors.Count} error(s)");
                            }

                            // Continue with integration task status update

                            IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(dtHeaderData.Rows[0]["ID"]), DateTime.Now.Date, true, false, 2, 0, 0, Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]), false);

                            ErrorLog.CreateCsvLogFile(objCommonIntegrationData.strConnection, objCommonIntegrationData.HeaderID, Convert.ToString(dtHeaderData.Rows[0]["Name"]), IntegrationType.RestGet, Convert.ToInt32(objCommonIntegrationData.strCustomerID), intUserID, errors);

                            // Clear CSV cache for next integration run
                            ErrorLog.ClearIntegrationCsvCache(objCommonIntegrationData.HeaderID);
                        }
                        //            }
                        //        }
                        //    }
                        //}
                    }

                    if (!string.IsNullOrEmpty(objCommonIntegrationData.strCustomerID))
                    {
                        Console.WriteLine("Process End REST Pull Integration (For CustomerID : " + objCommonIntegrationData.strCustomerID + ") : " + Convert.ToString(dtHeaderData.Rows[0]["Name"]) + " AuthenticationType: " + strAuthenticationTypeName);
                    }
                    else
                    {
                        Console.WriteLine("Process End REST Pull Integration : " + Convert.ToString(dtHeaderData.Rows[0]["Name"]) + " AuthenticationType: " + strAuthenticationTypeName);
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
                    //ExceptionWriter.WriteLogEntry("Rest Pull Response for customer ID " + objCommonIntegrationData.strCustomerID + " " + DateTime.Now.ToString());
                    //ExceptionWriter.WriteLogEntry("Rest Pull Response Error --- " + objCommonIntegrationData.HeaderID + "---" + Convert.ToString(strerrorMsg) + "---- " + DateTime.Now.ToString());
                    int taskStatusId = IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(dtHeaderData.Rows[0]["ID"]), DateTime.Now.Date, true, true, 2, 0, 0, Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]), false);

                    IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.HeaderID, strerrorMsg.ToString(), "Error occured while saving data into table", taskStatusId);

                    ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());
                    ErrorLog.CreateCsvLogFile(objCommonIntegrationData.strConnection, objCommonIntegrationData.HeaderID, Convert.ToString(dtHeaderData.Rows[0]["Name"]), IntegrationType.RestGet, Convert.ToInt32(objCommonIntegrationData.strCustomerID), intUserID, errors);
                }
            }
        }

        public static List<Tuple<string, string>> SaveRESTPullIntegrationData(dynamic input, DataTable dtColumnCollection, string strTableName, string strConnection, int UserID, int HeaderID, int customerID, List<FieldCollections> fieldCollectionlist, List<ErrorLog> errors)
        {

            var result = new List<Tuple<string, string>>();
            var rejectedRecords = new List<RejectionRecord>();
            string AdminSchema = DatabaseSchema.admin.ToString();
            string ConfigSchema = DatabaseSchema.config.ToString();
            string AppSchema = DatabaseSchema.app.ToString();
            try
            {
                JToken jsonToken = input is string ? JToken.Parse(input) : JToken.FromObject(input);
                JArray jsonArray = jsonToken is JArray ? (JArray)jsonToken : new JArray(jsonToken);

                //Console.WriteLine($"[SAVE-DATA] JSON converted to array with {jsonArray.Count} items");

                using (SqlConnection conn = new SqlConnection(strConnection))
                {
                    conn.Open();
                    // Console.WriteLine($"[SAVE-DATA] Database connection opened successfully");

                    int recordIndex = 0;
                    foreach (var record in jsonArray)
                    {
                        recordIndex++;
                        //Console.WriteLine($"\n[SAVE-DATA] ===== Processing Record #{recordIndex} =====");

                        JObject jObj = (JObject)record;
                        // Console.WriteLine($"[SAVE-DATA] Record has {jObj.Properties().Count()} properties");

                        // ✅ Step 1: Collect header data for validation
                        // Console.WriteLine($"[SAVE-DATA] --- Collecting HEADER data for validation ---");
                        var headerData = new Dictionary<string, object>();
                        var headerRows = dtColumnCollection.AsEnumerable()
                            .Where(r => !Convert.IsDBNull(r["EntityFieldId"]) && Convert.ToInt32(r["EntityFieldId"]) > 0)
                            .ToList();

                        //Console.WriteLine($"[SAVE-DATA] Found {headerRows.Count} header field mappings");

                        foreach (var row in headerRows)
                        {
                            string respField = Convert.ToString(row["ResponseField"]);
                            if (string.IsNullOrEmpty(respField)) continue;

                            int entityFieldId = Convert.ToInt32(row["EntityFieldId"]);
                            string tableField = GetEntityFieldName(strConnection, entityFieldId);

                            if (string.IsNullOrEmpty(tableField)) continue;

                            JToken token = jObj.SelectToken(respField);
                            object value;
                            if (token != null)
                            {
                                value = token.ToObject<object>();
                            }
                            else
                            {
                                string defaultValue = Convert.ToString(row["HeaderTableFieldDefaultValue"]);
                                value = string.IsNullOrEmpty(defaultValue) ? (object)DBNull.Value : defaultValue;
                            }

                            headerData[tableField] = value;
                            //Console.WriteLine($"[SAVE-DATA] Collected: '{tableField}' = '{value}'");
                        }

                        // ✅ Step 2: Validate header data BEFORE any DB operations
                        //Console.WriteLine($"\n[SAVE-DATA] --- Validating HEADER data ---");
                        var headerValidationResult = ValidateRecordData(strTableName, headerData);

                        // In SaveRESTPullIntegrationData method, when header validation fails:
                        if (!headerValidationResult.IsValid)
                        {
                            //Console.WriteLine($"[SAVE-DATA] ❌ VALIDATION FAILED for record #{recordIndex} - SKIPPING ENTIRE RECORD");

                            StringBuilder validationErrors = new StringBuilder();
                            foreach (var validationError in headerValidationResult.Errors)
                            {
                                //Console.WriteLine($"[SAVE-DATA]    Field: {validationError.FieldName}");
                                //  Console.WriteLine($"[SAVE-DATA]    Error: {validationError.FailMessage}");
                                validationErrors.AppendLine($"Field: {validationError.FieldName}, Error: {validationError.FailMessage}");
                            }

                            // Add to errors list for CSV log
                            ErrorLog.ErrorCollation(
                                errors,
                                jObj.ToString(Formatting.None),
                                validationErrors.ToString().TrimEnd(),
                                $"Header validation failed for record #{recordIndex} in table {strTableName}"
                            );

                            // ✅ ADD THIS - Save to separate rejection CSV file
                            ErrorLog.SaveRejectedJsonToCSV(
                                jObj.ToString(Formatting.None),
                                $"Header validation failed: {validationErrors.ToString().TrimEnd()}",
                                HeaderID
                            );

                            rejectedRecords.Add(new RejectionRecord
                            {
                                RecordNumber = recordIndex,
                                TableName = strTableName,
                                RecordType = "Header",
                                OriginalData = jObj.ToString(Formatting.None),
                                ValidationErrors = headerValidationResult.Errors,
                                RejectedDate = DateTime.Now
                            });

                            result.Add(Tuple.Create("ValidationFailed",
                                $"Record #{recordIndex} header validation failed - record skipped and added to rejection file"));

                            //Console.WriteLine($"[SAVE-DATA] Record #{recordIndex} added to rejection list - NO DATABASE INSERT performed");
                            continue;
                        }

                        // Console.WriteLine($"[SAVE-DATA] ✓ Header validation PASSED - proceeding with database insert");

                        // ✅ Step 3: Check for existing record using row identification fields, then insert or update
                        int parentId = 0;
                        if (headerRows.Any())
                        {
                            // Console.WriteLine($"[SAVE-DATA] Processing HEADER table insert/update...");

                            // ✅ Check for existing record using row identification logic
                            var existingRecordId = CheckForExistingRecord(strConnection, strTableName, headerData);

                            if (existingRecordId.HasValue)
                            {
                                // ✅ Update existing record
                                parentId = existingRecordId.Value;
                                // Console.WriteLine($"[SAVE-DATA] Found existing record with ID: {parentId}, performing UPDATE...");

                                List<string> updateClauses = new List<string>();
                                List<SqlParameter> updateParams = new List<SqlParameter>();

                                foreach (var kvp in headerData)
                                {
                                    updateClauses.Add($"[{kvp.Key}] = @{kvp.Key}");
                                    updateParams.Add(new SqlParameter($"@{kvp.Key}", kvp.Value));
                                }

                                updateClauses.AddRange(new[] { "[ModifiedBy] = @ModifiedBy", "[ModifiedDate] = @ModifiedDate" });
                                updateParams.AddRange(new[] {
                                    new SqlParameter("@ModifiedBy", UserID),
                                    new SqlParameter("@ModifiedDate", DateTime.Now),
                                    new SqlParameter("@ID", parentId)
                                });

                                string headerUpdate = $"UPDATE [{AppSchema}].[{strTableName}] SET {string.Join(", ", updateClauses)} WHERE ID = @ID";
                                // Console.WriteLine($"[SAVE-DATA] Header UPDATE SQL: {headerUpdate}");

                                using (SqlCommand cmd = new SqlCommand(headerUpdate, conn))
                                {
                                    cmd.Parameters.AddRange(updateParams.ToArray());
                                    cmd.ExecuteNonQuery();
                                    // Console.WriteLine($"[SAVE-DATA] ✓ Header updated successfully! ID: {parentId}");
                                }

                                result.Add(Tuple.Create("Success", $"Updated existing record in {strTableName}, ID: {parentId}"));
                            }
                            else
                            {
                                // ✅ Insert new record
                                //Console.WriteLine($"[SAVE-DATA] No existing record found, performing INSERT...");

                                List<string> headerCols = new List<string>();
                                List<string> headerVals = new List<string>();
                                List<SqlParameter> headerParams = new List<SqlParameter>();

                                foreach (var kvp in headerData)
                                {
                                    headerCols.Add($"[{kvp.Key}]");
                                    headerVals.Add($"@{kvp.Key}");
                                    headerParams.Add(new SqlParameter($"@{kvp.Key}", kvp.Value));
                                }

                                headerCols.AddRange(new[] { "[CreatedBy]", "[CreatedDate]" });
                                headerVals.AddRange(new[] { "@CreatedBy", "@CreatedDate" });
                                headerParams.AddRange(new[] {
                                    new SqlParameter("@CreatedBy", UserID),
                                    new SqlParameter("@CreatedDate", DateTime.Now)
                                });

                                string headerInsert = $"INSERT INTO [{AppSchema}].[{strTableName}] ({string.Join(",", headerCols)}) VALUES ({string.Join(",", headerVals)}); SELECT SCOPE_IDENTITY();";
                                //Console.WriteLine($"[SAVE-DATA] Header INSERT SQL: {headerInsert}");

                                using (SqlCommand cmd = new SqlCommand(headerInsert, conn))
                                {
                                    cmd.Parameters.AddRange(headerParams.ToArray());
                                    object newId = cmd.ExecuteScalar();
                                    parentId = newId != null ? Convert.ToInt32(newId) : 0;
                                    // Console.WriteLine($"[SAVE-DATA] ✓ Header inserted successfully! Parent ID: {parentId}");
                                }

                                result.Add(Tuple.Create("Success", $"Inserted new record into {strTableName}, ID: {parentId}"));
                            }
                        }

                        // ✅ Step 4: Process detail fields with validation
                        //Console.WriteLine($"\n[SAVE-DATA] --- Checking for DETAIL mappings ---");
                        var detailMappings = dtColumnCollection.AsEnumerable()
                            .Where(r => !Convert.IsDBNull(r["DetailEntityFieldId"]) && Convert.ToInt32(r["DetailEntityFieldId"]) > 0)
                            .ToList();

                        if (!detailMappings.Any())
                        {
                            //Console.WriteLine($"[SAVE-DATA] No detail mappings found");
                        }
                        else
                        {
                            var detailGroups = detailMappings
                                .GroupBy(r =>
                                {
                                    string arrayPath = dtColumnCollection.Columns.Contains("DetailArrayPath")
                                        ? Convert.ToString(r["DetailArrayPath"])
                                        : "";
                                    if (string.IsNullOrEmpty(arrayPath))
                                    {
                                        arrayPath = Convert.ToString(r["DetailTableId"]);
                                    }
                                    return arrayPath;
                                })
                                .ToList();

                            //Console.WriteLine($"[SAVE-DATA] Found {detailGroups.Count} detail array groups");

                            foreach (var detailGroup in detailGroups)
                            {
                                string arrayPathKey = detailGroup.Key;
                                Console.WriteLine($"\n[SAVE-DATA] === Processing Detail Group: '{arrayPathKey}' ===");

                                string arrayFieldPath = null;
                                if (dtColumnCollection.Columns.Contains("DetailArrayPath"))
                                {
                                    arrayFieldPath = Convert.ToString(detailGroup.First()["DetailArrayPath"]);
                                }
                                else
                                {
                                    var fieldNames = detailGroup.Select(r => Convert.ToString(r["ResponseField"])).ToList();
                                    arrayFieldPath = FindArrayContainingFields(jObj, fieldNames);
                                }

                                if (string.IsNullOrEmpty(arrayFieldPath))
                                {
                                    // Console.WriteLine($"[SAVE-DATA] ERROR: Could not determine array path!");
                                    continue;
                                }

                                JToken arrayToken = jObj.SelectToken(arrayFieldPath);
                                if (arrayToken?.Type != JTokenType.Array)
                                {
                                    Console.WriteLine($"[SAVE-DATA] WARNING: Path '{arrayFieldPath}' is not an array");
                                    continue;
                                }

                                JArray detailArray = (JArray)arrayToken;
                                // Console.WriteLine($"[SAVE-DATA] Found array '{arrayFieldPath}' with {detailArray.Count} items");

                                var firstMapping = detailGroup.First();
                                int detailTableId = !Convert.IsDBNull(firstMapping["DetailTableId"])
                                    ? Convert.ToInt32(firstMapping["DetailTableId"])
                                    : 0;
                                string detailTableName = detailTableId > 0
                                    ? GetEntityTableName(strConnection, detailTableId)
                                    : "RestPullIntegrationDetail";

                                // Console.WriteLine($"[SAVE-DATA] Detail table: '{detailTableName}'");

                                string foreignKeyColumn = GetForeignKeyColumnName(strConnection, detailTableName, strTableName);

                                int detailItemIndex = 0;
                                foreach (JObject detailItem in detailArray)
                                {
                                    detailItemIndex++;
                                    //Console.WriteLine($"\n[SAVE-DATA] --- Processing detail item #{detailItemIndex} ---");

                                    // ✅ Collect detail data
                                    var detailData = new Dictionary<string, object>();
                                    foreach (var detailMapping in detailGroup)
                                    {
                                        string fieldRespField = Convert.ToString(detailMapping["ResponseField"]);
                                        int detailEntityFieldId = Convert.ToInt32(detailMapping["DetailEntityFieldId"]);
                                        string detailFieldName = GetEntityFieldName(strConnection, detailEntityFieldId);

                                        if (string.IsNullOrEmpty(detailFieldName)) continue;

                                        JToken fieldToken = detailItem.SelectToken(fieldRespField);
                                        object fieldValue;
                                        if (fieldToken != null)
                                        {
                                            fieldValue = fieldToken.ToObject<object>();
                                        }
                                        else
                                        {
                                            string defaultValue = Convert.ToString(detailMapping["DetailTableFieldDefaultValue"]);
                                            fieldValue = string.IsNullOrEmpty(defaultValue) ? (object)DBNull.Value : defaultValue;
                                        }

                                        detailData[detailFieldName] = fieldValue;
                                    }

                                    // ✅ Validate detail data BEFORE inserting
                                    // Console.WriteLine($"[SAVE-DATA] --- Validating DETAIL item #{detailItemIndex} ---");
                                    var detailValidationResult = ValidateRecordData(detailTableName, detailData);

                                    // When detail validation fails:
                                    if (!detailValidationResult.IsValid)
                                    {
                                        //Console.WriteLine($"[SAVE-DATA] ❌ VALIDATION FAILED for detail item #{detailItemIndex} - SKIPPING THIS ITEM");

                                        StringBuilder detailValidationErrors = new StringBuilder();
                                        foreach (var validationError in detailValidationResult.Errors)
                                        {
                                            // Console.WriteLine($"[SAVE-DATA]    Field: {validationError.FieldName}");
                                            //Console.WriteLine($"[SAVE-DATA]    Error: {validationError.FailMessage}");
                                            detailValidationErrors.AppendLine($"Field: {validationError.FieldName}, Error: {validationError.FailMessage}");
                                        }

                                        // Add to errors list for CSV log
                                        ErrorLog.ErrorCollation(
                                            errors,
                                            detailItem.ToString(Formatting.None),
                                            detailValidationErrors.ToString().TrimEnd(),
                                            $"Detail validation failed for record #{recordIndex}, detail item #{detailItemIndex} in table {detailTableName}"
                                        );

                                        // ✅ ADD THIS - Save to separate rejection CSV file
                                        ErrorLog.SaveRejectedJsonToCSV(
                                            detailItem.ToString(Formatting.None),
                                            $"Detail validation failed for parent record #{recordIndex}, item #{detailItemIndex}: {detailValidationErrors.ToString().TrimEnd()}",
                                            HeaderID
                                        );

                                        rejectedRecords.Add(new RejectionRecord
                                        {
                                            RecordNumber = recordIndex,
                                            TableName = detailTableName,
                                            RecordType = "Detail",
                                            DetailItemNumber = detailItemIndex,
                                            OriginalData = detailItem.ToString(Formatting.None),
                                            ValidationErrors = detailValidationResult.Errors,
                                            RejectedDate = DateTime.Now,
                                            ParentRecordNumber = recordIndex,
                                            ParentId = parentId
                                        });

                                        result.Add(Tuple.Create("ValidationFailed",
                                            $"Record #{recordIndex} - Detail item #{detailItemIndex} validation failed - item skipped"));

                                        // Console.WriteLine($"[SAVE-DATA] Detail item #{detailItemIndex} added to rejection list - NO DATABASE INSERT performed");
                                        continue;
                                    }

                                    //Console.WriteLine($"[SAVE-DATA] ✓ Detail item #{detailItemIndex} validation PASSED - proceeding with insert");

                                    // ✅ Check for existing detail record using row identification fields, then insert or update
                                    var existingDetailId = CheckForExistingRecord(strConnection, detailTableName, detailData, parentId, foreignKeyColumn);

                                    if (existingDetailId.HasValue)
                                    {
                                        // ✅ Update existing detail record
                                        // Console.WriteLine($"[SAVE-DATA] Found existing detail record with ID: {existingDetailId.Value}, performing UPDATE...");

                                        List<string> detailUpdateClauses = new List<string>();
                                        List<SqlParameter> detailUpdateParams = new List<SqlParameter>();

                                        foreach (var kvp in detailData)
                                        {
                                            detailUpdateClauses.Add($"[{kvp.Key}] = @{kvp.Key}");
                                            detailUpdateParams.Add(new SqlParameter($"@{kvp.Key}", kvp.Value));
                                        }

                                        detailUpdateClauses.AddRange(new[] { "[ModifiedBy] = @ModifiedBy", "[ModifiedDate] = @ModifiedDate" });
                                        detailUpdateParams.AddRange(new[] {
                                            new SqlParameter("@ModifiedBy", UserID),
                                            new SqlParameter("@ModifiedDate", DateTime.Now),
                                            new SqlParameter("@ID", existingDetailId.Value)
                                        });

                                        string detailUpdate = $"UPDATE [{AppSchema}].[{detailTableName}] SET {string.Join(", ", detailUpdateClauses)} WHERE ID = @ID";

                                        using (SqlCommand cmd = new SqlCommand(detailUpdate, conn))
                                        {
                                            cmd.Parameters.AddRange(detailUpdateParams.ToArray());
                                            cmd.ExecuteNonQuery();
                                            Console.WriteLine($"[SAVE-DATA] ✓ Detail item #{detailItemIndex} updated!");
                                        }

                                        result.Add(Tuple.Create("Success", $"Updated existing detail in {detailTableName}"));
                                    }
                                    else
                                    {
                                        // ✅ Insert new detail record
                                        //  Console.WriteLine($"[SAVE-DATA] No existing detail record found, performing INSERT...");

                                        List<string> detCols = new List<string>();
                                        List<string> detVals = new List<string>();
                                        List<SqlParameter> detParams = new List<SqlParameter>();

                                        foreach (var kvp in detailData)
                                        {
                                            detCols.Add($"[{kvp.Key}]");
                                            detVals.Add($"@{kvp.Key}");
                                            detParams.Add(new SqlParameter($"@{kvp.Key}", kvp.Value));
                                        }

                                        detCols.AddRange(new[] { $"[{foreignKeyColumn}]", "[CreatedBy]", "[CreatedDate]" });
                                        detVals.AddRange(new[] { $"@{foreignKeyColumn}", "@CreatedBy", "@CreatedDate" });
                                        detParams.AddRange(new[] {
                                            new SqlParameter($"@{foreignKeyColumn}", parentId),
                                            new SqlParameter("@CreatedBy", UserID),
                                            new SqlParameter("@CreatedDate", DateTime.Now)
                                        });

                                        string detailInsert = $"INSERT INTO [{AppSchema}].[{detailTableName}] ({string.Join(",", detCols)}) VALUES ({string.Join(",", detVals)})";

                                        using (SqlCommand cmd = new SqlCommand(detailInsert, conn))
                                        {
                                            cmd.Parameters.AddRange(detParams.ToArray());
                                            cmd.ExecuteNonQuery();
                                            // Console.WriteLine($"[SAVE-DATA] ✓ Detail item #{detailItemIndex} inserted!");
                                        }

                                        result.Add(Tuple.Create("Success", $"Inserted new detail into {detailTableName}"));
                                    }
                                }
                            }
                        }

                        // Console.WriteLine($"[SAVE-DATA] ===== Record #{recordIndex} Complete =====");
                    }

                    //Console.WriteLine($"[SAVE-DATA] All records processed. Total: {recordIndex}");
                }

                // ✅ Generate rejection CSV if there are rejected records
                if (rejectedRecords.Any())
                {
                    Console.WriteLine($"\n[SAVE-DATA] ⚠️ {rejectedRecords.Count} records were rejected due to validation failures");

                    int headerRejectCount = rejectedRecords.Count(r => r.RecordType == "Header");
                    int detailRejectCount = rejectedRecords.Count(r => r.RecordType == "Detail");

                    result.Add(Tuple.Create("Warning",
                        $"Rejected: {headerRejectCount} headers, {detailRejectCount} details. Check rejection logs"));
                }
            }
            catch (Exception ex)
            {
                // Console.WriteLine($"[SAVE-DATA] ❌ ERROR: {ex.Message}");
                // Console.WriteLine($"[SAVE-DATA] Stack Trace: {ex.StackTrace}");
                result.Add(new Tuple<string, string>("Error", ex.ToString()));
                ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, ex.ToString());
            }

            Console.WriteLine($"========== SaveRESTPullIntegrationData END ==========\n");
            return result;
        }

        private static int? CheckForExistingRecord(string connection, string tableName, Dictionary<string, object> recordData, int? parentId = null, string foreignKeyColumn = null)
        {
            // Console.WriteLine($"[ROW-ID] Checking for existing record in table: {tableName}");

            try
            {
                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // Get table definition ID
                    int? tableDefId = GetTableDefinitionId(conn, tableName);
                    if (!tableDefId.HasValue)
                    {
                        Console.WriteLine($"[ROW-ID] No table definition found for: {tableName}");
                        return null;
                    }

                    // Get row identification fields for this table
                    var identificationFields = GetRowIdentificationFields(conn, tableDefId.Value);
                    if (!identificationFields.Any())
                    {
                        //    Console.WriteLine($"[ROW-ID] No row identification fields configured for table: {tableName}");
                        return null;
                    }

                    //   Console.WriteLine($"[ROW-ID] Found {identificationFields.Count} identification fields");

                    // Build WHERE clause using identification fields
                    List<string> whereConditions = new List<string>();
                    List<SqlParameter> parameters = new List<SqlParameter>();

                    foreach (var field in identificationFields)
                    {
                        string fieldName = field.Key;

                        if (recordData.ContainsKey(fieldName))
                        {
                            object fieldValue = recordData[fieldName];

                            if (fieldValue == null || fieldValue == DBNull.Value)
                            {
                                whereConditions.Add($"ISNULL([{fieldName}],'') = ''");
                            }
                            else
                            {
                                string paramName = $"@{fieldName}_{parameters.Count}";
                                whereConditions.Add($"ISNULL([{fieldName}],'') = {paramName}");
                                parameters.Add(new SqlParameter(paramName, fieldValue.ToString()));
                            }

                            //  Console.WriteLine($"[ROW-ID] Added condition for field '{fieldName}': {fieldValue ?? "NULL"}");
                        }
                        else
                        {
                            //   Console.WriteLine($"[ROW-ID] Warning: Identification field '{fieldName}' not found in record data");
                        }
                    }

                    if (!whereConditions.Any())
                    {
                        // Console.WriteLine($"[ROW-ID] No valid identification conditions found");
                        return null;
                    }

                    // Add parent ID condition for detail tables
                    if (parentId.HasValue && !string.IsNullOrEmpty(foreignKeyColumn))
                    {
                        whereConditions.Add($"[{foreignKeyColumn}] = @ParentId");
                        parameters.Add(new SqlParameter("@ParentId", parentId.Value));
                        //  Console.WriteLine($"[ROW-ID] Added parent ID condition: {foreignKeyColumn} = {parentId.Value}");
                    }

                    string whereClause = string.Join(" AND ", whereConditions);
                    string query = $"SELECT TOP 1 ID FROM [{tableName}] WHERE {whereClause}";

                    //  Console.WriteLine($"[ROW-ID] Executing query: {query}");

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int existingId = Convert.ToInt32(result);
                            //   Console.WriteLine($"[ROW-ID] ✓ Found existing record with ID: {existingId}");
                            return existingId;
                        }
                        else
                        {
                            //  Console.WriteLine($"[ROW-ID] No existing record found");
                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"[ROW-ID] Error checking for existing record: {ex.Message}");
                return null;
            }
        }

        // Get table definition ID by table name
        private static int? GetTableDefinitionId(SqlConnection conn, string tableName)
        {
            string ConfigSchema = DatabaseSchema.config.ToString();
            try
            {
                string query = $"SELECT ID FROM [{ConfigSchema}].TableDefination WHERE Name = @TableName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TableName", tableName);
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : (int?)null;
                }
            }
            catch (Exception ex)
            {
                //   Console.WriteLine($"[ROW-ID] Error getting table definition ID: {ex.Message}");
                return null;
            }
        }

        // Get row identification fields for a table
        private static Dictionary<string, int> GetRowIdentificationFields(SqlConnection conn, int tableDefinitionId)
        {
            string ConfigSchema = DatabaseSchema.config.ToString();
            var fields = new Dictionary<string, int>();

            try
            {
                string query = $@"
                    SELECT fd.Name as FieldName, rif.FieldDefinationID
                    FROM [{ConfigSchema}].RowIdentificationFields rif
                    INNER JOIN [{ConfigSchema}].FieldDefination fd ON rif.FieldDefinationID = fd.ID
                    WHERE rif.TableDefinationID = @TableDefId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TableDefId", tableDefinitionId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string fieldName = reader["FieldName"].ToString();
                            int fieldDefId = Convert.ToInt32(reader["FieldDefinationID"]);
                            fields[fieldName] = fieldDefId;
                            // Console.WriteLine($"[ROW-ID] Found identification field: {fieldName} (ID: {fieldDefId})");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //  Console.WriteLine($"[ROW-ID] Error getting row identification fields: {ex.Message}");
            }

            return fields;
        }

        // Validation Related Code Using Rule and Rule Crite area 
        private static ValidationResult ValidateRecordData(string tableName, Dictionary<string, object> rowData)
        {
            Console.WriteLine($"[VALIDATION] Starting validation for table: {tableName}");

            var validationResult = new ValidationResult { IsValid = true, Errors = new List<ValidationModel>() };

            try
            {
                // Map dictionary to model object
                var modelInstance = MapRowDataToModel(tableName, rowData);

                if (modelInstance == null)
                {
                    Console.WriteLine($"[VALIDATION] ⚠️ No model found for table '{tableName}' - skipping validation");
                    return validationResult;
                }

                Console.WriteLine($"[VALIDATION] Model instance created: {modelInstance.GetType().Name}");

                // Run validation
                var validationErrors = RunPerRecordValidation(tableName, modelInstance);

                if (validationErrors == null)
                {
                    Console.WriteLine($"[VALIDATION] ⚠️ No validator exists for table '{tableName}' - skipping validation");
                    return validationResult;
                }

                if (!validationErrors.Any())
                {
                    Console.WriteLine($"[VALIDATION] ✓ No validation errors found");
                    return validationResult;
                }

                // Process validation errors
                Console.WriteLine($"[VALIDATION] ❌ Found {validationErrors.Count} validation errors:");

                foreach (var error in validationErrors)
                {
                    // Check if validation failed (Success = false)
                    if (!error.Success)
                    {
                        validationResult.IsValid = false;
                        validationResult.Errors.Add(error);

                        Console.WriteLine($"[VALIDATION]   - Field: {error.FieldName}");
                        Console.WriteLine($"[VALIDATION]     Error: {error.FailMessage}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VALIDATION] ❌ CRITICAL Exception during validation: {ex.Message}");
                Console.WriteLine($"[VALIDATION] Stack Trace: {ex.StackTrace}");

                // IMPORTANT: If validation throws exception, treat as validation failure
                validationResult.IsValid = false;
                validationResult.Errors.Add(new ValidationModel
                {
                    FieldName = "System",
                    FailMessage = $"Validation process failed: {ex.Message}",
                    Success = false
                });
            }

            return validationResult;
        }

        private static Type? GetModelTypeByTableName(string tableName)
        {
            const string assemblyName = "Entities";

            var assembly = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name.Equals(assemblyName, StringComparison.OrdinalIgnoreCase))
                ?? Assembly.Load(assemblyName);

            if (assembly == null)
                return null;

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

            Console.WriteLine($"[VALIDATION] Looking for class: {fullClassName}");
            Console.WriteLine($"[VALIDATION] Looking for method: {methodName}");

            Type? validatorType = Type.GetType(fullClassName);

            if (validatorType == null)
            {
                Console.WriteLine($"[VALIDATION] ⚠️ Validator class '{ruleClassName}' not found - skipping validation");
                return null;
            }

            var method = validatorType.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance);
            if (method == null)
            {
                Console.WriteLine($"[VALIDATION] ⚠️ Method '{methodName}' not found in '{ruleClassName}' - skipping validation");
                return null;
            }

            try
            {
                var validatorInstance = Activator.CreateInstance(validatorType);
                Console.WriteLine($"[VALIDATION] Invoking validation method...");

                var invokeResult = method.Invoke(validatorInstance, new object[] { record! });

                if (invokeResult == null)
                {
                    Console.WriteLine($"[VALIDATION] ⚠️ Method returned null");
                    return new List<ValidationModel>();
                }

                Console.WriteLine($"[VALIDATION] Method returned type: {invokeResult.GetType().Name}");

                // Check if it's a Task
                if (invokeResult.GetType().Name.StartsWith("Task"))
                {
                    Console.WriteLine($"[VALIDATION] Result is a Task - extracting result...");
                    dynamic taskResult = invokeResult;

                    try
                    {
                        taskResult.Wait();
                        var result = taskResult.Result;

                        Console.WriteLine($"[VALIDATION] Task completed. Result type: {result?.GetType().Name ?? "null"}");

                        if (result == null)
                        {
                            Console.WriteLine($"[VALIDATION] ⚠️ Task result is null");
                            return new List<ValidationModel>();
                        }

                        var resultType = result.GetType();
                        if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(List<>))
                        {
                            var genericArg = resultType.GetGenericArguments()[0];
                            Console.WriteLine($"[VALIDATION] Result is List<{genericArg.Name}>");

                            if (genericArg.Name == "ValidationModel")
                            {
                                Console.WriteLine($"[VALIDATION] ✓ Confirmed List<ValidationModel> - converting...");

                                var validationList = new List<ValidationModel>();
                                var listEnumerable = (System.Collections.IEnumerable)result;

                                foreach (var item in listEnumerable)
                                {
                                    if (item == null) continue;

                                    var itemType = item.GetType();
                                    var validationModel = new ValidationModel();

                                    var fieldNameProp = itemType.GetProperty("FieldName");
                                    if (fieldNameProp != null)
                                        validationModel.FieldName = fieldNameProp.GetValue(item)?.ToString();

                                    var failMessageProp = itemType.GetProperty("FailMessage");
                                    if (failMessageProp != null)
                                        validationModel.FailMessage = failMessageProp.GetValue(item)?.ToString();

                                    var successProp = itemType.GetProperty("Success");
                                    if (successProp != null)
                                        validationModel.Success = Convert.ToBoolean(successProp.GetValue(item));

                                    validationList.Add(validationModel);
                                }

                                Console.WriteLine($"[VALIDATION] ✓ Successfully converted {validationList.Count} validation results");
                                return validationList;
                            }
                        }

                        Console.WriteLine($"[VALIDATION] ❌ Task result is not List<ValidationModel>. Type: {resultType.FullName}");
                        throw new Exception($"Task result is not List<ValidationModel>. Got: {resultType.FullName}");
                    }
                    catch (AggregateException aggEx)
                    {
                        Console.WriteLine($"[VALIDATION] ❌ Task threw exception: {aggEx.InnerException?.Message ?? aggEx.Message}");
                        throw aggEx.InnerException ?? aggEx;
                    }
                }
                // Handle direct List<ValidationModel> (synchronous methods)
                else if (invokeResult is List<ValidationModel> directList)
                {
                    Console.WriteLine($"[VALIDATION] ✓ Got direct List<ValidationModel> with {directList.Count} results");
                    return directList;
                }
                else if (invokeResult is IEnumerable<ValidationModel> validationEnumerable)
                {
                    var validationList = validationEnumerable.ToList();
                    Console.WriteLine($"[VALIDATION] ✓ Got IEnumerable<ValidationModel> with {validationList.Count} results");
                    return validationList;
                }
                else
                {
                    Console.WriteLine($"[VALIDATION] ❌ Unexpected return type: {invokeResult.GetType().FullName}");
                    throw new Exception($"The validation method returned unexpected type: {invokeResult.GetType().FullName}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VALIDATION] ❌ Exception in RunPerRecordValidation: {ex.Message}");
                Console.WriteLine($"[VALIDATION] Stack: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"[VALIDATION] Inner Exception: {ex.InnerException.Message}");
                }

                throw;
            }
        }

        private static object? MapRowDataToModel(string tableName, Dictionary<string, object> rowData)
        {
            var modelType = GetModelTypeByTableName(tableName + "Model");
            if (modelType == null)
                return null;

            var instance = Activator.CreateInstance(modelType);
            if (instance == null)
                return null;

            var props = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var kv in rowData)
            {
                var prop = props.FirstOrDefault(p =>
                    string.Equals(p.Name, kv.Key, StringComparison.OrdinalIgnoreCase));

                if (prop != null && prop.CanWrite)
                {
                    try
                    {
                        object? valueToSet = kv.Value;

                        if (kv.Value != null && kv.Value != DBNull.Value && prop.PropertyType != kv.Value.GetType())
                        {
                            var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                            valueToSet = Convert.ChangeType(kv.Value, targetType);
                        }
                        else if (kv.Value == DBNull.Value)
                        {
                            valueToSet = null;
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

        //  Get the correct foreign key column name
        private static string GetForeignKeyColumnName(string connection, string detailTableName, string headerTableName)
        {
            Console.WriteLine($"[GET-FK] Finding foreign key in '{detailTableName}' referencing '{headerTableName}'");

            try
            {
                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // Query to find foreign key column
                    string query = @"
                SELECT 
                    COL_NAME(fc.parent_object_id, fc.parent_column_id) AS ForeignKeyColumn
                FROM sys.foreign_keys AS fk
                INNER JOIN sys.foreign_key_columns AS fc 
                    ON fk.object_id = fc.constraint_object_id
                INNER JOIN sys.tables AS pt 
                    ON fc.parent_object_id = pt.object_id
                INNER JOIN sys.tables AS rt 
                    ON fc.referenced_object_id = rt.object_id
                WHERE pt.name = @DetailTable 
                    AND rt.name = @HeaderTable";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DetailTable", detailTableName);
                        cmd.Parameters.AddWithValue("@HeaderTable", headerTableName);

                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            string fkColumn = result.ToString();
                            Console.WriteLine($"[GET-FK] ✓ Found FK column: '{fkColumn}'");
                            return fkColumn;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GET-FK] Error querying FK: {ex.Message}");
            }

            // 🔥 Fallback: Try common naming conventions
            Console.WriteLine($"[GET-FK] No FK found in database, trying naming conventions...");

            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();

                // Check for common foreign key column names
                string[] possibleNames = new[] {
            "HeaderID",           // Default
            "fmcgID",            // Table name + ID
            "fmcg_id",           // Table name_id
            $"{headerTableName}ID",   // Generic
            $"{headerTableName}_id"   // Generic with underscore
        };

                foreach (string columnName in possibleNames)
                {
                    string checkQuery = $@"
                SELECT COUNT(*) 
                FROM INFORMATION_SCHEMA.COLUMNS 
                WHERE TABLE_NAME = @TableName 
                    AND COLUMN_NAME = @ColumnName";

                    using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@TableName", detailTableName);
                        cmd.Parameters.AddWithValue("@ColumnName", columnName);

                        int exists = (int)cmd.ExecuteScalar();
                        if (exists > 0)
                        {
                            Console.WriteLine($"[GET-FK] ✓ Found column by convention: '{columnName}'");
                            return columnName;
                        }
                    }
                }
            }

            // Last resort
            Console.WriteLine($"[GET-FK] ⚠ WARNING: Could not find FK column, using 'HeaderID' as default");
            return "HeaderID";
        }

        // Auto-detect array containing fields
        private static string FindArrayContainingFields(JObject root, List<string> fieldNames)
        {
            Console.WriteLine($"[FIND-ARRAY] Searching for array containing fields: {string.Join(", ", fieldNames)}");

            foreach (var prop in root.Properties())
            {
                if (prop.Value.Type == JTokenType.Array)
                {
                    var array = (JArray)prop.Value;
                    if (array.Count > 0 && array[0] is JObject firstItem)
                    {
                        int matchCount = fieldNames.Count(fn => firstItem.SelectToken(fn) != null);

                        Console.WriteLine($"[FIND-ARRAY] Checking array '{prop.Name}': {matchCount}/{fieldNames.Count} fields found");

                        if (matchCount > 0)
                        {
                            Console.WriteLine($"[FIND-ARRAY] ✓ Selected array: '{prop.Name}'");
                            return prop.Name;
                        }
                    }
                }
                else if (prop.Value.Type == JTokenType.Object)
                {
                    var nestedResult = FindArrayInObject((JObject)prop.Value, fieldNames, prop.Name);
                    if (!string.IsNullOrEmpty(nestedResult))
                    {
                        return nestedResult;
                    }
                }
            }

            Console.WriteLine($"[FIND-ARRAY] ⚠ No suitable array found!");
            return null;
        }

        private static string FindArrayInObject(JObject obj, List<string> fieldNames, string pathPrefix)
        {
            foreach (var prop in obj.Properties())
            {
                string currentPath = $"{pathPrefix}.{prop.Name}";

                if (prop.Value.Type == JTokenType.Array)
                {
                    var array = (JArray)prop.Value;
                    if (array.Count > 0 && array[0] is JObject firstItem)
                    {
                        int matchCount = fieldNames.Count(fn => firstItem.SelectToken(fn) != null);

                        Console.WriteLine($"[FIND-ARRAY] Checking nested array '{currentPath}': {matchCount}/{fieldNames.Count} fields found");

                        if (matchCount > 0)
                        {
                            Console.WriteLine($"[FIND-ARRAY] ✓ Selected nested array: '{currentPath}'");
                            return currentPath;
                        }
                    }
                }
                else if (prop.Value.Type == JTokenType.Object)
                {
                    var nestedResult = FindArrayInObject((JObject)prop.Value, fieldNames, currentPath);
                    if (!string.IsNullOrEmpty(nestedResult))
                    {
                        return nestedResult;
                    }
                }
            }

            return null;
        }

        private static JToken SearchTokenRecursive(JToken token, string fieldName)
        {
            if (token == null)
                return null;

            if (token is JObject obj)
            {
                // Check if this object has the property directly
                if (obj.TryGetValue(fieldName, out JToken value))
                {
                    Console.WriteLine($"[FIND-TOKEN] ✓ Found '{fieldName}' in current object");
                    return value;
                }

                // Search in all child properties
                foreach (var prop in obj.Properties())
                {
                    var found = SearchTokenRecursive(prop.Value, fieldName);
                    if (found != null)
                        return found;
                }
            }
            else if (token is JArray array)
            {
                // Search in first array element (for structure discovery)
                if (array.Count > 0)
                {
                    var found = SearchTokenRecursive(array[0], fieldName);
                    if (found != null)
                        return found;
                }
            }

            return null;
        }

        // Placeholder methods (you should already have these)
        private static async Task<T> CallAPIUsingBasicAuth<T>(string apiUrl, string username, string password)
        {
            using (var httpClient = new HttpClient())
            {
                httpClient.Timeout = TimeSpan.FromMinutes(5);

                var credentials = Convert.ToBase64String(
                    Encoding.ASCII.GetBytes($"{username}:{password}")
                );

                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Basic", credentials);

                var response = await httpClient.GetAsync(apiUrl);

                if (!response.IsSuccessStatusCode)
                    return default(T);

                var json = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(json))
                    return default(T);

                return JsonConvert.DeserializeObject<T>(json);
            }
        }
        private static async Task<T> GetNoAuthAPI<T>(string apiUrl)
        {
            Console.WriteLine($"[GetNoAuthAPI] Making request to: {apiUrl}");

            using (var httpClient = new HttpClient())
            {
                httpClient.Timeout = TimeSpan.FromMinutes(5);

                // Set common headers for better compatibility
                httpClient.DefaultRequestHeaders.Add("User-Agent", "RestPullIntegration/1.0");
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                try
                {
                    var response = await httpClient.GetAsync(apiUrl);

                    Console.WriteLine($"[GetNoAuthAPI] Response Status: {response.StatusCode}");
                    Console.WriteLine($"[GetNoAuthAPI] Response Headers: {response.Headers}");

                    if (!response.IsSuccessStatusCode)
                    {
                        Console.WriteLine($"[GetNoAuthAPI] ERROR: HTTP {response.StatusCode} - {response.ReasonPhrase}");
                        var errorContent = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"[GetNoAuthAPI] Error Content: {errorContent}");
                        return default(T);
                    }

                    var json = await response.Content.ReadAsStringAsync();

                    if (string.IsNullOrWhiteSpace(json))
                    {
                        Console.WriteLine($"[GetNoAuthAPI] WARNING: Empty response received");
                        return default(T);
                    }

                    Console.WriteLine($"[GetNoAuthAPI] SUCCESS: Received {json.Length} characters");

                    // For object type, return the raw JSON string
                    if (typeof(T) == typeof(object))
                    {
                        return (T)(object)json;
                    }

                    return JsonConvert.DeserializeObject<T>(json);
                }
                catch (HttpRequestException httpEx)
                {
                    Console.WriteLine($"[GetNoAuthAPI] HTTP Exception: {httpEx.Message}");
                    return default(T);
                }
                catch (TaskCanceledException timeoutEx)
                {
                    Console.WriteLine($"[GetNoAuthAPI] Timeout Exception: {timeoutEx.Message}");
                    return default(T);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[GetNoAuthAPI] General Exception: {ex.Message}");
                    Console.WriteLine($"[GetNoAuthAPI] Stack Trace: {ex.StackTrace}");
                    return default(T);
                }
            }
        }
        public static List<Tuple<string, string>> SaveRESTPullIntegrationData(DataTable dtInput, DataTable dtColumnCollection, string strTableName, string strConnection, int UserID, int HeaderID, int customerID, List<FieldCollections> fieldCollectionlist, List<ErrorLog> errors)
        {
            // Convert DataTable to JArray and call main method
            JArray jsonArray = JArray.FromObject(dtInput);
            return SaveRESTPullIntegrationData(jsonArray, dtColumnCollection, strTableName, strConnection,
                                               UserID, HeaderID, customerID, fieldCollectionlist, errors);
        }

        public static async Task<string> CallGraphQLAsync(string strURL, string strGraphQLQuery)
        {
            try
            {
                //string responseObj = string.Empty;
                //var graphQLClient = new GraphQLHttpClient(strURL, new NewtonsoftJsonSerializer()); 

                //var personAndFilmsRequest = new GraphQLRequest
                //{
                //    Query = strGraphQLQuery,
                //    Variables = new
                //    {
                //        id = "6fe6eeae32f548c1b3473135ca2eed5d"
                //    }
                //};
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                //var graphQLResponse = await graphQLClient.SendQueryAsync<object>(personAndFilmsRequest);

                var graphQLOptions = new GraphQLHttpClientOptions
                {
                    EndPoint = new Uri(strURL, UriKind.Absolute),
                };
                var graphQLClient = new GraphQLHttpClient(graphQLOptions, new GraphQL.Client.Serializer.Newtonsoft.NewtonsoftJsonSerializer());

                var msg = new GraphQLRequest
                {
                    Query = strGraphQLQuery,
                };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                //graphQLClient.HttpClient.Timeout = new TimeSpan(0, 0, 1000);

                var graphQLResponse = await graphQLClient.SendQueryAsync<dynamic>(msg).ConfigureAwait(false);
                return Convert.ToString(graphQLResponse.Data);
            }
            catch (Exception ex) { throw ex; }
        }

        public static async Task<string> GetInfo(string authorizeToken, string strGetURL)
        {
            // Initialization.  
            string responseObj = string.Empty;

            // HTTP GET.  
            using (var client = new HttpClient())
            {
                // Initialization
                dynamic obj = Newtonsoft.Json.Linq.JObject.Parse(authorizeToken);
                string authorization = obj.access_token;

                // Setting Authorization.  
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authorization);

                // Setting Base address.  
                //client.BaseAddress = new Uri("https://apis.intel.com/itsm/api/now/table/u_federal_asset_external?sysparm_limit=1");
                client.BaseAddress = new Uri(strGetURL);

                // Setting content type.  
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                client.Timeout = TimeSpan.FromMinutes(30);
                // Initialization.  
                HttpResponseMessage response = new HttpResponseMessage();

                // HTTP GET  
                response = await client.GetAsync(strGetURL).ConfigureAwait(false);

                // Verification  
                if (response.IsSuccessStatusCode)
                {
                    // Reading Response.  
                    responseObj = response.Content.ReadAsStringAsync().Result;
                }
            }

            return responseObj;
        }

        private static string GetAuthorizationHeader(string strConnection, int intAuthenticationType, DataTable dtHeaderData, int HeaderID, List<ErrorLog> errors)
        {
            try
            {
                switch (intAuthenticationType)
                {
                    case (int)AuthenticationType.BasicAuth:
                        string basicUser = Convert.ToString(dtHeaderData.Rows[0]["BasicAuthUsername"]).Trim();
                        string basicPass = Convert.ToString(dtHeaderData.Rows[0]["BasicAuthPassword"]).Trim();

                        if (!string.IsNullOrEmpty(basicPass))
                        {
                            basicPass = Decrypt(strConnection, basicPass, "1234");
                        }

                        if (!string.IsNullOrEmpty(basicUser) && !string.IsNullOrEmpty(basicPass))
                        {
                            string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{basicUser}:{basicPass}"));
                            return $"Basic {credentials}";
                        }
                        break;

                    case (int)AuthenticationType.OAUTH:
                        string accessTokenURL = Convert.ToString(dtHeaderData.Rows[0]["AccessTokenURL"]).Trim();
                        string clientId = Convert.ToString(dtHeaderData.Rows[0]["ClientID"]).Trim();
                        string clientSecret = Convert.ToString(dtHeaderData.Rows[0]["ClientSecret"]).Trim();
                        string grantType = Convert.ToString(dtHeaderData.Rows[0]["GrantType"]).Trim();
                        string scope = Convert.ToString(dtHeaderData.Rows[0]["Scope"]).Trim();
                        string clientAuth = Convert.ToString(dtHeaderData.Rows[0]["ClientAuthentication"]).Trim();
                        string oauthTokenKey = Convert.ToString(dtHeaderData.Rows[0]["OAuthTokenKey"]).Trim();

                        if (string.IsNullOrEmpty(oauthTokenKey))
                        {
                            oauthTokenKey = "access_token";
                        }

                        Console.WriteLine($"[OAuth] Getting token from: {accessTokenURL}");
                        Console.WriteLine($"[OAuth] ClientID: {clientId}");
                        Console.WriteLine($"[OAuth] GrantType: {grantType}");
                        Console.WriteLine($"[OAuth] Scope: {scope}");
                        Console.WriteLine($"[OAuth] ClientAuth: {clientAuth}");
                        Console.WriteLine($"[OAuth] TokenKey: {oauthTokenKey}");

                        using (var handler = new HttpClientHandler())
                        {
                            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslErrors) => true;
                            using (var client = new HttpClient(handler))
                            {
                                client.DefaultRequestHeaders.Accept.Clear();
                                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                                var tokenRequestData = new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("grant_type", grantType),
                                    new KeyValuePair<string, string>("client_id", clientId),
                                    new KeyValuePair<string, string>("client_secret", clientSecret)
                                };

                                if (!string.IsNullOrEmpty(scope))
                                {
                                    tokenRequestData.Add(new KeyValuePair<string, string>("scope", scope));
                                }

                                if (clientAuth == "Send as Basic Auth header")
                                {
                                    Console.WriteLine("[OAuth] Using Basic Auth header for client credentials");
                                    var basicAuthCredentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{clientId}:{clientSecret}"));
                                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", basicAuthCredentials);
                                    tokenRequestData = tokenRequestData.Where(x => x.Key != "client_secret").ToList();
                                }
                                else
                                {
                                    Console.WriteLine("[OAuth] Sending client credentials in body");
                                }

                                var tokenContent = new FormUrlEncodedContent(tokenRequestData);
                                tokenContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/x-www-form-urlencoded");

                                Console.WriteLine("[OAuth] Requesting access token...");
                                var tokenResponse = client.PostAsync(accessTokenURL, tokenContent).GetAwaiter().GetResult();
                                var tokenBody = tokenResponse.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                                Console.WriteLine($"[OAuth] Token response status: {tokenResponse.StatusCode}");

                                if (tokenResponse.IsSuccessStatusCode)
                                {
                                    JObject tokenJson;
                                    try
                                    {
                                        tokenJson = JsonConvert.DeserializeObject<JObject>(tokenBody);
                                    }
                                    catch (JsonReaderException)
                                    {
                                        Console.WriteLine("[OAuth] Response is not JSON, parsing as query string");
                                        var queryParams = System.Web.HttpUtility.ParseQueryString(tokenBody);
                                        tokenJson = new JObject();
                                        foreach (string key in queryParams.AllKeys)
                                        {
                                            if (key != null)
                                            {
                                                tokenJson[key] = queryParams[key];
                                            }
                                        }
                                    }

                                    var accessToken = tokenJson?[oauthTokenKey]?.ToString();
                                    if (!string.IsNullOrEmpty(accessToken))
                                    {
                                        Console.WriteLine($"[OAuth] Successfully obtained access token (length: {accessToken.Length})");
                                        return $"Bearer {accessToken}";
                                    }
                                    else
                                    {
                                        Console.WriteLine($"[OAuth] Token key '{oauthTokenKey}' not found in response");
                                        Console.WriteLine($"[OAuth] Response body: {tokenBody}");
                                    }
                                }
                                else
                                {
                                    var errorMsg = $"OAuth token request failed: {tokenResponse.StatusCode} - {tokenBody}";
                                    Console.WriteLine($"[OAuth] ERROR: {errorMsg}");
                                    ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, errorMsg);
                                    IntegrationTask.InsertIntegrationLog(strConnection, HeaderID, errorMsg, "OAuth token request failed");
                                }
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                var errorMsg = $"Error getting authorization header: {ex.Message}";
                ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, errorMsg);
                IntegrationTask.InsertIntegrationLog(strConnection, HeaderID, errorMsg, "Authorization error");
            }

            return string.Empty;
        }

        public static string Decrypt(string strConnection, string cipherText, string Password)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            string strValue = string.Empty;


            using (SqlConnection connection = new SqlConnection(strConnection))
            {
                SqlCommand sqlcmd = new SqlCommand($"SELECT TOP 1 Value FROM [{AdminSchema}].AppSetting WHERE Name = 'FIPS COMPLIANCE'", connection);
                // set the destination table name

                connection.Open();

                sqlcmd.CommandType = CommandType.Text;

                object objId = sqlcmd.ExecuteScalar();

                if (objId != null)
                {
                    strValue = Convert.ToString(objId);
                }
                connection.Close();
            }

            if (strValue.ToUpper() == "ON")
            {
                byte[] cipherbytes = Convert.FromBase64String(cipherText);

                PasswordDeriveBytes mdf = new PasswordDeriveBytes(Password,
                new byte[] {0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65,
            0x64, 0x76, 0x65, 0x64, 0x65, 0x76});

                string plainText = DecryptStringFromBytes_Aes(cipherbytes, mdf.GetBytes(32), mdf.GetBytes(16));

                return plainText;
            }
            else
            {
                byte[] cipherBytes = Convert.FromBase64String(cipherText);

                PasswordDeriveBytes pdb = new PasswordDeriveBytes(Password,
                    new byte[] {0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65,
            0x64, 0x76, 0x65, 0x64, 0x65, 0x76});

                byte[] decryptedData = Decrypt(cipherBytes,
                    pdb.GetBytes(32), pdb.GetBytes(16));

                return System.Text.Encoding.Unicode.GetString(decryptedData);
            }

        }

        public static string DecryptStringFromBytes_Aes(byte[] cipherText, byte[] Key, byte[] IV)
        {
            // Check arguments.
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException("cipherText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV");

            // Declare the string used to hold
            // the decrypted text.
            string plaintext = null;


            // Create an AesCryptoServiceProvider object
            // with the specified key and IV.
            using (AesCryptoServiceProvider aesAlg = new AesCryptoServiceProvider())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;
                //aesAlg.Padding = PaddingMode.PKCS7;
                // Create a decrytor to perform the stream transform.
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for decryption.
                using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {

                            // Read the decrypted bytes from the decrypting stream
                            // and place them in a string.

                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }

            }

            return plaintext;

        }
        private static byte[] Decrypt(byte[] cipherData, byte[] Key, byte[] IV)
        {
            MemoryStream ms = new MemoryStream();

            Rijndael alg = Rijndael.Create();

            alg.Key = Key;
            alg.IV = IV;

            CryptoStream cs = new CryptoStream(ms,
                alg.CreateDecryptor(), CryptoStreamMode.Write);

            cs.Write(cipherData, 0, cipherData.Length);

            cs.Close();

            byte[] decryptedData = ms.ToArray();

            return decryptedData;
        }

        public static async Task<T> GetLoginAPISingle<T>(string requestUrl, bool isURLParams, DataTable objLogin, AuthenticationType objAuthenticationType)
        {
            using (var handler = new HttpClientHandler())
            {
                // Accept all SSL certificates
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
                using (var client = new HttpClient(handler))
                {
                    client.Timeout = TimeSpan.FromMinutes(5);
                    client.DefaultRequestHeaders.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue
                    {
                        NoCache = true
                    };

                    // Convert DataTable to single JSON object (first row)
                    string jsonData = "{}";
                    string apiKey = string.Empty;
                    string cleanUrl = requestUrl;

                    if (requestUrl.Contains("Authorization="))
                    {
                        var uri = new Uri(requestUrl);
                        var queryParams = System.Web.HttpUtility.ParseQueryString(uri.Query);

                        // Extract the Authorization token from query string
                        apiKey = queryParams["Authorization"] ?? string.Empty;

                        // Remove Authorization from query string for cleaner request
                        queryParams.Remove("Authorization");

                        // Rebuild URL without Authorization parameter
                        var uriBuilder = new UriBuilder(uri);
                        uriBuilder.Query = queryParams.ToString();
                        cleanUrl = uriBuilder.ToString();

                        System.Diagnostics.Debug.WriteLine($"Extracted Authorization token from URL");
                        System.Diagnostics.Debug.WriteLine($"Clean URL: {cleanUrl}");
                    }

                    // Convert DataTable to single JSON object (first row)
                    if (objLogin != null && objLogin.Rows.Count > 0)
                    {
                        var firstRow = objLogin.Rows[0];
                        var dict = objLogin.Columns
                            .Cast<DataColumn>()
                            .ToDictionary(col => col.ColumnName, col => firstRow[col]?.ToString() ?? "");
                        jsonData = JsonConvert.SerializeObject(dict);
                    }

                    Console.WriteLine($"\n=== GetLoginAPISingle Request ===");
                    Console.WriteLine($"URL: {requestUrl}");
                    Console.WriteLine($"Auth Type: {objAuthenticationType}");
                    Console.WriteLine($"Is URL Params: {isURLParams}");
                    Console.WriteLine($"JSON Data: {jsonData}");
                    Console.WriteLine($"API Key Present: {!string.IsNullOrEmpty(apiKey)}");

                    T apiResponse = default(T);

                    try
                    {
                        switch (objAuthenticationType)
                        {
                            case AuthenticationType.APIKey:
                                Console.WriteLine("[GetLoginAPISingle] Handling APIKey authentication");
                                await HandleAPIKeyAuth(client, objLogin, apiKey, cleanUrl);
                                break;

                            case AuthenticationType.BasicAuth:
                                Console.WriteLine("[GetLoginAPISingle] Handling BasicAuth authentication");
                                await HandleBasicAuth(client, objLogin);
                                break;

                            case AuthenticationType.UserNamePassword:
                                Console.WriteLine("[GetLoginAPISingle] UserNamePassword - credentials in body");
                                break;

                            default:
                                Console.WriteLine("[GetLoginAPISingle] No authentication");
                                break;
                        }

                        HttpResponseMessage response;

                        try
                        {
                            if (objAuthenticationType == AuthenticationType.UserNamePassword && !isURLParams)
                            {
                                Console.WriteLine("[GetLoginAPISingle] Making POST request for UserNamePassword login...");
                                Console.WriteLine($"[GetLoginAPISingle] POST URL: {requestUrl}");
                                Console.WriteLine($"[GetLoginAPISingle] POST Body: {jsonData}");

                                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                                response = await client.PostAsync(requestUrl, content);
                            }
                            else
                            {
                                Console.WriteLine($"[GetLoginAPISingle] Making GET request for {objAuthenticationType} auth...");
                                string finalUrl = objAuthenticationType == AuthenticationType.APIKey ? cleanUrl : requestUrl;
                                Console.WriteLine($"[GetLoginAPISingle] GET URL: {finalUrl}");

                                if (client.DefaultRequestHeaders.Contains("Authorization"))
                                {
                                    var authHeader = client.DefaultRequestHeaders.GetValues("Authorization").FirstOrDefault();
                                    Console.WriteLine($"[GetLoginAPISingle] Authorization header present: {(authHeader != null ? authHeader.Substring(0, Math.Min(20, authHeader.Length)) : "null")}...");
                                }
                                else
                                {
                                    Console.WriteLine($"[GetLoginAPISingle] WARNING: No Authorization header found!");
                                }

                                response = await client.GetAsync(finalUrl);
                            }

                            Console.WriteLine($"[GetLoginAPISingle] Response Status: {response.StatusCode}");
                            Console.WriteLine($"[GetLoginAPISingle] Response Success: {response.IsSuccessStatusCode}");
                        }
                        catch (Exception requestEx)
                        {
                            Console.WriteLine($"[GetLoginAPISingle] Request Error: {requestEx.Message}");
                            throw new Exception($"Request failed: {requestEx.Message}", requestEx);
                        }

                        Console.WriteLine("[GetLoginAPISingle] Processing response...");
                        try
                        {
                            var result = await ProcessResponse<T>(response);
                            Console.WriteLine("[GetLoginAPISingle] Response processed successfully");
                            return result;
                        }
                        catch (Exception processEx)
                        {
                            Console.WriteLine($"[GetLoginAPISingle] ProcessResponse Error: {processEx.Message}");
                            throw;
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"HTTP Error: {ex.Message}");
                        throw new Exception($"HTTP Error: {ex.Message}. URL: {requestUrl}", ex);
                    }
                    catch (JsonException ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"JSON Parsing Error: {ex.Message}");
                        throw new Exception($"JSON Parsing Error: {ex.Message}. Check debug output for raw response.", ex);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Unexpected Error: {ex.Message}");
                        throw new Exception($"Unexpected Error: {ex.Message}", ex);
                    }
                }
            }
        }

        private static async Task HandleAPIKeyAuth(HttpClient client, DataTable objLogin, string apiKey, string cleanUrl)
        {
            string keyToUse = apiKey;
            string keyName = "Authorization";

            Console.WriteLine($"[HandleAPIKeyAuth] Starting - DataTable rows: {objLogin?.Rows.Count ?? 0}");

            if (objLogin != null && objLogin.Rows.Count > 0)
            {
                var row = objLogin.Rows[0];
                Console.WriteLine($"[HandleAPIKeyAuth] DataTable columns: {objLogin.Columns.Count}");

                foreach (DataColumn col in objLogin.Columns)
                {
                    string colName = col.ColumnName;
                    string colValue = row[col]?.ToString() ?? "";
                    Console.WriteLine($"[HandleAPIKeyAuth] Column: {colName}, Value length: {colValue.Length}");

                    if (!string.IsNullOrEmpty(colValue))
                    {
                        keyName = colName;
                        keyToUse = colValue;
                        Console.WriteLine($"[HandleAPIKeyAuth] Using column '{colName}' as key name");
                        break;
                    }
                }
            }

            if (string.IsNullOrEmpty(keyToUse))
            {
                Console.WriteLine($"[HandleAPIKeyAuth] ERROR: No API key found");
                throw new Exception("API Key is required for API Key authentication but was not found");
            }

            if (keyName.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
            {
                if (!keyToUse.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    keyToUse = $"Bearer {keyToUse}";
                    Console.WriteLine($"[HandleAPIKeyAuth] Added Bearer prefix to token");
                }
                client.DefaultRequestHeaders.Add("Authorization", keyToUse);
                Console.WriteLine($"[HandleAPIKeyAuth] Added Authorization header (length: {keyToUse.Length})");
            }
            else
            {
                client.DefaultRequestHeaders.Add(keyName, keyToUse);
                Console.WriteLine($"[HandleAPIKeyAuth] Added custom header '{keyName}'");
            }
        }

        private static async Task HandleBasicAuth(HttpClient client, DataTable objLogin)
        {
            string username = "";
            string password = "";

            if (objLogin != null && objLogin.Rows.Count > 0)
            {
                var row = objLogin.Rows[0];

                // Look for username/password in various column name patterns
                foreach (DataColumn col in objLogin.Columns)
                {
                    string colName = col.ColumnName.ToLower();
                    string colValue = row[col]?.ToString() ?? "";

                    if (colName.Contains("user") || colName.Contains("name") || colName.Equals("username"))
                    {
                        username = colValue;
                    }
                    else if (colName.Contains("pass") || colName.Contains("pwd") || colName.Equals("password"))
                    {
                        password = colValue;
                    }
                }
            }

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                throw new Exception("Username and password are required for Basic Authentication");
            }

            // Create Basic Auth header
            string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
            client.DefaultRequestHeaders.Add("Authorization", $"Basic {credentials}");

            System.Diagnostics.Debug.WriteLine($"Added Basic Authentication header for user: {username}");
        }

        private static async Task<T> ProcessResponse<T>(HttpResponseMessage response)
        {
            try
            {
                // Debug: Log response status
                System.Diagnostics.Debug.WriteLine($"Response Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"Content-Type: {response.Content.Headers.ContentType?.MediaType}");

                // Get raw response first
                string responseContent = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"Response Content Length: {responseContent.Length}");

                // Debug: Log raw response
                System.Diagnostics.Debug.WriteLine($"Raw Response (first 500 chars): {responseContent.Substring(0, Math.Min(500, responseContent.Length))}");

                // Check if response is successful
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"API returned error status {response.StatusCode}: {responseContent}");
                }

                // Validate JSON before deserializing
                if (string.IsNullOrWhiteSpace(responseContent))
                {
                    throw new Exception("API returned empty response");
                }

                if (!responseContent.TrimStart().StartsWith("{") && !responseContent.TrimStart().StartsWith("["))
                {
                    throw new Exception($"Response doesn't appear to be JSON. First character: '{responseContent.TrimStart()[0]}'. Response: {responseContent}");
                }

                // Try to deserialize
                System.Diagnostics.Debug.WriteLine("Attempting to deserialize response...");
                T apiResponse = JsonConvert.DeserializeObject<T>(responseContent);
                System.Diagnostics.Debug.WriteLine("Successfully deserialized response");

                return apiResponse;
            }
            catch (JsonException jsonEx)
            {
                System.Diagnostics.Debug.WriteLine($"JSON Deserialization Error: {jsonEx.Message}");
                throw new Exception($"JSON Deserialization Error: {jsonEx.Message}", jsonEx);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ProcessResponse Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"ProcessResponse StackTrace: {ex.StackTrace}");
                throw;
            }
        }

        private static string GetEntityTableName(string strConnection, int entityId)
        {
            string ConfigSchema = DatabaseSchema.config.ToString();
            if (entityId <= 0)
                return string.Empty;

            try
            {
                using (SqlConnection conn = new SqlConnection(strConnection))
                {
                    // Use TableDefination table to get table name
                    string query = $"SELECT Name FROM [{ConfigSchema}].TableDefination WHERE ID = @EntityId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EntityId", entityId);
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        return result?.ToString() ?? string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting entity table name: {ex.Message}");
                return string.Empty;
            }
        }

        private static string GetEntityFieldName(string strConnection, int entityFieldId)
        {
            string ConfigSchema = DatabaseSchema.config.ToString();
            if (entityFieldId <= 0)
                return string.Empty;

            try
            {
                using (SqlConnection conn = new SqlConnection(strConnection))
                {
                    // Use FieldDefination table to get field name
                    string query = $"SELECT Name FROM [{ConfigSchema}].FieldDefination WHERE ID = @EntityFieldId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@EntityFieldId", entityFieldId);
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        return result?.ToString() ?? string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting entity field name: {ex.Message}");
                return string.Empty;
            }
        }

        static string firstFieldName = "";

        static bool isProcessed = false;

        private static List<Tuple<string, object>> GetValuesFromJsonRecursive(JObject obj, DataTable dtColumnCollection, string strTableName, string strConnection, int UserID, int HeaderID, int customerID, List<FieldCollections> fieldCollectionlist, List<ErrorLog> errors, string integrationName, List<Tuple<string, object>> fieldNames)

        {
            try
            {

                string strQueryFileds = string.Empty;
                string strQueryValueFields = string.Empty;
                string strQueryUpdate = string.Empty;
                string strQuerywhere = string.Empty;

                foreach (var property in obj.Properties())
                {
                    if (property.Value.Type == JTokenType.Object)
                    {
                        fieldNames = GetValuesFromJsonRecursive(property.Value as JObject,



                            dtColumnCollection, strTableName, strConnection, UserID, HeaderID, customerID, fieldCollectionlist, errors, integrationName, fieldNames);
                    }
                    else if (property.Value.Type == JTokenType.Array)
                    {
                        fieldNames = GetValuesFromJsonRecursive(property.Value as JArray, dtColumnCollection, strTableName, strConnection, UserID, HeaderID, customerID, fieldCollectionlist, errors, integrationName, fieldNames);
                    }
                    else
                    {
                        if (dtColumnCollection != null && dtColumnCollection.Rows.Count > 0)
                        {
                            DataRow[] dr = dtColumnCollection.Select("ResponseField='" + property.Name + "'");
                            if (dr != null && dr.Length > 0)
                            {
                                if (string.IsNullOrEmpty(firstFieldName))
                                {
                                    firstFieldName = property.Name;
                                }
                                else
                                {
                                    if (property.Name == firstFieldName)
                                    {
                                        SaveRestGetDataInner(fieldNames, dtColumnCollection, strTableName, strConnection, UserID, HeaderID, customerID, fieldCollectionlist, errors, integrationName);
                                        fieldNames.Clear();
                                    }
                                }

                                fieldNames.Add(new Tuple<string, object>(property.Name, property.Value));
                            }
                        }
                    }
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
                ExceptionWriter.WriteLogEntry("Rest Pull Response for customer ID " + customerID + " " + DateTime.Now.ToString());
                ExceptionWriter.WriteLogEntry("Rest Pull Response Error --- " + HeaderID + "---" + Convert.ToString(strerrorMsg) + "---- " + DateTime.Now.ToString());

                //IntegrationTask.SaveIntegrationTaskStatuswithFailure(strConnection, HeaderID.ToString(), DateTime.Now.Date, true, true,2, 0, 0, Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]), false);

                IntegrationTask.InsertIntegrationLog(strConnection, HeaderID, strerrorMsg.ToString(), "Error occured while saving data into table");

                ErrorLog.ErrorCollation(errors, obj.ToString(), string.Empty, strerrorMsg.ToString());
                ErrorLog.CreateCsvLogFile(strConnection, HeaderID, integrationName, IntegrationType.RestGet, customerID, UserID, errors);
            }

            return fieldNames;
        }

        private static List<Tuple<string, object>> GetValuesFromJsonRecursive(JArray array, DataTable dtColumnCollection, string strTableName, string strConnection, int UserID, int HeaderID, int customerID, List<FieldCollections> fieldCollectionlist, List<ErrorLog> errors, string integrationName, List<Tuple<string, object>> fieldNames)
        {
            foreach (var item in array)
            {
                if (item.Type == JTokenType.Object)
                {
                    GetValuesFromJsonRecursive(item as JObject, dtColumnCollection, strTableName, strConnection, UserID, HeaderID, customerID, fieldCollectionlist, errors, integrationName, fieldNames);
                }
                else if (item.Type == JTokenType.Array)
                {
                    GetValuesFromJsonRecursive(item as JArray, dtColumnCollection, strTableName, strConnection, UserID, HeaderID, customerID, fieldCollectionlist, errors, integrationName, fieldNames);
                }
                else
                {
                    Console.WriteLine($"Value: {item}");
                }
            }
            return fieldNames;
        }
        private static List<Tuple<string, string>> SaveRestGetDataInner(List<Tuple<string, object>> fieldNames, DataTable dtColumnCollection, string strTableName, string strConnection, int UserID, int HeaderID, int customerID, List<FieldCollections> fieldCollectionlist, List<ErrorLog> errors, string integrationName)
        {
            Console.WriteLine($"[DATA-INNER] SaveRestGetDataInner called with {fieldNames?.Count ?? 0} fields");
            var result = new List<Tuple<string, string>>();
            string ConfigSchema = DatabaseSchema.config.ToString();
            string AppSchema = DatabaseSchema.config.ToString();
            try
            {
                if (fieldNames == null || fieldNames.Count == 0)
                {
                    Console.WriteLine($"[DATA-INNER] ERROR: No field data provided");
                    result.Add(new Tuple<string, string>("Error", "No field data provided."));
                    return result;
                }

                Console.WriteLine($"[DATA-INNER] Fields to process: {string.Join(", ", fieldNames.Select(f => f.Item1))}");

                using (SqlConnection conn = new SqlConnection(strConnection))
                {
                    conn.Open();

                    // 1️⃣ Build a lookup dictionary from fieldNames (FieldName → Value)
                    var fieldDict = fieldNames
                        .GroupBy(f => f.Item1)
                        .ToDictionary(g => g.Key, g => g.Last().Item2);

                    // 2️⃣ Build field/value lists based on column mapping
                    List<string> columnNames = new List<string>();
                    List<string> valueParams = new List<string>();
                    List<SqlParameter> sqlParams = new List<SqlParameter>();

                    Console.WriteLine($"[DATA-INNER] Processing {dtColumnCollection.Rows.Count} column mappings");

                    foreach (DataRow mapRow in dtColumnCollection.Rows)
                    {
                        string responseField = Convert.ToString(mapRow["ResponseField"]);

                        // Get the actual table field name based on EntityFieldId
                        string tableField = string.Empty;
                        if (!Convert.IsDBNull(mapRow["EntityFieldId"]) && Convert.ToInt32(mapRow["EntityFieldId"]) > 0)
                        {
                            int entityFieldId = Convert.ToInt32(mapRow["EntityFieldId"]);
                            tableField = GetEntityFieldName(strConnection, entityFieldId);
                        }

                        if (!string.IsNullOrEmpty(responseField) && !string.IsNullOrEmpty(tableField))
                        {
                            object value = fieldDict.ContainsKey(responseField)
                                ? fieldDict[responseField]
                                : DBNull.Value;

                            // Check for default value if no response value found
                            if ((value == null || value == DBNull.Value || string.IsNullOrEmpty(value.ToString())))
                            {
                                string defaultValue = Convert.ToString(mapRow["HeaderTableFieldDefaultValue"]);
                                if (!string.IsNullOrEmpty(defaultValue))
                                    value = defaultValue;
                                else
                                    value = DBNull.Value;
                            }

                            columnNames.Add($"[{tableField}]");
                            valueParams.Add($"@{tableField}");
                            // Convert JValue/JToken to plain .NET type if needed
                            if (value is JValue jv)
                                value = jv.Value; // extract inner primitive (string, int, etc.)

                            sqlParams.Add(new SqlParameter($"@{tableField}", value ?? DBNull.Value));
                        }
                    }

                    // 3️⃣ Add audit fields
                    columnNames.Add("[CreatedBy]");
                    columnNames.Add("[CreatedDate]");
                    valueParams.Add("@CreatedBy");
                    valueParams.Add("@CreatedDate");
                    sqlParams.Add(new SqlParameter("@CreatedBy", UserID));
                    sqlParams.Add(new SqlParameter("@CreatedDate", DateTime.Now));

                    // 4️⃣ Construct the INSERT query
                    string insertQuery = $@"
                INSERT INTO [{AppSchema}].{strTableName} ({string.Join(",", columnNames)})
                VALUES ({string.Join(",", valueParams)})";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddRange(sqlParams.ToArray());
                        cmd.ExecuteNonQuery();
                    }

                    result.Add(new Tuple<string, string>("Success", $"Inserted into {strTableName}"));
                }
            }
            catch (Exception ex)
            {
                result.Add(new Tuple<string, string>("Error", ex.Message));
                ErrorLog.ErrorCollation(errors, ex.ToString(), $"{integrationName}: Failed while saving REST pull data");
            }

            return result;
        }

        #endregion RestpullIntegration Related Code 

        #region XmlFileIntegration
        private static void ProcessXMLFilePullIntegrationHeaderData(CommonIntegrationData objCommonIntegrationData)
        {
            var errors = new List<ErrorLog>();
            int intUserID = GetUserID(objCommonIntegrationData.strConnection);

            DataTable headerConfigData = GetXMLFileIntegrationFrameworkHeaderData(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID);

            if (headerConfigData != null && headerConfigData.Rows.Count > 0)
            {
                try
                {
                    if (!string.IsNullOrEmpty(objCommonIntegrationData.strCustomerID))
                    {
                        Console.WriteLine("Process XML File Pull Integration (For CustomerID : " + objCommonIntegrationData.strCustomerID + ") : " + Convert.ToString(headerConfigData.Rows[0]["Name"]));
                    }
                    else
                    {
                        Console.WriteLine("Process XML File Pull Integration : " + Convert.ToString(headerConfigData.Rows[0]["Name"]));
                    }

                    int taskStatusId = IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(headerConfigData.Rows[0]["ID"]), DateTime.Now.Date, false, false, 4, 0, 0, Convert.ToBoolean(headerConfigData.Rows[0]["TaskEnabled"]), false);
                    bool IsExist = (taskStatusId > 0);
                    //Added Statically
                    IsExist = false;

                    if (!IsExist)
                    {
                        string SFTPFolder = Convert.ToString(headerConfigData.Rows[0]["SftpFolder"]);
                        string FileName = Convert.ToString(headerConfigData.Rows[0]["FileName"]);
                        string NetworkFolder = Convert.ToString(headerConfigData.Rows[0]["NetworkFolder"]);
                        string SFTPHostName = Convert.ToString(headerConfigData.Rows[0]["FtpHostName"]);
                        string SFTPUserName = Convert.ToString(headerConfigData.Rows[0]["FtpUserName"]);
                        string SFTPPassword = Convert.ToString(headerConfigData.Rows[0]["FtpPasswordOrKeyFile"]);
                        int ExportFolderLocationType = Convert.ToInt32(headerConfigData.Rows[0]["LocationType"]);
                        byte[] bytes = Convert.FromBase64String(SFTPPassword);

                        DataTable detailConfigData = GetXMLFileIntegrationFrameworkDetailData(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID);

                        DataTable detailEntityData = new DataTable();
                        string headerEntityName = Convert.ToString(detailConfigData.Rows[0]["HeaderEntityName"]);

                        if (!string.IsNullOrEmpty(headerEntityName))
                        {

                            if (!string.IsNullOrEmpty(headerEntityName))
                            {
                                var detailRows = detailConfigData.AsEnumerable()
                                    .Where(r => r["MappingType"]?.ToString() == "Detail");

                                if (detailRows.Any())
                                {
                                    detailEntityData = detailRows.CopyToDataTable();
                                }
                                else
                                {
                                    detailEntityData = null;
                                }
                            }
                        }



                        if (detailConfigData != null && detailConfigData.Rows.Count > 0)
                        {
                            string patternWithWildcards = "^" + Regex.Escape(FileName).Replace("\\*", ".*").Replace("\\?", ".") + "$";
                            Regex regex = new Regex(patternWithWildcards, RegexOptions.IgnoreCase);

                            bool existsFile = true;
                            var results = GetMatchedFileStream(ExportFolderLocationType, SFTPHostName, SFTPUserName, SFTPPassword, SFTPFolder, NetworkFolder, regex);
                            if (!string.IsNullOrWhiteSpace(results.FileName) && results.FileStream != null)
                            {
                                string fileExtension = System.IO.Path.GetExtension(results.FileName);

                                if (!string.IsNullOrWhiteSpace(fileExtension) && fileExtension.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                                {
                                    results.FileStream.Position = 0;
                                    XmlDocument xmlDoc = new XmlDocument();

                                    using (XmlReader reader = XmlReader.Create(results.FileStream))
                                    {
                                        xmlDoc.Load(reader);
                                    }


                                    XmlNodeList root = xmlDoc.DocumentElement.ChildNodes;

                                    int counter = xmlDoc.DocumentElement.ChildNodes.Cast<XmlNode>().Count(node => !string.IsNullOrEmpty(node.InnerXml));
                                    bool allNodesHaveContent = xmlDoc.DocumentElement.ChildNodes.Cast<XmlNode>().All(node => !string.IsNullOrWhiteSpace(node.InnerXml));

                                    if (allNodesHaveContent)
                                    {
                                        Console.WriteLine("Response have a records.......");

                                        DataTable entityMappingTable = detailConfigData.AsEnumerable().Where(row => !string.IsNullOrEmpty(row.Field<string>("HeaderEntityName"))).CopyToDataTable();
                                        if (entityMappingTable?.Rows?.Count > 0)
                                        {
                                            var headerEntityNames = detailConfigData.AsEnumerable().Where(row => row.Field<string>("MappingType") == "Header" && !string.IsNullOrEmpty(row.Field<string>("HeaderEntityName"))).Select(row => row.Field<string>("HeaderEntityName")).Distinct();

                                            try
                                            {
                                                foreach (string entityName in headerEntityNames)
                                                {
                                                    var detailEntityNames = entityMappingTable.AsEnumerable().Where(row => row.Field<string>("MappingType") == "Detail").Select(row => row.Field<string>("DetailEntityName")).Distinct().ToList();


                                                    var matchingRows = detailConfigData.AsEnumerable()
                                                       .Where(row => row.Field<string>("HeaderEntityName") == entityName);

                                                    DataTable filteredEntityTable = matchingRows.Any()
                                                        ? matchingRows.CopyToDataTable()
                                                        : detailConfigData.Clone();

                                                    if (filteredEntityTable?.Rows.Count > 0)
                                                    {
                                                        foreach (XmlNode mainNode in root)
                                                        {

                                                            var FieldCollection = new List<FieldCollection>();
                                                            var DetailFieldCollection = new List<FieldCollection>();
                                                            var MappingNodeCollection = new List<NodeCollection>();

                                                            XmlNodeList FirstRoot = mainNode.ChildNodes;

                                                            foreach (XmlNode childNode in FirstRoot)
                                                            {
                                                                if (childNode.HasChildNodes && childNode.FirstChild.NodeType == XmlNodeType.Element)
                                                                {
                                                                    NodeCollection NodeCollection = new NodeCollection();

                                                                    XmlNodeList AnotherFirstRoot = childNode.ChildNodes;

                                                                    for (int k = 0; k < AnotherFirstRoot.Count; k++)
                                                                    {
                                                                        XmlNode AnotherchildNode = AnotherFirstRoot[k];
                                                                        if (detailEntityData != null && detailEntityData.Rows.Count > 0)
                                                                        {
                                                                            GetFieldCollectionsFromXmlNodeInnerUsingXMLFileIntegrationForTransaction(AnotherchildNode, FieldCollection, DetailFieldCollection, detailEntityData, mainNode.Name, objCommonIntegrationData.strConnection);
                                                                        }
                                                                        else
                                                                        {
                                                                            continue;
                                                                        }
                                                                    }


                                                                    NodeCollection.MappingFieldCollection = DetailFieldCollection;

                                                                    MappingNodeCollection.Add(NodeCollection);

                                                                    DetailFieldCollection = new List<FieldCollection>();



                                                                }
                                                                else
                                                                {
                                                                    GetFieldCollectionsFromXmlNodeInnerUsingXMLFileIntegrationForTransaction(childNode, FieldCollection, DetailFieldCollection, filteredEntityTable, mainNode.Name, objCommonIntegrationData.strConnection);
                                                                }
                                                            }

                                                            SaveEnityData(entityName, detailEntityNames, detailConfigData, results.FileName, fileExtension, headerConfigData, FieldCollection, MappingNodeCollection, objCommonIntegrationData.strConnection, intUserID);
                                                        }
                                                    }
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
                                                //IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, "Process XML File Pull Integration : " + strerrorMsg.ToString(), "Error occured while saving data into Entity");
                                                ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());
                                                LogSqlException(ex);

                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, "Process XML File Pull Integration : File Not Found", string.Empty, taskStatusId);
                                ErrorLog.ErrorCollation(errors, string.Empty, "File Not Found");

                            }

                            if (existsFile)
                            {
                                IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, "Process XML File Pull Integration : File found", string.Empty, taskStatusId);
                            }
                            else
                            {
                                IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, "Process XML File Pull Integration : File Not Found", string.Empty, taskStatusId);
                                ErrorLog.ErrorCollation(errors, string.Empty, "File Not Found");
                            }
                        }
                        else
                        {
                            IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, "Process XML File Pull Integration : Field Mapping is not Exists", string.Empty, taskStatusId);
                            ErrorLog.ErrorCollation(errors, string.Empty, "Field Mapping is not Exists");
                        }

                        IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(headerConfigData.Rows[0]["ID"]), DateTime.Now.Date, true, false, 4, 0, 0, Convert.ToBoolean(headerConfigData.Rows[0]["TaskEnabled"]), false);
                        IntegrationTask.SaveLastRunDateTime(objCommonIntegrationData.strConnection, IntegrationType.XmlFile, Convert.ToString(headerConfigData.Rows[0]["ID"]));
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
                    int taskStatusId = IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(headerConfigData.Rows[0]["ID"]), DateTime.Now.Date, true, true, 4, 0, 0, Convert.ToBoolean(headerConfigData.Rows[0]["TaskEnabled"]), false);

                    IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, "Process XML File Pull Integration : " + strerrorMsg.ToString(), "ProcessXMLFilePullIntegrationHeaderData", taskStatusId);
                    ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());
                    ErrorLog.CreateCsvLogFile(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, Convert.ToString(headerConfigData.Rows[0]["Name"]), IntegrationType.XmlFile, Convert.ToInt32(objCommonIntegrationData.strCustomerID), intUserID, errors);
                    LogSqlException(ex);
                }
            }

        }
        private static int GetUserID(string strConnection)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();

            Int32 intUserID = 0;

            using (var conn = new SqlConnection(strConnection))
            {
                conn.Open();
                string strQuery = string.Empty;
#if (UseeQuipOnDemand)
                                    strQuery = " select top 1 UserID from [User] where UserID in (select User_ID from [User_Profile] )";
#else
                strQuery = "select case when exists (select UserID from [User] where UserName = 'Admin') then (select UserID from [User] where UserName = 'Admin') else (select top 1 UserID from [User] where UserID in (select User_ID from [User_Profile] )) end ";
#endif
                strQuery = $"select * from [{AdminSchema}].Appuser";


                intUserID = conn.ExecuteScalar<int>(strQuery);


            }

            return intUserID;
        }
        public static DataTable GetXMLFileIntegrationFrameworkHeaderData(string strConnection, int IntegrationFrameworkHeaderID, bool IntegrationsToExecute = false)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            var errors = new List<ErrorLog>();
            DataTable dt = new DataTable();


            try
            {
                string strQuery = $@"select * from [{AdminSchema}].XmlIntegrationHeader where 1 = 1 AND ISNULL(TaskEnabled,0) = 1 ";
                var parameters = new DynamicParameters();
                if (IntegrationFrameworkHeaderID > 0)
                {
                    strQuery = strQuery + " and  ID = @IntegrationFrameworkHeaderID";
                    parameters.Add("@IntegrationFrameworkHeaderID", IntegrationFrameworkHeaderID);
                }

                if (IntegrationsToExecute)
                {
                    strQuery = strQuery + $" and ID not in (select IntegrationID from [{AdminSchema}].IntegrationTaskStatus where IntegrationType = '{IntegrationTypeHelper.IntegrationTypeDataValueMapping[IntegrationType.XmlFile]}' and (Integration_Last_Run_Status = 0 or Integration_Last_Run_Status = 2) and cast(Integration_Last_Runtime as date) <> CAST(GETDATE() as date)) ";
                }
                using (var connection = new SqlConnection(strConnection))
                {
                    connection.Open();
                    using (var reader = connection.ExecuteReader(strQuery, parameters))
                    {
                        dt.Load(reader);
                    }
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
                IntegrationTask.InsertIntegrationLog(strConnection, IntegrationFrameworkHeaderID, strerrorMsg.ToString(), "GetXMLFileIntegrationFrameworkHeaderData");
                ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());
            }
            return dt;
        }
        public static DataTable GetXMLFileIntegrationFrameworkDetailData(string strConnection, int IntegrationFrameworkHeaderID)
        {
            string AdminSchema = DatabaseSchema.admin.ToString();
            string ConfigSchema = DatabaseSchema.config.ToString();
            var errors = new List<ErrorLog>();
            DataTable dt = new DataTable();
            try
            {
                string strQuery = $@"SELECT DISTINCT 
XIFD.HeaderConfigurationID,
 XIFD.FileFieldName,
    ISNULL(TD_H.Name,'') AS HeaderEntityName, 
    ISNULL(FD_H.Name,'') AS HeaderFieldName, 
    ISNULL(TD_D.Name,'') AS DetailEntityName, 
    ISNULL(FD_D.Name,'') AS DetailFieldName,
	     COALESCE(ST_H.Name, ST_D.Name) AS SourceTableName,
    COALESCE(FD_H.Mandatory, FD_D.Mandatory) AS Mandatory,
         COALESCE(FD_H.Length, FD_D.Length) AS Length,
		 COALESCE(FD_H.Precision, FD_D.Precision) AS Precision,
		 COALESCE(FD_H.Scale, FD_D.Scale) AS Scale,
	     COALESCE(FD_H.MinValue, FD_D.MinValue) AS MinValue,
		 COALESCE(FD_H.MaxValue, FD_D.MaxValue) AS MaxValue,

     COALESCE(FD_Source_H.Name, FD_Source_D.Name) AS SourceTextFieldName,
     COALESCE(FT_H.Name,FT_D.Name, '') AS FieldType,

	 -- Determine mapping type
    CASE 
        WHEN XIFD.FieldDefinitionID IS NOT NULL AND XIFD.DetailFieldId IS NOT NULL THEN 'Header+Detail'
        WHEN XIFD.FieldDefinitionID IS NOT NULL THEN 'Header'
        WHEN XIFD.DetailFieldId IS NOT NULL THEN 'Detail'
    END AS MappingType,

       -- Determine identification field
    CASE 
    WHEN FD_H.ID IS NOT NULL AND EXISTS (
        SELECT 1 FROM [{ConfigSchema}].RowIdentificationFields RIF_H
        WHERE RIF_H.TableDefinationID = TD_H.ID 
          AND RIF_H.FieldDefinationID = FD_H.ID
    )
    OR FD_D.ID IS NOT NULL AND EXISTS (
        SELECT 1 FROM [{ConfigSchema}].RowIdentificationFields RIF_D
        WHERE RIF_D.TableDefinationID = TD_D.ID 
          AND RIF_D.FieldDefinationID = FD_D.ID
    )
    THEN 1
    ELSE 0
END AS IsIdentificationField
FROM [{AdminSchema}].XmlIntegrationDetail AS XIFD
INNER JOIN [{AdminSchema}].XmlIntegrationHeader AS XIFH ON XIFH.ID = XIFD.HeaderConfigurationID
LEFT JOIN [{ConfigSchema}].TableDefination AS TD_H ON XIFH.HeaderEntity = TD_H.ID
LEFT JOIN [{ConfigSchema}].FieldDefination AS FD_H ON FD_H.ID = XIFD.FieldDefinitionID 
LEFT JOIN [{ConfigSchema}].TableDefination AS TD_D ON XIFD.DetailEntity = TD_D.ID
LEFT JOIN [{ConfigSchema}].FieldDefination AS FD_D ON XIFD.DetailFieldId = FD_D.ID
LEFT JOIN [{ConfigSchema}].FieldType AS FT_H ON FD_H.TypeId = FT_H.ID
LEFT JOIN [{ConfigSchema}].FieldType AS FT_D ON FD_D.TypeId = FT_D.ID
-- Header source joins
LEFT JOIN [{ConfigSchema}].TableDefination AS ST_H 
    ON ST_H.ID = FD_H.SourceTableId
LEFT JOIN [{ConfigSchema}].FieldDefination AS FD_Source_H 
    ON FD_Source_H.ID = FD_H.TextFieldId

-- Detail source joins
LEFT JOIN [{ConfigSchema}].TableDefination AS ST_D 
    ON ST_D.ID = FD_D.SourceTableId
LEFT JOIN [{ConfigSchema}].FieldDefination AS FD_Source_D 
    ON FD_Source_D.ID = FD_D.TextFieldId
WHERE 1 = 1
";
                if (IntegrationFrameworkHeaderID > 0)
                {
                    strQuery = strQuery + " AND  XIFD.HeaderConfigurationID = @IntegrationFrameworkHeaderID";
                }
                using (var connection = new SqlConnection(strConnection))
                {
                    var parameters = new DynamicParameters();

                    if (IntegrationFrameworkHeaderID > 0)
                    {
                        parameters.Add("@IntegrationFrameworkHeaderID", IntegrationFrameworkHeaderID);
                    }

                    connection.Open();

                    using (var reader = connection.ExecuteReader(strQuery.Trim(), parameters, commandTimeout: 0))
                    {
                        dt.Load(reader);
                    }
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

                IntegrationTask.InsertIntegrationLog(strConnection, IntegrationFrameworkHeaderID, strerrorMsg.ToString(), "GetXMLFileIntegrationFrameworkDetailData");
                ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());
                LogSqlException(ex, contextId: IntegrationFrameworkHeaderID);
            }

            return dt;
        }
        public static void GetFieldCollectionsFromXmlNodeInnerUsingXMLFileIntegrationForTransaction(XmlNode childNode, List<FieldCollection> objParentFieldCollectionList, List<FieldCollection> objChildFieldCollectionList, DataTable dtMapCollection, string strParentNodeName, string strConnection)
        {
            try
            {

                string strParentName = string.Empty;
                XmlNode tempElement = childNode;

                while (tempElement?.ParentNode != null)
                {
                    XmlNode parent = tempElement.ParentNode;

                    if (parent.NodeType == XmlNodeType.Element && !(parent is XmlElement element && element.HasAttributes))
                    {
                        strParentName = string.IsNullOrEmpty(strParentName)
                            ? parent.Name
                            : $"{parent.Name}/{strParentName}";
                    }

                    tempElement = parent;
                }

                if (string.IsNullOrEmpty(strParentName))
                {
                    strParentName = strParentNodeName;
                }

                string strActualName = $"{strParentName}/{childNode.Name}".ToUpper();
                string safeActualName = strActualName.Replace("'", "''").ToUpper();
                DataRow[] drMapp = dtMapCollection.Select($"FileFieldName = '{safeActualName}'");

                if (drMapp?.Length > 0)
                {
                    foreach (DataRow row in drMapp)
                    {
                        string mappingType = Convert.ToString(row["MappingType"]);
                        string xmlPath = Convert.ToString(row["FileFieldName"]);
                        string xmlColumnName = xmlPath.Split('/').Last();
                        string fieldType = Convert.ToString(row["FieldType"]);
                        bool isIdentificationField = Convert.ToBoolean(row["IsIdentificationField"]);
                        int Length = DBNull.Value.Equals(row["Length"]) ? 0 : Convert.ToInt32(row["Length"]);
                        int Precision = DBNull.Value.Equals(row["Precision"]) ? 0 : Convert.ToInt32(row["Precision"]);
                        int Scale = DBNull.Value.Equals(row["Scale"]) ? 0 : Convert.ToInt32(row["Scale"]);
                        bool MinValue = DBNull.Value.Equals(row["MinValue"]) ? false : Convert.ToBoolean(row["MinValue"]);
                        bool MaxValue = DBNull.Value.Equals(row["MaxValue"]) ? false : Convert.ToBoolean(row["MaxValue"]);
                        bool Mandatory = DBNull.Value.Equals(row["Mandatory"]) ? false : Convert.ToBoolean(row["Mandatory"]);

                        string innerText = childNode?.InnerText?.Replace("'", "''") ?? "";

                        var dropdownTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                             {
                                 "dropdown", "radiogroup", "checkboxgroup"
                             };

                        var dropdownLookups = BuildDropdownLookups(dtMapCollection, dropdownTypes, strConnection);

                        if (mappingType == "Header")
                        {
                            string headerFieldName = Convert.ToString(row["HeaderFieldName"]);

                            bool isNewHeaderField = !string.IsNullOrEmpty(headerFieldName) &&
                                !objParentFieldCollectionList.Any(x => x.HeaderFieldName == headerFieldName);



                            if (dropdownTypes.Contains(fieldType))
                            {
                                var lookupKey = innerText?.Trim().ToLower() ?? "";
                                if (dropdownLookups.TryGetValue(headerFieldName, out var lookupMapObj)
    && lookupMapObj is Dictionary<string, object> lookupMap)
                                {
                                    if (lookupMap.TryGetValue(lookupKey, out var idObj) && idObj is int idInt)
                                    {
                                        string id = idInt.ToString(); // Convert int to string
                                        innerText = id;
                                    }
                                }
                            }

                            if (isNewHeaderField)
                            {
                                objParentFieldCollectionList.Add(new FieldCollection
                                {
                                    HeaderFieldName = headerFieldName,
                                    HeaderFieldType = fieldType,
                                    HeaderFieldValue = innerText,
                                    ColumnName = xmlColumnName,
                                    IsIdentificationField = isIdentificationField,
                                    Length = Length,
                                    Precision = Precision,
                                    Scale = Scale,
                                    MinValue = MinValue,
                                    MaxValue = MaxValue,
                                    Mandatory = Mandatory
                                });
                            }
                        }
                        else if (mappingType == "Detail")
                        {
                            string detailFieldName = Convert.ToString(row["DetailFieldName"]);

                            bool isNewDetailField = !string.IsNullOrEmpty(detailFieldName) &&
                                !objChildFieldCollectionList.Any(x => x.DetailFieldName == detailFieldName);
                            if (dropdownTypes.Contains(fieldType))
                            {
                                var lookupKey = innerText?.Trim().ToLower() ?? "";
                                if (dropdownLookups.TryGetValue(detailFieldName, out var lookupMapObj)
    && lookupMapObj is Dictionary<string, object> lookupMap)
                                {
                                    if (lookupMap.TryGetValue(lookupKey, out var idObj) && idObj is int idInt)
                                    {
                                        string id = idInt.ToString(); // Convert int to string
                                        innerText = id;
                                    }
                                }
                            }

                            if (isNewDetailField)
                            {
                                objChildFieldCollectionList.Add(new FieldCollection
                                {
                                    DetailFieldName = detailFieldName,
                                    DetailFieldType = fieldType,
                                    DetailFieldValue = innerText,
                                    TableName = Convert.ToString(row["DetailEntityName"]),
                                    ColumnName = xmlColumnName,
                                    IsIdentificationField = isIdentificationField,
                                    Length = Length,
                                    Precision = Precision,
                                    Scale = Scale,
                                    MinValue = MinValue,
                                    MaxValue = MaxValue,
                                    Mandatory = Mandatory
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSqlException(ex);
            }
        }
        public static void SaveEnityData(string strTableName, List<string> detailEntityNames, DataTable detailConfigData, string strActualFileName, string fileExtension, DataTable headerConfigData, List<FieldCollection> ParentFieldCollectionList, List<NodeCollection> NodeCollectionListForChild, string strConnection, int UserID)
        {
            var errors = new List<ErrorLog>();
            var sbSQL = new StringBuilder();
            int Id = 0;

            string headerEntityName = strTableName;
            var failedRows = new List<(int RowIndex, List<string> Errors, List<string> ErrorColumns)>();
            int RowIndex = 1;
            try
            {
                var headerResult = ProcessFields(ParentFieldCollectionList,
                                                 headerEntityName,
                                                 headerEntityName,
                                                 UserID,
                                                 detailConfigData, RowIndex);

                if (headerResult.Errors.Any())
                {
                    failedRows.Add((
                        RowIndex: 1,
                        Errors: headerResult.Errors,
                        ErrorColumns: headerResult.ErrorColumns
                    ));
                    HandleRejectedFile(ParentFieldCollectionList, failedRows, strActualFileName, fileExtension,
                                       strConnection, headerConfigData, detailConfigData.Rows[0]["HeaderConfigurationID"]);
                    return;
                }

                string headerSql = BuildInsertUpdateSQLForHeader(
                                                        headerEntityName,
                                                        headerResult.UpdateFields,
                                                        headerResult.InsertFields,
                                                        headerResult.InsertValues,
                                                        headerResult.WhereClause
                                                        );

                using (var connection = new SqlConnection(strConnection))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserID", UserID);
                    Id = Convert.ToInt32(connection.ExecuteScalar(headerSql, parameters));
                }
            }
            catch (Exception exHeader)
            {
                var strerrorMsg = new StringBuilder();
                strerrorMsg.AppendLine(exHeader.Message);
                strerrorMsg.AppendLine(exHeader.StackTrace);
                if (exHeader.InnerException != null)
                {
                    strerrorMsg.AppendLine(exHeader.InnerException.Message);
                    strerrorMsg.AppendLine(exHeader.InnerException.StackTrace);
                }

                IntegrationTask.InsertIntegrationLog(strConnection, 0, strerrorMsg.ToString(), "SaveEntityData");
                ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());

                LogSqlException(exHeader,
                    headerEntityName,
                    UserID,
                    new List<string>(),
                    ParentFieldCollectionList,
                    f => Convert.ToString(f.HeaderFieldValue),
                    f => f.ColumnName,
                    f => f.HeaderFieldName,
                    f => f.HeaderFieldType);
            }
            if (Id > 0)
            {
                int rowIndex = 1;
                foreach (string detailEntityName in detailEntityNames)
                {
                    var fieldsForCurrentEntity = NodeCollectionListForChild
                            .SelectMany(n => n.MappingFieldCollection)
                            .Where(f => f.TableName == detailEntityName)
                            .GroupBy(f => f.DetailFieldName)
                            .Select(g => g.First())
                            .ToList();
                    try
                    {
                        if (!fieldsForCurrentEntity.Any()) continue;

                        var detailResult = ProcessFields(fieldsForCurrentEntity,
                                                         detailEntityName,
                                                         headerEntityName,
                                                         UserID,
                                                         detailConfigData,
                                                         rowIndex,
                                                         Id);

                        if (detailResult.Errors.Any())
                        {
                            failedRows.Add((
                                RowIndex: 1,
                                Errors: detailResult.Errors,
                                ErrorColumns: detailResult.ErrorColumns
                            ));
                            HandleRejectedFile(fieldsForCurrentEntity, failedRows, strActualFileName, fileExtension,
                                               strConnection, headerConfigData, detailConfigData.Rows[0]["HeaderConfigurationID"]);
                            continue;
                        }

                        // Build SQL and execute
                        string sqlPart = BuildInsertUpdateSQLForDetail(detailEntityName,
                                                              headerEntityName,
                                                              detailResult.UpdateFields,
                                                              detailResult.InsertFields,
                                                              detailResult.InsertValues,
                                                              detailResult.WhereClause
                                                              );

                        using (var connection = new SqlConnection(strConnection))
                        {
                            var parameters = new DynamicParameters();
                            parameters.Add("@Id", Id);
                            connection.ExecuteScalar(sqlPart, parameters, commandType: CommandType.Text);
                        }

                        string successMessage = $"Detail entity '{detailEntityName}' saved successfully.";
                        Console.WriteLine(successMessage);
                        IntegrationTask.InsertIntegrationLog(strConnection, 0, successMessage, "SaveEntityData");
                    }
                    catch (Exception exDetail)
                    {
                        var strerrorMsg = new StringBuilder();
                        strerrorMsg.AppendLine(exDetail.Message);
                        strerrorMsg.AppendLine(exDetail.StackTrace);
                        if (exDetail.InnerException != null)
                        {
                            strerrorMsg.AppendLine(exDetail.InnerException.Message);
                            strerrorMsg.AppendLine(exDetail.InnerException.StackTrace);
                        }

                        IntegrationTask.InsertIntegrationLog(strConnection, 0, strerrorMsg.ToString(), "SaveEntityData");
                        ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());

                        LogSqlException(exDetail,
                            detailEntityName,
                            UserID,
                            new List<string>(),
                            fieldsForCurrentEntity,
                            f => Convert.ToString(f.DetailFieldValue),
                            f => f.ColumnName,
                            f => f.DetailFieldName,
                            f => f.DetailFieldType);
                    }
                }
            }
        }

        public static void LogSqlException(Exception ex, string? tableName = null, int? contextId = null, List<string>? suspectedColumns = null, IEnumerable<FieldCollection>? fieldCollection = null, Func<FieldCollection, string?>? getValue = null, Func<FieldCollection, string>? getXmlColumnName = null, Func<FieldCollection, string>? getDatabaseColumnName = null, Func<FieldCollection, string>? getXmlType = null, [System.Runtime.CompilerServices.CallerMemberName] string methodName = "")
        {
            suspectedColumns ??= new List<string>();
            if (fieldCollection != null)
            {
                string? suspectedValue = null;
                // Try to match quoted field names first
                var match = Regex.Match(ex.Message, @"'([^']*)'");
                if (match.Success)
                {
                    suspectedValue = match.Groups[1].Value.Trim();
                }
                else
                {
                    var colonMatch = Regex.Match(ex.Message, @"^([A-Za-z0-9_]+)\s*:");
                    if (colonMatch.Success)
                    {
                        suspectedValue = colonMatch.Groups[1].Value.Trim();
                    }
                }

                if (!string.IsNullOrEmpty(suspectedValue))
                {

                    var suspectedField = fieldCollection.FirstOrDefault(f =>
          string.Equals(f.DetailFieldName, suspectedValue, StringComparison.OrdinalIgnoreCase) ||
          string.Equals(f.HeaderFieldName, suspectedValue, StringComparison.OrdinalIgnoreCase) ||
          string.Equals(getDatabaseColumnName?.Invoke(f), suspectedValue, StringComparison.OrdinalIgnoreCase)
      );




                    if (suspectedField != null && getXmlColumnName != null && getDatabaseColumnName != null && getXmlType != null)
                    {
                        var fieldValue = getValue?.Invoke(suspectedField) ?? "";
                        suspectedColumns.Add(
                            $"Column : {getXmlColumnName(suspectedField)}\n" +
                            $"Database Column: {getDatabaseColumnName(suspectedField)}\n" +
                            $"Type   : {getXmlType(suspectedField)}\n" +
                            $"Value  : {fieldValue}"
                        );
                    }
                }
            }

            // Log the exception using Serilog
            Serilog.Log.Error(
                ex,
                "❌ Exception in {Method}" +
                (tableName != null ? " | TableName: {TableName}" : "") +
                " | ContextID: {ContextID} | Full Exception: {FullException} |\n SuspectedColumns: {SuspectedColumns}",
                methodName,
                tableName,
                contextId,
                ex.ToString(),
                suspectedColumns.Any() ? string.Join("\n---\n", suspectedColumns) : "None"
            );
        }

        private static Dictionary<string, Dictionary<string, object>> BuildDropdownLookups(DataTable dtTemp, HashSet<string> dropdownTypes, string strConnection)
        {
            string AppSchema = DatabaseSchema.app.ToString();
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
                    string sql = $"SELECT Id, [{sourceTextField}] AS Name FROM [{AppSchema}].[{sourceTable}]";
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
        //Helper: ProcessFields 
        private static (Dictionary<string, object?> RowData, List<string> Errors, List<string> ErrorColumns, string InsertFields, string InsertValues, string UpdateFields, string WhereClause) ProcessFields(IEnumerable<FieldCollection> fields, string entityName, string headerEntityName, int userId, DataTable detailConfigData, int RowIndex, int? headerId = null)
        {
            var rowData = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            var errors = new List<string>();
            var errorColumns = new List<string>();
            string insertFields = string.Empty;
            string insertValues = string.Empty;
            string updateFields = string.Empty;
            string whereClause = string.Empty;
            foreach (var field in fields)
            {
                string fieldName = field.DetailFieldName ?? field.HeaderFieldName;
                string rawValue = field.DetailFieldValue?.ToString().Trim() ?? field.HeaderFieldValue?.ToString().Trim();
                string escapedValue = rawValue?.Replace("'", "''");
                bool isEmpty = string.IsNullOrEmpty(rawValue);

                var parseResult = ParseFieldValue(
                    fileFieldName: fieldName,
                    fieldType: (field.DetailFieldType ?? field.HeaderFieldType)?.ToLower(),
                    rawString: rawValue,
                    fieldName: fieldName,
                    length: field.Length,
                    precision: field.Precision,
                    scale: field.Scale,
                    minValue: field.MinValue,
                    maxValue: field.MaxValue,
                    Mandatory: field.Mandatory
                );

                rowData[fieldName] = parseResult.Value ?? DBNull.Value;

                if (!parseResult.IsValid)
                {
                    errors.AddRange(parseResult.Errors);
                    errorColumns.AddRange(parseResult.ErrorColumns);

                    if (headerId.HasValue)
                    {
                        // Detail entity logging
                        LogSqlException(new Exception(string.Join("\n", parseResult.Errors)),
                            entityName,
                            userId,
                            parseResult.ErrorColumns,
                            fields,
                            f => Convert.ToString(f.DetailFieldValue),
                            f => f.ColumnName,
                            f => f.DetailFieldName,
                            f => f.DetailFieldType);
                    }
                    else
                    {
                        // Header entity logging
                        LogSqlException(new Exception(string.Join("\n", parseResult.Errors)),
                            entityName,
                            userId,
                            parseResult.ErrorColumns,
                            fields,
                            f => Convert.ToString(f.HeaderFieldValue),
                            f => f.ColumnName,
                            f => f.HeaderFieldName,
                            f => f.HeaderFieldType);
                    }
                }

                insertFields += $"{fieldName}, ";
                insertValues += isEmpty ? "null, " : $"'{escapedValue}', ";
                updateFields += isEmpty ? $"{fieldName} = null, " : $"{fieldName} = '{escapedValue}', ";

                if (field.IsIdentificationField)
                {
                    if (string.IsNullOrEmpty(whereClause))
                        whereClause = "WHERE 1=1";

                    if (isEmpty)
                        whereClause += $" AND ISNULL({fieldName},'') = ''";
                    else
                        whereClause += $" AND ISNULL({fieldName},'') = '{escapedValue}'";
                }



            }
            var obj = MapRowDataToModel(entityName, rowData);
            var validations = RunPerRecordValidation(entityName, obj);

            if (validations != null && validations.Count > 0)
            {
                foreach (var validation in validations)
                {

                    var matchField = fields.FirstOrDefault(f =>
    string.Equals(f.HeaderFieldName?.Trim(), validation.FieldName?.Trim(), StringComparison.OrdinalIgnoreCase) ||
    string.Equals(f.DetailFieldName?.Trim(), validation.FieldName?.Trim(), StringComparison.OrdinalIgnoreCase)
);

                    string FieldName = matchField?.DetailFieldName
                                           ?? matchField?.HeaderFieldName
                                           ?? validation.FieldName;

                    string fieldValue = matchField?.DetailFieldValue?.ToString()
                            ?? matchField?.HeaderFieldValue?.ToString()
                            ?? string.Empty;

                    string failMessage = validation.FailMessage ?? "";
                    if (failMessage.Contains(":"))
                    {
                        var parts = failMessage.Split(new[] { ':' }, 2);
                        failMessage = parts[1].Trim();
                    }
                    if (!string.IsNullOrEmpty(fieldValue))
                    {
                        failMessage = $"'{FieldName}' {failMessage}. Value: {fieldValue}";

                    }
                    errors.Add(failMessage);
                    errorColumns.Add(FieldName);
                    LogSqlException(new Exception(failMessage),
                        entityName,
                        userId,
                        new List<string> { FieldName },
                        fields,
                        f => headerId.HasValue ? Convert.ToString(f.DetailFieldValue) : Convert.ToString(f.HeaderFieldValue),
                        f => f.ColumnName,
                        f => headerId.HasValue ? f.DetailFieldName : f.HeaderFieldName,
                        f => headerId.HasValue ? f.DetailFieldType : f.HeaderFieldType);
                }
            }
            RowIndex++;
            if (headerId.HasValue)
            {
                insertFields += $"{headerEntityName}Id, ";
                insertValues += "@Id, ";
                updateFields += $"{headerEntityName}Id = @Id, ";
                whereClause += $" AND {headerEntityName}Id = @Id";
            }


            return (rowData, errors, errorColumns,
                    insertFields, insertValues, updateFields, whereClause);
        }
        private static FieldParseResult ParseFieldValue(string fileFieldName, string fieldType, string? rawString, string fieldName, int? length = 0, int? precision = 0, int? scale = 0, bool? minValue = null, bool? maxValue = null, bool? Mandatory = null)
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
                return result;
            }
            try
            {
                switch (FieldTypeId)
                {
                    // ======= STRING TYPES =======
                    case FieldTypeEnum.Nvarchar:
                    case FieldTypeEnum.Varchar:
                        if (length.HasValue && length.Value > 0 && rawString.Length > length.Value)
                        {
                            result.Errors.Add($"'{fileFieldName}' exceeds max length {length.Value}. Value: {rawString}");
                            result.ErrorColumns.Add(fileFieldName);
                            rawString = rawString.Substring(0, length.Value); // Trim the string to the max length
                            result.IsValid = false;
                        }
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
                        if (rawString.Equals("true", StringComparison.OrdinalIgnoreCase))
                            result.Value = 1;
                        else if (rawString.Equals("false", StringComparison.OrdinalIgnoreCase))
                            result.Value = 0;
                        else
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid BIT value: {rawString} (expected true/false)");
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
                    // ======= DROPDOWN & RADIOGROUP → treat as INT =======
                    case FieldTypeEnum.DropDown:
                    case FieldTypeEnum.Radiogroup:
                        if (int.TryParse(rawString, out var intVal))
                        {
                            result.Value = intVal;
                        }
                        else
                        {
                            result.Errors.Add($"'{fileFieldName}' invalid value for {fieldType}: {rawString} (expected integer)");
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
        private static void HandleRejectedFile(List<FieldCollection> fieldList, List<(int RowIndex, List<string> Errors, List<string> ErrorColumns)> failedRows, string fileName, string extension, string strConnection, DataTable dtHeaderData, object integrationID)
        {
            string fileFormat = extension.ToLower();

            (byte[] FileBytes, string FileName)? result = null;

            if (fileFormat == ".xml")
            {
                result = GenerateRejectedCsv(fieldList, failedRows, fileName, fileFormat);
            }
            else
            {
                Console.WriteLine("Invalid file format. Only XML files can be processed.");
                return;
            }
            IntegrationTask.SaveIntegrationTaskStatuswithFailure(
                strConnection,
                Convert.ToString(integrationID),
                DateTime.Now.Date,
                true,
                false,
                4
                , 0, 0, Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]), false
            );

            if (result.HasValue)
            {
                UploadRejectedFilePath(
                    Convert.ToString(dtHeaderData.Rows[0]["FtpHostName"]),
                    Convert.ToString(dtHeaderData.Rows[0]["FtpUserName"]),
                    Convert.ToString(dtHeaderData.Rows[0]["FtpPasswordOrKeyFile"]),
                    Convert.ToInt32(dtHeaderData.Rows[0]["LocationType"]),
                    result.Value.FileBytes,
                    result.Value.FileName
                );
            }
        }
        private static string BuildInsertUpdateSQLForHeader(string headerEntityName, string updateFields, string insertFields, string insertValues, string whereClause)
        {
            var sbSQL = new StringBuilder();
            string ConfigSchema = DatabaseSchema.config.ToString();
            string AppSchema = DatabaseSchema.app.ToString();
            if (!string.IsNullOrEmpty(whereClause?.Trim()))
            {
                sbSQL.AppendLine("DECLARE @ID INT");
                sbSQL.AppendLine($"IF EXISTS (SELECT 1 FROM [{AppSchema}].{headerEntityName.Trim()} {whereClause.Trim()})");
                // sbSQL.AppendLine("IF EXISTS(SELECT 1 FROM " + headerEntityName.Trim() + " " + whereClause.Trim() + ")");
                sbSQL.AppendLine("BEGIN");
                //sbSQL.AppendLine("    UPDATE " + headerEntityName.Trim() +
                //                 " SET " + updateFields.Trim().TrimEnd(',').Trim() + " " + whereClause.Trim());
                sbSQL.AppendLine($"    UPDATE [{AppSchema}].[{headerEntityName.Trim()}] " +
                                   $"SET {updateFields.Trim().TrimEnd(',')} {whereClause.Trim()}"
                );
                sbSQL.AppendLine("    -- Return the existing row’s ID");
                //sbSQL.AppendLine("    SELECT TOP 1 @ID = ID FROM " + headerEntityName.Trim() + " " + whereClause.Trim());
                sbSQL.AppendLine($"    SELECT TOP 1 @ID = ID FROM [{AppSchema}].[{headerEntityName.Trim()}] {whereClause.Trim()}");
                sbSQL.AppendLine("END");
                sbSQL.AppendLine("ELSE");
                sbSQL.AppendLine("BEGIN");
                //sbSQL.AppendLine("    INSERT INTO " + headerEntityName.Trim() +
                //                 " (" + insertFields.Trim().TrimEnd(',').Trim() + ") VALUES(" + insertValues.Trim().TrimEnd(',').Trim() + ")");
                sbSQL.AppendLine($"    INSERT INTO [{AppSchema}].[{headerEntityName.Trim()}] " + $"({insertFields.Trim().TrimEnd(',')}) " + $"VALUES ({insertValues.Trim().TrimEnd(',')})");

                sbSQL.AppendLine("    SET @ID = SCOPE_IDENTITY()");
                sbSQL.AppendLine("END");
                sbSQL.AppendLine("SELECT @ID");
            }
            else
            {
                //sbSQL.AppendLine("INSERT INTO " + headerEntityName.Trim() +
                //                 " (" + insertFields.Trim().TrimEnd(',').Trim() + ") VALUES(" + insertValues.Trim().TrimEnd(',').Trim() + ")");
                sbSQL.AppendLine($"INSERT INTO [{AppSchema}].[{headerEntityName.Trim()}] " + $"({insertFields.Trim().TrimEnd(',')}) " + $"VALUES ({insertValues.Trim().TrimEnd(',')})");

                sbSQL.AppendLine("SELECT SCOPE_IDENTITY();");
            }

            return sbSQL.ToString();
        }

        private static string BuildInsertUpdateSQLForDetail(string detailEntityName, string headerEntityName, string updateFields, string insertFields, string insertValues, string whereClause)
        {
            string AppSchema = DatabaseSchema.admin.ToString();
            var sbSQL = new StringBuilder();
            sbSQL.AppendLine($"IF EXISTS(SELECT TOP 1 ID FROM [{AppSchema}].{detailEntityName.Trim()} {whereClause.Trim()})");
            sbSQL.AppendLine("BEGIN");
            sbSQL.AppendLine($"    UPDATE [{AppSchema}].{detailEntityName.Trim()} SET {updateFields.Trim().TrimEnd(',').Trim()} {whereClause.Trim()}");
            sbSQL.AppendLine("END");
            sbSQL.AppendLine("ELSE");
            sbSQL.AppendLine("BEGIN");
            sbSQL.AppendLine($"    INSERT INTO [{AppSchema}].{detailEntityName.Trim()} ({insertFields.Trim().TrimEnd(',').Trim()}) VALUES({insertValues.Trim().TrimEnd(',').Trim()})");
            sbSQL.AppendLine("END");


            return sbSQL.ToString();
        }
        private static (byte[] FileBytes, string FileName) GenerateRejectedCsv(List<FieldCollection> fieldList, List<(int RowIndex, List<string> Errors, List<string> ErrorColumns)> failedRows, string strActualFileName, string fileFormat)
        {
            using var ms = new MemoryStream();
            using var writer = new StreamWriter(ms, Encoding.UTF8);
            var headerParts = new[]
            {
         "Input", "FieldName", "FieldType", "Value", "Errors"
    }.Select(EscapeCsvValue);
            writer.WriteLine(string.Join(",", headerParts));

            // 🔹 Process failed rows
            foreach (var (rowIndex, Errors, ErrorColumns) in failedRows)
            {
                if (rowIndex >= fieldList.Count())
                    continue;
                for (int i = 0; i < ErrorColumns.Count; i++)
                {
                    string errorColumn = ErrorColumns[i];
                    string errorMsg = Errors.ElementAtOrDefault(i) ?? "Unknown error";
                    // Find the field object directly
                    var field = fieldList.FirstOrDefault(f =>
                        string.Equals(f.HeaderFieldName, errorColumn, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(f.DetailFieldName, errorColumn, StringComparison.OrdinalIgnoreCase));

                    if (field == null) continue;
                    string FileFieldName = field.ColumnName;
                    string inputValue = field.DetailFieldValue?.ToString() ?? field.HeaderFieldValue?.ToString();
                    string fieldName = field.DetailFieldName ?? field.HeaderFieldName ?? errorColumn;
                    string fieldType = field.DetailFieldType ?? field.HeaderFieldType ?? "Unknown";



                    var values = new List<string>
        {
            EscapeCsvValue(FileFieldName),
            EscapeCsvValue(fieldName),
            EscapeCsvValue(fieldType),
             EscapeCsvValue(inputValue),
            EscapeCsvValue(errorMsg)
        };
                    writer.WriteLine(string.Join(",", values));
                }
            }
            writer.Flush();
            var resultBytes = ms.ToArray();

            string safeFileName = Regex.Replace(strActualFileName, @"[^\w\-]", "_");
            string fileName;

            // If fileFormat is "xml", force the file extension to .csv
            if (fileFormat.Equals(".xml", StringComparison.OrdinalIgnoreCase))
            {
                fileName = $"{safeFileName}_Rejected.csv";  // force CSV extension
            }
            else
            {
                // Otherwise, keep the original behavior with dynamic file extension
                fileName = $"{safeFileName}_Rejected.{fileFormat.ToLower()}";
            }
            return (resultBytes, fileName);
        }
        private static void UploadRejectedFilePath(string SFTPHostName, string SFTPUserName, string SFTPPassword, int ExportFolderLocationType, byte[] rejectedFileBytes, string rejectedFileName)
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
                // Define local directory path
                string localDirectory = "C:\\header\\RejectedFile";

                // Ensure the directory exists
                if (!System.IO.Directory.Exists(localDirectory))
                {
                    System.IO.Directory.CreateDirectory(localDirectory);
                    Console.WriteLine($"📁 Created directory: {localDirectory}");
                }

                // Define the full path to save the file
                string localPath = System.IO.Path.Combine(localDirectory, rejectedFileName);

                // Save the file
                try
                {
                    System.IO.File.WriteAllBytes(localPath, rejectedFileBytes);
                    Console.WriteLine($"✅ File saved locally: {localPath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error saving file locally: {ex.Message}");
                }
            }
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
        #endregion

        #region RestPushIntegration

        #region OAUTH 
        public static async Task<string> GetAuthorizeToken(string strGetURL, string strAccessTokenURL, string strClientId, string strScope, string strGrantType, string strClientSecret, string strClientAuthentication, string strTokenName)
        {
            // Initialization.  
            string returnedData = string.Empty;

            // Posting.  
            using (var client = new HttpClient())
            {
                // Setting Base address.  
                //client.BaseAddress = new Uri("https://apis-sandbox.intel.com/v1/auth/token");
                client.BaseAddress = new Uri(strAccessTokenURL);

                // Setting content type. 
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                var byteArray = Encoding.ASCII.GetBytes("grant_type:client_credentials");
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                // Initialization.  
                HttpResponseMessage response = new HttpResponseMessage();

                List<KeyValuePair<string, string>> allIputParams = new List<KeyValuePair<string, string>>()
                {
                     new KeyValuePair<string, string>("client_id", strClientId),
                                new KeyValuePair<string, string>("scope", strScope),
                                new KeyValuePair<string, string>("grant_type", strGrantType),
                                new KeyValuePair<string, string>("client_secret", strClientSecret),
                                new KeyValuePair<string, string>("client_authentication", strClientAuthentication),
                                new KeyValuePair<string, string>("token_name", strTokenName)

                };

                // Convert Request Params to Key Value Pair.  

                // URL Request parameters.  
                HttpContent requestParams = new FormUrlEncodedContent(allIputParams);
                //requestParams.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                // HTTP POST  
                //response = await client.PostAsync("https://localhost:7093/CallOtherPostApi", requestParams).ConfigureAwait(false);
                //response = await client.PostAsync(strAccessTokenURL, requestParams).ConfigureAwait(false);
                var responseTask = client.PostAsync(strAccessTokenURL, requestParams);
                response = responseTask.ConfigureAwait(false).GetAwaiter().GetResult();


                // Verification  
                if (response.IsSuccessStatusCode)
                {
                    // Reading Response.                      
                    returnedData = response.Content.ReadAsStringAsync().Result;
                    //responseObj = GetInfo(returnedData, strGetURL).Result;
                }
                else
                {
                    //var loginError = JsonConvert.DeserializeObject<LoginResponse>(response.Content.ReadAsStringAsync().Result);
                    //throw (new LoginException(loginError.ResponseStatus.Message + " Please check the username or password."));
                }
            }

            return returnedData;
        }
        #endregion

        public static DataTable GetRESTPushIntegrationFrameworkParameterData(string connectionString, int headerID)
        {
            DataTable dt = new DataTable();
            string AdminScheema = DatabaseSchema.admin.ToString();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.Text;

                        // Query your table (modify table/column names if needed)
                        cmd.CommandText = $@"
                    SELECT *
                    FROM [{AdminScheema}].RESTPushIntegrationRequestParameters
                    WHERE HeaderID = @HeaderID
                ";

                        cmd.Parameters.AddWithValue("@HeaderID", headerID);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exception (log or rethrow)
                throw new Exception("Error retrieving REST Push Integration Framework Parameter Data", ex);
            }

            return dt;
        }
        public static string BuildFinalAPIUrl(string baseUrl, DataTable dtParams)
        {
            baseUrl = baseUrl.TrimEnd('/');

            List<string> pathSegments = new List<string>();
            List<string> queryParams = new List<string>();

            foreach (DataRow row in dtParams.Rows)
            {
                string type = Convert.ToString(row["ParameterType"]).Trim();
                string name = Convert.ToString(row["ParameterName"]).Trim();
                string value = Convert.ToString(row["ParameterValue"]).Trim();

                if (string.IsNullOrEmpty(name)) continue;

                if (type.Equals("url", StringComparison.OrdinalIgnoreCase))
                {
                    pathSegments.Add(Uri.EscapeDataString(value));
                }
                if (type.Equals("Query", StringComparison.OrdinalIgnoreCase))
                {
                    queryParams.Add($"{name}={Uri.EscapeDataString(value)}");
                }
            }

            string finalUrl = baseUrl;

            if (pathSegments.Count > 0)
                finalUrl += "/" + string.Join("/", pathSegments);

            if (queryParams.Count > 0)
                finalUrl += "?" + string.Join("&", queryParams);

            return finalUrl;
        }

        private static void ProcessRESTPushIntegration(CommonIntegrationData objCommonIntegrationData)
        {
            var errors = new List<ErrorLog>();
            DataTable dtHeaderData = IntegrationTask.GetRESTPushIntegrationFrameworkHeaderData(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID);
            DataTable dtParameters = GetRESTPushIntegrationFrameworkParameterData(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID);
            Dictionary<string, string> headerParameters = dtParameters
                .AsEnumerable()
                .Where(row => row.Field<string>("ParameterType")
                                 ?.Equals("header", StringComparison.OrdinalIgnoreCase) == true)
                .ToDictionary(
                    row => row.Field<string>("ParameterName"),
                    row => row.Field<object>("ParameterValue")?.ToString() ?? string.Empty
                );
            string APIURL = Convert.ToString(dtHeaderData.Rows[0]["APIURL"]).Trim();
            string FINALURL;
            if (dtParameters != null)
            {
                FINALURL = BuildFinalAPIUrl(APIURL, dtParameters);
            }
            else
            {
                FINALURL = APIURL;
            }

            int intUserID = GetUserID(objCommonIntegrationData.strConnection);
            if (dtHeaderData != null && dtHeaderData.Rows.Count > 0)
            {
                try
                {
                    int intAuthenticationType = Convert.ToInt16(dtHeaderData.Rows[0]["AuthenticationType"]);
                    object requestbody = dtHeaderData.Rows[0]["RequestJsonTemplate"];
                    string strAuthenticationTypeName = string.Empty;
                    if (intAuthenticationType == Convert.ToInt16(AuthenticationType.NoAuth))
                    {
                        strAuthenticationTypeName = "NoAuth";
                    }
                    if (intAuthenticationType == Convert.ToInt16(AuthenticationType.APIKey))
                    {
                        strAuthenticationTypeName = "APIKey";
                    }
                    else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.UserNamePassword))
                    {
                        strAuthenticationTypeName = "UserNamePassword";
                    }
                    else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.OAUTH))
                    {
                        strAuthenticationTypeName = "OAUTH";
                    }

                    if (!string.IsNullOrEmpty(objCommonIntegrationData.strCustomerID))
                    {
                        Console.WriteLine("Process REST Push Integration (For CustomerID : " + objCommonIntegrationData.strCustomerID + ") : " + Convert.ToString(dtHeaderData.Rows[0]["Name"]).Trim() + " AuthenticationType: " + strAuthenticationTypeName);
                    }
                    else
                    {
                        Console.WriteLine("Process REST Push Integration : " + Convert.ToString(dtHeaderData.Rows[0]["" +
                            "Name"]) + " AuthenticationType: " + strAuthenticationTypeName);
                    }

                    DataTable dtDetail = IntegrationTask.GetRESTPushIntegrationFrameworkDetailData(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, Convert.ToString(dtHeaderData.Rows[0]["EntityName"]).Trim());
                    if (dtDetail != null && dtDetail.Rows.Count > 0)
                    {
                        int taskStatusId = IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(dtHeaderData.Rows[0]["ID"]), DateTime.Now.Date, false, false, 3, 0, 0, Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]), false);

                        bool IsExist = (taskStatusId > 0);

                        IsExist = false;
                        if (!IsExist)
                        {
                            try
                            {
                                IDictionary<string, Object> dynamicObject = new Dictionary<string, Object>();
                                string strAPIURL = FINALURL;
                                //string RestPushResponse = Convert.ToString(dtHeaderData.Rows[0]["RestPullResponse"]).Trim();

                                if (intAuthenticationType == Convert.ToInt16(AuthenticationType.APIKey) || Convert.ToInt16(dtHeaderData.Rows[0]["AuthenticationType"]) == Convert.ToInt16(AuthenticationType.UserNamePassword) || intAuthenticationType == Convert.ToInt16(AuthenticationType.BasicAuth) || intAuthenticationType == Convert.ToInt16(AuthenticationType.NoAuth))
                                {
                                    string strAPIKeyName = Convert.ToString(dtHeaderData.Rows[0]["APIKeyName"]).Trim();
                                    string strAPIKeyValue = Convert.ToString(dtHeaderData.Rows[0]["APIKeyValue"]).Trim();
                                    string KeyNameOfUserName = Convert.ToString(dtHeaderData.Rows[0]["KeyNameOfUserName"]).Trim();
                                    string KeyValueOfUserName = Convert.ToString(dtHeaderData.Rows[0]["KeyValueOfUserName"]).Trim();
                                    string KeyNameOfPassword = Convert.ToString(dtHeaderData.Rows[0]["KeyNameOfPassword"]).Trim();
                                    string KeyValueOfPassword = Convert.ToString(dtHeaderData.Rows[0]["KeyValueOfPassword"]).Trim();
                                    string BasicAuthUsername = Convert.ToString(dtHeaderData.Rows[0]["BasicAuthUsername"]).Trim();
                                    string BasicAuthPassword = Convert.ToString(dtHeaderData.Rows[0]["BasicAuthPassword"]).Trim();
                                    string strLoginAPIURL = Convert.ToString(dtHeaderData.Rows[0]["LoginAPIURL"]).Trim();

                                    if (intAuthenticationType == Convert.ToInt16(AuthenticationType.APIKey))
                                    {
                                        //dynamicObject.Add(strAPIKeyName, strAPIKeyValue);
                                        //if (!strAPIURL.Contains("?format=json"))
                                        //{
                                        //    strAPIURL = strAPIURL + "?format=json";
                                        //}
                                        SaveRESTPushIntegrationData(requestbody, objCommonIntegrationData.strConnection, strAPIKeyName, strAPIKeyValue, strAPIURL, Convert.ToString(dtHeaderData.Rows[0]["EntityName"]), null, Convert.ToString(dtHeaderData.Rows[0]["FilterQuery"]), dtDetail, headerParameters, AuthenticationType.APIKey);
                                    }
                                    //NO Auth

                                    else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.NoAuth))
                                    {
                                        SaveRESTPushIntegrationData(requestbody, objCommonIntegrationData.strConnection, strAPIKeyName, strAPIKeyValue, strAPIURL, Convert.ToString(dtHeaderData.Rows[0]["EntityName"]), null, Convert.ToString(dtHeaderData.Rows[0]["FilterQuery"]), dtDetail, headerParameters, AuthenticationType.NoAuth);
                                    }
                                    else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.UserNamePassword))
                                    {
                                        //string strDecryptedADPassword = string.Empty;
                                        //if (!string.IsNullOrEmpty(KeyValueOfPassword.Trim()))
                                        //{
                                        //    //    strDecryptedADPassword = Decrypt(objCommonIntegrationData.strConnection, KeyValueOfPassword, "15582558");
                                        //    //    //strDecryptedADPassword = "Ravina@12345";
                                        //}
                                        string KeyValueOfPwd = Convert.ToString(dtHeaderData.Rows[0]["KeyValueOfPassword"]).Trim();
                                        dynamicObject.Add(KeyNameOfUserName, KeyValueOfUserName);
                                        dynamicObject.Add(KeyNameOfPassword, KeyValueOfPwd);

                                        //dynamicObject.Add(KeyNameOfPassword, "1234");
                                        //   strLoginAPIURL = strLoginAPIURL + "?format=json";


                                        object objLoginAPI = RestPushAPI<object>(strLoginAPIURL, dynamicObject, AuthenticationType.UserNamePassword, false, null);
                                        //dynamicObject = new Dictionary<string, Object>();
                                        if (objLoginAPI != DBNull.Value)
                                        {
                                            dynamic objLogindata = Newtonsoft.Json.Linq.JObject.Parse(objLoginAPI.ToString());
                                            string authorization = objLogindata[Convert.ToString(dtHeaderData.Rows[0]["TokenKeyNameAfterLogin"])];
                                            strAPIKeyName = Convert.ToString(dtHeaderData.Rows[0]["TokenKeyNameAfterLogin"]);
                                            //dynamicObject.Add(strAPIKeyName, authorization);

                                            ///new code
                                            //strAPIKeyName = Convert.ToString(dtHeaderData.Rows[0]["TokenKeyNameAfterLogin"]);
                                            //if (!strAPIURL.Contains("?format=json"))
                                            //{
                                            //    strAPIURL = strAPIURL + "?format=json";
                                            //}
                                            SaveRESTPushIntegrationData(requestbody, objCommonIntegrationData.strConnection, strAPIKeyName, authorization, strAPIURL, Convert.ToString(dtHeaderData.Rows[0]["EntityName"]), Convert.ToString(dtHeaderData.Rows[0]["DynamicQuery"]), Convert.ToString(dtHeaderData.Rows[0]["FilterQuery"]), dtDetail, headerParameters, AuthenticationType.UserNamePassword);
                                        }
                                    }
                                    else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.BasicAuth))
                                    {
                                        using (var client = new HttpClient())
                                        {
                                            client.Timeout = TimeSpan.FromMinutes(5);
                                            client.DefaultRequestHeaders.Accept.Clear();
                                            client.DefaultRequestHeaders.Accept.Add(
                                                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json")
                                            );

                                            string credentials = $"{BasicAuthUsername}:{BasicAuthPassword}";
                                            string base64Credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(credentials));
                                            string authHeaderKey = "Authorization";
                                            string authHeaderValue = $"Basic {base64Credentials}";
                                            // ✅ Save token or API key for reuse
                                            SaveRESTPushIntegrationData(
                                                requestbody,
                                                objCommonIntegrationData.strConnection,
                                                authHeaderKey,
                                                authHeaderValue,
                                                strAPIURL,
                                                Convert.ToString(dtHeaderData.Rows[0]["EntityName"]),
                                                null,
                                                Convert.ToString(dtHeaderData.Rows[0]["FilterQuery"]),
                                                dtDetail,
                                                 headerParameters,
                                                AuthenticationType.BasicAuth
                                            );
                                        }
                                    }
                                }
                                //OaUTH
                                else if (intAuthenticationType == Convert.ToInt16(AuthenticationType.OAUTH))
                                {
                                    string strAccessTokenURL = Convert.ToString(dtHeaderData.Rows[0]["AccessTokenURL"]).Trim();
                                    string strClientId = Convert.ToString(dtHeaderData.Rows[0]["ClientID"]).Trim();
                                    string strScope = Convert.ToString(dtHeaderData.Rows[0]["Scope"]).Trim();
                                    string strGrantType = Convert.ToString(dtHeaderData.Rows[0]["GrantType"]).Trim();
                                    string strClientSecret = Convert.ToString(dtHeaderData.Rows[0]["ClientSecret"]).Trim();
                                    string strClientAuthentication = Convert.ToString(dtHeaderData.Rows[0]["ClientAuthentication"]).Trim();
                                    string strTokenName = Convert.ToString(dtHeaderData.Rows[0]["TokenNameOAuth"]).Trim();

                                    object oAuthInfo = GetAuthorizeToken(strAPIURL, strAccessTokenURL, strClientId, strScope, strGrantType, strClientSecret, strClientAuthentication, strTokenName).Result;
                                    string jsonString = oAuthInfo.ToString();
                                    JObject jsonObject = JObject.Parse(jsonString);

                                    // Now safely extract
                                    var accessTokenProp = jsonObject.Property("access_token");
                                    string key = accessTokenProp.Name;
                                    string value = accessTokenProp.Value.ToString();
                                    //if (oAuthInfo != DBNull.Value)
                                    //{
                                    //    dynamic inputJson = Newtonsoft.Json.JsonConvert.DeserializeObject(oAuthInfo.ToString());
                                    //}
                                    SaveRESTPushIntegrationData(requestbody, objCommonIntegrationData.strConnection, key, value, strAPIURL, Convert.ToString(dtHeaderData.Rows[0]["EntityName"]), null, Convert.ToString(dtHeaderData.Rows[0]["FilterQuery"]), dtDetail, headerParameters, AuthenticationType.OAUTH);
                                }

                                IntegrationTask.SaveLastRunDateTime(objCommonIntegrationData.strConnection, IntegrationType.RestPush, Convert.ToString(dtHeaderData.Rows[0]["ID"]));

                                IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(dtHeaderData.Rows[0]["ID"]), DateTime.Now.Date, true, false, 3, 0, 0, Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]), false);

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
                                //IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, strerrorMsg.ToString(), "Error occured while pushing data into table");
                                ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());

                                string GetFullExceptionMessage(Exception exception)
                                {

                                    if (exception == null) return string.Empty;
                                    return exception.Message + (exception.InnerException != null ? " --> " + GetFullExceptionMessage(exception.InnerException) : "");
                                }

                                Serilog.Log.Error(ex, "Exception in {Method} | RequestId: {RequestId} | Full Exception: {FullException}",
                                    MethodBase.GetCurrentMethod()?.Name ?? "UnknownMethod",

                                    GetFullExceptionMessage(ex));
                                Console.WriteLine($"Error occurred: {ex.Message}");
                                Console.WriteLine(ex.StackTrace);

                                IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(dtHeaderData.Rows[0]["ID"]), DateTime.Now.Date, true, true, 3, 0, 0, Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]), false);
                                throw;
                            }

                            //IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(dtHeaderData.Rows[0]["ID"]), DateTime.Now.Date, objCommonIntegrationData.strCustomerID, true, false, "REST Push Integration");
                            //ErrorLog.CreateCsvLogFile(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, Convert.ToString(dtHeaderData.Rows[0]["Name"]), IntegrationType.RestPost, Convert.ToInt32(objCommonIntegrationData.strCustomerID), intUserID, errors);
                        }

                        if (!string.IsNullOrEmpty(objCommonIntegrationData.strCustomerID))
                        {
                            Console.WriteLine("Process End REST Push Integration (For CustomerID : " + objCommonIntegrationData.strCustomerID + ") : " + Convert.ToString(dtHeaderData.Rows[0]["Name"]) + " AuthenticationType: " + strAuthenticationTypeName);
                        }
                        else
                        {
                            Console.WriteLine("Process End REST Push Integration : " + Convert.ToString(dtHeaderData.Rows[0]["Name"]) + " AuthenticationType: " + strAuthenticationTypeName);
                        }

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

                    int taskStatusId = IntegrationTask.SaveIntegrationTaskStatuswithFailure(objCommonIntegrationData.strConnection, Convert.ToString(dtHeaderData.Rows[0]["ID"]), DateTime.Now.Date, true, true, 3, 0, 0, Convert.ToBoolean(dtHeaderData.Rows[0]["TaskEnabled"]), false);

                    IntegrationTask.InsertIntegrationLog(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, strerrorMsg.ToString(), "Error occured while saving data into table", taskStatusId);

                    //ErrorLog.ErrorCollation(errors, string.Empty, string.Empty, strerrorMsg.ToString());
                    //ErrorLog.CreateCsvLogFile(objCommonIntegrationData.strConnection, objCommonIntegrationData.IntegrationFrameworkHeaderID, Convert.ToString(dtHeaderData.Rows[0]["Name"]), IntegrationType.RestPost, Convert.ToInt32(objCommonIntegrationData.strCustomerID), intUserID, errors);

                    string GetFullExceptionMessage(Exception exception)
                    {
                        if (exception == null) return string.Empty;
                        return exception.Message + (exception.InnerException != null ? " --> " + GetFullExceptionMessage(exception.InnerException) : "");
                    }
                    Serilog.Log.Error(ex, "Exception in {Method} | RequestId: {RequestId} | Full Exception: {FullException}",
                        MethodBase.GetCurrentMethod()?.Name ?? "UnknownMethod",
                        GetFullExceptionMessage(ex));
                    Console.WriteLine($"Error occurred: {ex.Message}");
                    Console.WriteLine(ex.StackTrace);
                }
            }
        }

        private static void SaveRESTPushIntegrationData(object requestbody, string strConnection, string strAPIKeyName, string strAPIKeyValue, string strAPIURL, string strtablename, string headerquery, string strFilterQuery, DataTable dtDetailFields, Dictionary<string, string> dtheaderparameters, AuthenticationType objAuthenticationType)
        {
            try
            {
                // ================= BASIC VALIDATIONS =================
                if (string.IsNullOrWhiteSpace(strConnection))
                    throw new Exception("Connection string is missing");

                if (string.IsNullOrWhiteSpace(strAPIURL))
                    throw new Exception("API URL is missing");

                if (dtDetailFields == null || dtDetailFields.Rows.Count == 0)
                    throw new Exception("dtDetailFields is null or empty");

                dtheaderparameters ??= new Dictionary<string, string>();

                // ================= LOAD HEADER + DETAIL META =================
                var (dtHeader, detailMeta) =
                    GeteQuipTableAndDetailData(
                        strConnection,
                        strtablename,
                        dtDetailFields,
                        strFilterQuery,
                        headerquery);

                if (dtHeader == null || dtHeader.Rows.Count == 0)
                    return;

                detailMeta ??= new Dictionary<string, (string DetailQuery, DataTable BulkData)>();

                bool sendAllAtOnce =
                    requestbody != null &&
                    requestbody.ToString().StartsWith("[", StringComparison.Ordinal);

                var allDynamicObjects = new List<Dictionary<string, object>>();

                using (SqlConnection connection = new SqlConnection(strConnection))
                {
                    connection.Open();

                    foreach (DataRow headerRow in dtHeader.Rows)
                    {
                        var dynamicObject = new Dictionary<string, object>();

                        if (!string.IsNullOrWhiteSpace(strAPIKeyName))
                            dynamicObject[strAPIKeyName] = strAPIKeyValue;

                        // ================= HEADER FIELDS =================
                        foreach (DataRow dr in dtDetailFields.Rows)
                        {
                            if (!string.IsNullOrEmpty(Convert.ToString(dr["DetailEntity"])) ||
                                !string.IsNullOrEmpty(Convert.ToString(dr["DynamicQuery"])))
                                continue;

                            string reqParam = Convert.ToString(dr["RequestParam"])?.Trim();
                            if (string.IsNullOrEmpty(reqParam))
                                continue;

                            string fieldName = string.IsNullOrEmpty(headerquery)
                                ? Convert.ToString(dr["TableFieldName"])?.Trim()
                                : Convert.ToString(dr["QueryFieldName"])?.Trim();

                            if (string.IsNullOrEmpty(fieldName) || !dtHeader.Columns.Contains(fieldName))
                                continue;

                            string fieldType = Convert.ToString(dr["FieldType"])?.Trim()?.ToLower();
                            object rawValue = headerRow[fieldName];

                            dynamicObject[reqParam] =
                                string.IsNullOrEmpty(headerquery)
                                    ? ParseValue(rawValue, fieldType)
                                    : rawValue;
                        }

                        // ================= DETAIL OBJECTS =================
                        foreach (var meta in detailMeta)
                        {
                            string detailObjectName = meta.Key;
                            var info = meta.Value;

                            DataTable dtDetail = null;
                            bool hasParams = info.DetailQuery?.Contains("@") == true;

                            if (hasParams)
                            {
                                using (SqlCommand cmd = new SqlCommand(info.DetailQuery, connection))
                                {
                                    foreach (DataColumn col in dtHeader.Columns)
                                    {
                                        string param = "@" + col.ColumnName;
                                        if (info.DetailQuery.IndexOf(param, StringComparison.OrdinalIgnoreCase) >= 0)
                                        {
                                            cmd.Parameters.AddWithValue(
                                                param,
                                                headerRow[col] ?? DBNull.Value);
                                        }
                                    }

                                    using (SqlDataAdapter ad = new SqlDataAdapter(cmd))
                                    {
                                        dtDetail = new DataTable();
                                        ad.Fill(dtDetail);
                                    }
                                }
                            }
                            else
                            {
                                dtDetail = info.BulkData;
                            }

                            if (dtDetail == null || dtDetail.Rows.Count == 0)
                                continue;

                            string headerIdCol = $"{strtablename}Id";
                            if (dtDetail.Columns.Contains(headerIdCol) &&
                                dtHeader.Columns.Contains(headerIdCol))
                            {
                                var filteredRows = dtDetail.AsEnumerable()
                                    .Where(r =>
                                        r[headerIdCol] != DBNull.Value &&
                                        headerRow[headerIdCol] != DBNull.Value &&
                                        Convert.ToInt32(r[headerIdCol]) ==
                                        Convert.ToInt32(headerRow[headerIdCol]));

                                if (!filteredRows.Any())
                                    continue;

                                dtDetail = filteredRows.CopyToDataTable();
                            }

                            var fieldMap = dtDetailFields.AsEnumerable()
                                .Where(r =>
                                    Convert.ToString(r["DetailObjectName"])?.Trim() == detailObjectName)
                                .Select(r => new
                                {
                                    RequestParam = Convert.ToString(r["RequestParam"])?.Trim(),
                                    FieldName = string.IsNullOrEmpty(headerquery)
                                        ? Convert.ToString(r["DetailFieldName"])?.Trim()
                                        : Convert.ToString(r["DetailQueryFieldName"])?.Trim(),
                                    FieldType = Convert.ToString(r["DetailFieldType"])?.Trim()?.ToLower()
                                })
                                .Where(x =>
                                    !string.IsNullOrEmpty(x.RequestParam) &&
                                    !string.IsNullOrEmpty(x.FieldName))
                                .ToList();

                            if (!fieldMap.Any())
                                continue;

                            var detailList = new List<Dictionary<string, object>>();

                            foreach (DataRow dr in dtDetail.Rows)
                            {
                                var detailObj = new Dictionary<string, object>();

                                foreach (var f in fieldMap)
                                {
                                    if (!dtDetail.Columns.Contains(f.FieldName))
                                        continue;

                                    object raw = dr[f.FieldName];
                                    detailObj[f.RequestParam] =
                                        string.IsNullOrEmpty(headerquery)
                                            ? ParseValue(raw, f.FieldType)
                                            : raw;
                                }

                                if (detailObj.Count > 0)
                                    detailList.Add(detailObj);
                            }

                            if (detailList.Count > 0)
                                dynamicObject[detailObjectName] = detailList;
                        }

                        // ================= API CALL =================
                        if (sendAllAtOnce)
                        {
                            allDynamicObjects.Add(dynamicObject);
                        }
                        else
                        {
                            bool isPostAnyData =
                                strAPIURL.Contains("PostAnyData", StringComparison.OrdinalIgnoreCase);

                            RestPushAPI<object>(
                                strAPIURL,
                                dynamicObject,
                                objAuthenticationType,
                                isPostAnyData,
                                dtheaderparameters);
                        }
                    }
                }

                // ================= BULK API CALL =================
                if (sendAllAtOnce && allDynamicObjects.Count > 0)
                {
                    bool isPostAnyData =
                        strAPIURL.Contains("PostAnyData", StringComparison.OrdinalIgnoreCase);

                    RestPushAPI<object>(
                        strAPIURL,
                        new Dictionary<string, object>
                        {
                    { "DataArray", allDynamicObjects }
                        },
                        objAuthenticationType,
                        isPostAnyData,
                        dtheaderparameters);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error in SaveRESTPushIntegrationData", ex);
            }
        }

        private static object ParseValue(object rawValue, string fieldType)
        {
            if (rawValue == null || rawValue == DBNull.Value)
                return null;

            try
            {
                return fieldType switch
                {
                    "int" or "int32" => Convert.ToInt32(rawValue),
                    "long" or "int64" => Convert.ToInt64(rawValue),
                    "decimal" => Convert.ToDecimal(rawValue),
                    "double" => Convert.ToDouble(rawValue),
                    "float" => Convert.ToSingle(rawValue),
                    "bit" or "boolean" => Convert.ToBoolean(rawValue),
                    "datetime" => Convert.ToDateTime(rawValue),
                    // only date
                    "date" => DateOnly.FromDateTime(Convert.ToDateTime(rawValue)),
                    "image" or "sing" => (byte[])rawValue,
                    _ => Convert.ToString(rawValue)?.Trim()
                };
            }
            catch
            {
                return Convert.ToString(rawValue)?.Trim();
            }
        }

        private static (DataTable HeaderData, Dictionary<string, (string DetailQuery, DataTable BulkData)>) GeteQuipTableAndDetailData(string strConnection, string strHeaderTableName, DataTable dtDetailFields, string strFilterQuery, string headerquery)
        {
            DataTable dtHeader = new DataTable();
            var detailData = new Dictionary<string, (string, DataTable)>();
            string AppSchema = DatabaseSchema.app.ToString();

            using (SqlConnection connection = new SqlConnection(strConnection))
            {
                connection.Open();

                string headerSql = !string.IsNullOrEmpty(headerquery)
                    ? headerquery
                    : $"SELECT * FROM [{AppSchema}].{strHeaderTableName}";


                if (!string.IsNullOrEmpty(strFilterQuery))
                {
                    headerSql += headerSql.ToLower().Contains("where")
                        ? $" {strFilterQuery}"
                        : $" WHERE {strFilterQuery}";
                }

                new SqlDataAdapter(headerSql, connection).Fill(dtHeader);

                var groups = dtDetailFields.AsEnumerable()
                    .Where(r => !string.IsNullOrWhiteSpace(r.Field<string>("DetailObjectName")))
                    .GroupBy(r => r.Field<string>("DetailObjectName").Trim());

                foreach (var g in groups)
                {

                    string objectName = g.Key;

                    string dynamicQuery = g.Select(r => r.Field<string>("DynamicQuery"))
                                            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))?.Trim();

                    string detailTable = g.Select(r => r.Field<string>("DetailEntity"))
                                          .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))?.Trim();

                    List<string> fields = g.Select(r => r.Field<string>("DetailFieldName"))
                                           .Where(x => !string.IsNullOrWhiteSpace(x))
                                           .Select(x => x.Trim())
                                           .ToList();

                    DataTable bulk = new DataTable();

                    // 🔹 CASE 1: DynamicQuery WITHOUT parameters → bulk load
                    if (!string.IsNullOrEmpty(dynamicQuery) && !dynamicQuery.Contains("@"))
                    {
                        new SqlDataAdapter(dynamicQuery, connection).Fill(bulk);
                    }
                    // 🔹 CASE 2: TABLE LEVEL (no DynamicQuery)
                    else if (string.IsNullOrEmpty(dynamicQuery))
                    {
                        if (!string.IsNullOrEmpty(detailTable) && fields.Count > 0)
                        {
                            string fieldList = string.Join(", ", fields);
                            string headerIdCol = $"{strHeaderTableName}Id";

                            string tableQuery =
                                $"SELECT {fieldList}, {headerIdCol} FROM [{AppSchema}].{detailTable}";

                            new SqlDataAdapter(tableQuery, connection).Fill(bulk);
                        }
                    }
                    // 🔹 CASE 3: DynamicQuery WITH parameters → DO NOTHING (per header execution)

                    detailData[objectName] = (dynamicQuery, bulk);
                }

            }

            return (dtHeader, detailData);
        }

        private static T RestPushAPI<T>(string requestUrl, IDictionary<string, Object> dynamicObject, AuthenticationType objAuthenticationType, bool isPostAnyData, Dictionary<string, string> dtheaderparameters)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromMinutes(5);

                    // ✅ Common headers
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(
                        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json")
                    );

                    string token = null;
                    string apiAuthValue = null;

                    if (dynamicObject != null)
                    {
                        // ✅ Case 1: Handle token for UserNamePassword typeb 
                        if (objAuthenticationType == AuthenticationType.UserNamePassword)
                        {
                            if (dynamicObject.ContainsKey("DataArray") && dynamicObject["DataArray"] is IEnumerable<object> dataList)
                            {
                                foreach (var item in dataList.OfType<IDictionary<string, object>>())
                                {
                                    if (item.ContainsKey("token"))
                                    {
                                        token = Convert.ToString(item["token"]);
                                        item.Remove("token"); // remove token from the item
                                    }
                                }
                            }
                            var tokenKey = dynamicObject.Keys
                                .FirstOrDefault(k => string.Equals(k, "token", StringComparison.OrdinalIgnoreCase));

                            if (tokenKey != null)
                            {
                                token = Convert.ToString(dynamicObject[tokenKey]);
                                dynamicObject.Remove(tokenKey); // remove from body
                            }
                        }

                        //  Case 2: Handle Authorization for APIKey type
                        if (objAuthenticationType == AuthenticationType.APIKey || objAuthenticationType == AuthenticationType.BasicAuth)
                        {
                            if (dynamicObject.ContainsKey("DataArray") && dynamicObject["DataArray"] is IEnumerable<object> dataList)
                            {
                                foreach (var item in dataList.OfType<IDictionary<string, object>>())
                                {
                                    if (item.ContainsKey("Authorization"))
                                    {
                                        apiAuthValue = Convert.ToString(item["Authorization"]);
                                        item.Remove("Authorization"); // remove token from the item
                                    }
                                }
                            }
                            var authKey = dynamicObject.Keys
                                .FirstOrDefault(k => string.Equals(k, "Authorization", StringComparison.OrdinalIgnoreCase));

                            if (authKey != null)
                            {
                                apiAuthValue = Convert.ToString(dynamicObject[authKey]);
                                dynamicObject.Remove(authKey); // remove from body
                            }
                        }
                        if (objAuthenticationType == AuthenticationType.OAUTH)
                        {
                            if (dynamicObject.ContainsKey("DataArray") && dynamicObject["DataArray"] is IEnumerable<object> dataList)
                            {
                                foreach (var item in dataList.OfType<IDictionary<string, object>>())
                                {
                                    if (item.ContainsKey("access_token"))
                                    {
                                        token = Convert.ToString(item["access_token"]);
                                        item.Remove("access_token"); // remove token from the item
                                    }
                                }
                            }
                            var accessTokenKey = dynamicObject.Keys
                                .FirstOrDefault(k => string.Equals(k, "access_token", StringComparison.OrdinalIgnoreCase));

                            if (accessTokenKey != null)
                            {
                                token = Convert.ToString(dynamicObject[accessTokenKey]);
                                dynamicObject.Remove(accessTokenKey); // remove from body
                            }
                        }
                    }

                    // ✅ Add appropriate header
                    if ((objAuthenticationType == AuthenticationType.UserNamePassword ||
                       objAuthenticationType == AuthenticationType.OAUTH) &&
                      !string.IsNullOrWhiteSpace(token))
                    {
                        // token might already contain "Bearer ..." or just the token
                        if (token.Contains(" "))
                        {
                            var parts = token.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length == 2)
                            {
                                client.DefaultRequestHeaders.Authorization =
                                    new System.Net.Http.Headers.AuthenticationHeaderValue(parts[0], parts[1]);
                            }
                            else
                            {
                                client.DefaultRequestHeaders.Authorization =
                                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                            }
                        }
                        else
                        {
                            client.DefaultRequestHeaders.Authorization =
                                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                        }
                    }
                    else if (objAuthenticationType == AuthenticationType.APIKey && !string.IsNullOrWhiteSpace(apiAuthValue))
                    {
                        // For API key, the header key is Authorization (not x-api-key)
                        if (apiAuthValue.Contains(" "))
                        {
                            var parts = apiAuthValue.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length == 2)
                            {
                                client.DefaultRequestHeaders.Authorization =
                                    new System.Net.Http.Headers.AuthenticationHeaderValue(parts[0], parts[1]);
                            }
                            else
                            {
                                client.DefaultRequestHeaders.Authorization =
                                    new System.Net.Http.Headers.AuthenticationHeaderValue("ApiKey", apiAuthValue);
                            }
                        }
                        else
                        {
                            client.DefaultRequestHeaders.Authorization =
                                new System.Net.Http.Headers.AuthenticationHeaderValue("ApiKey", apiAuthValue);
                        }
                    }
                    else if (objAuthenticationType == AuthenticationType.BasicAuth && !string.IsNullOrWhiteSpace(apiAuthValue))
                    {
                        // ✅ Handle case where Authorization header (with Basic <base64>) is already provided in dynamicObject
                        // apiAuthValue already extracted above from dynamicObject["Authorization"]

                        // Example value: "Basic dXNlcjE6cGFzcw=="
                        if (apiAuthValue.Contains(" "))
                        {
                            var parts = apiAuthValue.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length == 2)
                            {
                                client.DefaultRequestHeaders.Authorization =
                                    new System.Net.Http.Headers.AuthenticationHeaderValue(parts[0], parts[1]);
                            }
                            else
                            {
                                // fallback: assume entire value is the Base64 credentials 
                                client.DefaultRequestHeaders.Authorization =
                                    new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", apiAuthValue);
                            }
                        }
                        else
                        {
                            // value might already be only the base64 part
                            client.DefaultRequestHeaders.Authorization =
                                new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", apiAuthValue);
                        }
                    }

                    string Data;

                    //  Special case: if object contains "DataArray", send only the array
                    if (dynamicObject is IDictionary<string, object> dictObj &&
                        dictObj.ContainsKey("DataArray"))
                    {
                        var arrayData = dictObj["DataArray"];

                        // Handle cases where DataArray is a List, JArray, etc.
                        if (arrayData is IEnumerable<object> list)
                        {
                            Data = JsonConvert.SerializeObject(list);
                        }
                        else
                        {
                            Data = JsonConvert.SerializeObject(arrayData);
                        }

                        // Optionally remove "DataArray" key to clean up object
                        dictObj.Remove("DataArray");
                    }
                    else if (isPostAnyData)
                    {
                        var PostData = new Dictionary<string, object>
                        {
                            { "Data", JsonConvert.SerializeObject(dynamicObject) }
                        };
                        Data = JsonConvert.SerializeObject(PostData);
                    }
                    else
                    {
                        Data = JsonConvert.SerializeObject(dynamicObject);
                    }

                    if (dtheaderparameters != null)
                    {
                        foreach (var kvp in dtheaderparameters)
                        {
                            if (!string.IsNullOrWhiteSpace(kvp.Key) && kvp.Value != null)
                            {
                                if (kvp.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
                                    continue;

                                client.DefaultRequestHeaders.Remove(kvp.Key);
                                client.DefaultRequestHeaders.Add(kvp.Key, kvp.Value);
                            }
                        }
                    }

                    //  Prepare HTTP content
                    var content = new StringContent(Data, Encoding.UTF8, "application/json");

                    //  Send POST request (synchronous)
                    var responseTask = client.PostAsync(requestUrl, content);
                    responseTask.Wait();
                    var response = responseTask.Result;

                    //  Read response
                    var readTask = response.Content.ReadAsStringAsync();
                    readTask.Wait();
                    string responseString = readTask.Result;

                    //  Throw exception for bad status
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception(
                            $"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}. Response: {responseString}"
                        );
                    }

                    //  Validate JSON
                    if (string.IsNullOrWhiteSpace(responseString) ||
                        (!responseString.TrimStart().StartsWith("{") &&
                         !responseString.TrimStart().StartsWith("[")))
                    {
                        throw new Exception("Invalid or non-JSON response received: " + responseString);
                    }

                    //  Deserialize JSON to T
                    T apiResponse = JsonConvert.DeserializeObject<T>(responseString);
                    return apiResponse;
                }

            }
            catch (AggregateException ae)
            {
                // Handle inner exceptions from async wait
                foreach (var ex in ae.InnerExceptions)
                {
                    if (ex is TaskCanceledException)
                        throw new Exception("Request timed out while waiting for server response.", ex);
                    else if (ex is HttpRequestException)
                        throw new Exception("Network or HTTP error while calling API: " + ex.Message, ex);
                    else
                        throw new Exception("Unexpected error: " + ex.Message, ex);
                }
                throw;
            }
            catch (Exception ex)
            {
                string GetFullExceptionMessage(Exception exception)
                {
                    if (exception == null) return string.Empty;
                    return exception.Message + (exception.InnerException != null ? " --> " + GetFullExceptionMessage(exception.InnerException) : "");
                }
                Serilog.Log.Error(ex, "Exception in {Method} | RequestId: {RequestId} | Full Exception: {FullException}",
                    MethodBase.GetCurrentMethod()?.Name ?? "UnknownMethod",
                    GetFullExceptionMessage(ex));
                throw new Exception("Error while calling API: " + ex.Message, ex);
            }
        }

        #endregion
    }

}
#endregion