using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
namespace ImporterIntegrationFrameworkApp
{
    public class ExceptionWriter
    {
        private static object obj = new object();
        static WriteException writeException = new WriteException();
        /// <summary>
        /// Returns false if not able to log the exception else true.
        /// </summary>
        /// <param name="Exc">Exception object</param>
        /// <returns>True or False</returns>
        public static bool Write(Exception Exc)
        {
            string strMessageBody = string.Empty;
            if (Exc.Message != null)
            {
                strMessageBody = Exc.Message;
            }
            if (Exc.InnerException != null)
            {
                if (Exc.InnerException.Message != null)
                {
                    strMessageBody = strMessageBody + "</br></br>" + Exc.InnerException.Message;
                }
            }
            if (Exc.StackTrace != null)
            {
                strMessageBody = strMessageBody + "</br></br>" + Exc.StackTrace;
            }
            //Utility.SendMail(System.Configuration.ConfigurationManager.AppSettings["SMTPServer"].ToString(), System.Configuration.ConfigurationManager.AppSettings["SMTPUserName"].ToString(), System.Configuration.ConfigurationManager.AppSettings["SMTPPassword"].ToString(), System.Configuration.ConfigurationManager.AppSettings["ReportEmailTo"].ToString(), System.Configuration.ConfigurationManager.AppSettings["ReportEmailFrom"].ToString(), System.Configuration.ConfigurationManager.AppSettings["RegistrationBCCEmail"].ToString(), "Breeler Invoice Batch Process Service Failed - Staging Server", strMessageBody, true);
            return (writeException.WriteLog(Exc));
        }

        public static void WriteLogEntry(string logEntry)
        {

            try
            {
                lock (obj)
                {
                    DataSet dsError = new DataSet("VAM");
                    string timeStamp = DateTime.Now.Year + "_" + DateTime.Now.Month + "_" + DateTime.Now.Day;

                    string strLogDir = AppDomain.CurrentDomain.BaseDirectory + "\\Log";
                    string XMLPath = strLogDir + "\\Log_" + timeStamp + ".xml";
                    if (!Directory.Exists(strLogDir))
                    {
                        Directory.CreateDirectory(strLogDir);
                    }
                    if (File.Exists(XMLPath))
                    {
                        dsError.ReadXml(XMLPath);
                    }
                    else
                    {
                        dsError.Tables.Add("Log");
                        dsError.Tables[0].Columns.Add("DateTime");
                        dsError.Tables[0].Columns.Add("Message");
                        dsError.AcceptChanges();
                    }

                    DataRow dr = dsError.Tables[0].NewRow();
                    dr[0] = DateTime.Now.ToString();
                    dr[1] = logEntry;

                    dsError.Tables[0].Rows.Add(dr);
                    dsError.AcceptChanges();
                    dsError.WriteXml(XMLPath);
                }
            }
            catch (Exception exp)
            {
                Write(exp);
            }
        }
    }

    internal sealed class WriteException
    {

        /// <summary>
        /// Default Constructor for WriteException it will read values from Web.Config and write log file accordingly.
        /// </summary>
        internal WriteException()
        {

        }
        private void ToXMLLog(Exception Error)
        {
            if (Error.Message.Equals("Thread was being aborted."))
                return;
            string strPath = AppDomain.CurrentDomain.BaseDirectory;
            //strPath = strPath.Substring(0,strPath.Length-1);
            //strPath  = strPath.Substring(0,strPath.LastIndexOf("\\"));
            //strPath  = strPath.Substring(0,strPath.LastIndexOf("\\"));
            //string _LogFileName = strPath + "\\Logs\\ErrorLog" + DateTime.Now.ToString("dd-MM-yyyy") + ".xml";

            string strLogDir = AppDomain.CurrentDomain.BaseDirectory + "\\Log";
            if (!Directory.Exists(strLogDir))
            {
                Directory.CreateDirectory(strLogDir);
            }
            string _LogFileName = strPath + "Log\\ErrorLog" + DateTime.Now.ToString("dd-MM-yyyy") + ".xml";
            System.Xml.XmlDocument xmlDoc = new System.Xml.XmlDocument();
            System.Xml.XmlElement[] xmlEle = new System.Xml.XmlElement[6];
            string strTargetSite = "";

            if (System.IO.File.Exists(_LogFileName))
                xmlDoc.Load(_LogFileName);
            else
            {
                byte[] bytContents = System.Text.Encoding.Default.GetBytes("<Errors></Errors>");
                System.IO.FileStream objFile = System.IO.File.Create(_LogFileName);
                objFile.Write(bytContents, 0, bytContents.Length);
                objFile.Close();
                objFile = null;
            }
            xmlDoc.Load(_LogFileName);
            xmlEle[0] = GetNode(xmlDoc, "Exception", null, null);

            xmlEle[1] = GetNode(xmlDoc, "Description", null, Error.Message);
            xmlEle[0].AppendChild(xmlEle[1]);

            xmlEle[2] = GetNode(xmlDoc, "InnerTrace", null, GetInnerTrace(Error));
            xmlEle[0].AppendChild(xmlEle[2]);

            if (Error.TargetSite != null)
            {
                strTargetSite = Error.TargetSite.ToString();
            }

            xmlEle[3] = GetNode(xmlDoc, "Method", null, strTargetSite);
            xmlEle[0].AppendChild(xmlEle[3]);

            xmlEle[4] = GetNode(xmlDoc, "Trace", null, Error.StackTrace);
            xmlEle[0].AppendChild(xmlEle[4]);

            xmlEle[5] = GetNode(xmlDoc, "DateTime", null, System.DateTime.Now.ToString());
            xmlEle[0].AppendChild(xmlEle[5]);

            xmlDoc.DocumentElement.AppendChild(xmlEle[0]);
            xmlDoc.Save(_LogFileName);
        }

        private System.Xml.XmlElement GetNode(System.Xml.XmlDocument xmlDoc, string strName, System.Collections.Specialized.NameValueCollection xmlAttributes, string xmlInnerText)
        {
            System.Xml.XmlElement xmlEle;
            xmlEle = xmlDoc.CreateElement(strName);
            xmlEle.InnerText = xmlInnerText;
            if (xmlAttributes != null)
            {
                for (int i = 0; i < xmlAttributes.Count; i++)
                {
                    xmlEle.SetAttribute(xmlAttributes.GetKey(i), null, xmlAttributes[i]);
                }
            }
            return xmlEle;
        }

        private string GetInnerTrace(Exception Exc)
        {
            System.Text.StringBuilder objReturn = new System.Text.StringBuilder();
            Exception objException = Exc;
            while (objException.InnerException != null)
            {
                objReturn.Append(objException.Message + "		");
                objException = objException.InnerException;
            }
            return objReturn.ToString();
        }

        /// <summary>
        /// Returns true if Execption is written successfully to the specified log file
        /// </summary>
        /// <param name="Exc">Exception object to be written in the log.</param>
        /// <returns>True or False</returns>
        internal bool WriteLog(Exception Exc)
        {
            try
            {
                this.ToXMLLog(Exc);
            }
            catch (Exception innerExc)
            {
                throw innerExc;
            }
            return true;
        }
    }

    #region "Logger"
    #region Constructors
    /// <summary>
    /// Event log type
    /// </summary>
    public enum EventLogNameType
    {
        Application,
        Security,
        System
    }
    #endregion

    /* Shared Logger Logic
     * Created By: GTL
       Created Date: 04/02/2009
       Functionality: Loger For Common Functions 
    * */
    /// <summary>
    /// Log to Windows Event Log, disk file, console, and SharePoint log
    /// </summary>
    public sealed class Logger
    {
        #region ------- Data Members --------
        private const EventLogNameType defaultLogName = EventLogNameType.Application;
        private const int defaultEventID = 0;
        private const EventLogEntryType defaultEntryType = EventLogEntryType.Error;
        private static System.IO.StreamWriter logFile;
        private static string messagePrefix = null;
        private static string lockVar = "";
        private static bool suppressInformationalMessages = false;
        private static bool enableDebuggingMessages = false;
        //private static Microsoft.SharePoint.Portal.Diagnostics.SafeEventLog SharePointEventLog;
        private static bool logToConsole = false;
        private static string lastError;
        #endregion

        static Logger()
        {
            string filePath = null;
            try
            {
                filePath = ""; //System.Configuration.ConfigurationManager.AppSettings["Logger_FilePath"];
            }
            catch
            {
            }
            if ((filePath != null) && (filePath.Length > 0))
            {
                try
                {
                    System.IO.Stream logStream = new System.IO.FileStream(filePath, System.IO.FileMode.Append,
                        System.IO.FileAccess.Write, System.IO.FileShare.ReadWrite);
                    Logger.logFile = new System.IO.StreamWriter(logStream);
                    Logger.logFile.AutoFlush = true;
                }
                catch (Exception ex)
                {
                    Logger.logFile = null;
                    Logger.Log("Failed to open file " + filePath + " for appending", ex);
                }
            }

            try
            {
                Logger.SuppressInformationalMessages = bool.Parse("Suppress Informational Messages");//System.Configuration.ConfigurationManager.AppSettings["Logger_SuppressInformationalMessages"]);
            }
            catch
            {
            }

            try
            {
                Logger.EnableDebuggingMessages = bool.Parse("Enable Debugging Messages");//System.Configuration.ConfigurationManager.AppSettings["Logger_EnableDebuggingMessages"]);
            }
            catch
            {
            }

            try
            {
                Logger.LogToConsole = bool.Parse("Log To Console");//System.Configuration.ConfigurationManager.AppSettings["Logger_LogToConsole"]);
            }
            catch
            {
            }

            //try
            //{
            //    SharePointEventLog = new Microsoft.SharePoint.Portal.Diagnostics.SafeEventLog();
            //}
            //catch
            //{
            //}
        }

        #region ------- Constructors --------

        /// <summary>
        /// Constructor that initializes logging to file.
        /// </summary>
        /// <param name="filePath"></param>
        public Logger(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) == false)
            {
                try
                {
                    System.IO.Stream logStream = new System.IO.FileStream(filePath, System.IO.FileMode.Append,
                        System.IO.FileAccess.Write, System.IO.FileShare.ReadWrite);
                    Logger.logFile = new System.IO.StreamWriter(logStream);
                    Logger.logFile.AutoFlush = true;
                }
                catch (Exception ex)
                {
                    throw (ex);
                }
            }
        }

        #endregion

        #region ------- All Public Properties --------
        /// <summary>
        /// The last recorded error message
        /// </summary>
        public static string LastError
        {
            get
            {
                return lastError;
            }
            set
            {
                lastError = value;
            }
        }

        /// <summary>
        /// A string to prepend to all generated messages
        /// </summary>
        public static string MessagePrefix
        {
            get
            {
                return Logger.messagePrefix;
            }
            set
            {
                Logger.messagePrefix = value;
            }
        }

        /// <summary>
        /// Set to true to suppress logging of informational messages
        /// </summary>
        public static bool SuppressInformationalMessages
        {
            get
            {
                return Logger.suppressInformationalMessages;
            }
            set
            {
                Logger.suppressInformationalMessages = value;
            }
        }

        /// <summary>
        /// Set to true to enable logging of debug messages
        /// </summary>
        public static bool EnableDebuggingMessages
        {
            get
            {
                return Logger.enableDebuggingMessages;
            }
            set
            {
                Logger.enableDebuggingMessages = value;
            }
        }

        /// <summary>
        /// True to write logging messages to the console in addition to other destinations
        /// </summary>
        public static bool LogToConsole
        {
            get
            {
                return Logger.logToConsole;
            }
            set
            {
                Logger.logToConsole = value;
            }
        }

        #endregion

        #region ------- All Static Methods --------
        /// <summary>
        /// Create an error message based on an exception
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        private static string createMessage(Exception ex)
        {
            StringBuilder sb = new StringBuilder();
            Exception innerException = ex;
            do
            {
                sb.Append(innerException.GetType().ToString() + ": ").Append(innerException.Message).Append("; ");
                innerException = innerException.InnerException;
            } while (innerException != null);

            sb.Append("StackTrace: ").Append(ex.StackTrace).Append("; ");

            return sb.ToString();
        }

        /// <summary>
        /// Create an error message based on a message and exception
        /// </summary>
        /// <param name="message"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        private static string createMessage(string message, Exception ex)
        {

            StringBuilder sb = new StringBuilder();
            sb.Append("Message: ").Append(message).Append("; ");

            Exception innerException = ex;
            do
            {
                sb.Append(innerException.GetType().ToString() + ": ").Append(innerException.Message).Append("; ");
                innerException = innerException.InnerException;
            } while (innerException != null);

            sb.Append("StackTrace: ").Append(ex.StackTrace).Append("; ");

            return sb.ToString();
        }

        /// <summary>
        /// Log an error based on a given message
        /// </summary>
        /// <param name="message"></param>
        public static void Log(string message)
        {
            LastError = message;
            Write(defaultLogName.ToString(), message, defaultEntryType, defaultEventID);
        }

        /// <summary>
        /// Log an informational message
        /// </summary>
        /// <param name="message">The message to append to the log</param>
        public static void Info(string message)
        {
            if (Logger.suppressInformationalMessages == false)
                Write(defaultLogName.ToString(), message, EventLogEntryType.Information, defaultEventID);
        }

        /// <summary>
        /// Log a debugging message. The message is not written unless debugging message
        /// logging is enabled
        /// </summary>
        /// <param name="message"></param>
        public static void Debug(string message)
        {
            if (Logger.enableDebuggingMessages == true)
                Write(defaultLogName.ToString(), message, EventLogEntryType.SuccessAudit, defaultEventID);
        }

        /// <summary>
        /// Log an exception
        /// </summary>
        /// <param name="ex"></param>
        public static void Log(Exception ex)
        {
            lock (lockVar)
            {
                lastError = createMessage(ex);
                Write(defaultLogName.ToString(), lastError, defaultEntryType, defaultEventID);
            }
        }

        /// <summary>
        /// Log a message and exception
        /// </summary>
        /// <param name="message"></param>
        /// <param name="ex"></param>
        public static void Log(string message, Exception ex)
        {
            lock (lockVar)
            {
                lastError = createMessage(message, ex);
                Write(defaultLogName.ToString(), lastError, defaultEntryType, defaultEventID);
            }
        }


        /// <summary>
        /// Log a message, with additional information related to Windows event logging
        /// </summary>
        /// <param name="message"></param>
        /// <param name="logType"></param>
        /// <param name="entryType"></param>
        /// <param name="eventID"></param>
        public static void Log(string message, EventLogNameType logType, EventLogEntryType entryType, int eventID)
        {
            lastError = message;
            Write(logType.ToString(), message, entryType, eventID);
        }

        /// <summary>
        /// Log an exception, with additional information related to Windows event logging
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="logType"></param>
        /// <param name="entryType"></param>
        /// <param name="eventID"></param>
        public static void Log(Exception ex, EventLogNameType logType, EventLogEntryType entryType, int eventID)
        {
            lock (lockVar)
            {
                lastError = createMessage(ex);
                Write(logType.ToString(), lastError, entryType, eventID);
            }
        }

        /// <summary>
        /// Write a logging entry to the logging destination
        /// </summary>
        /// <param name="logName"></param>
        /// <param name="message"></param>
        /// <param name="entryType"></param>
        /// <param name="eventID"></param>
        private static void Write(string logName, string message, EventLogEntryType entryType, int eventID)
        {
            if (Logger.messagePrefix != null)
                message = Logger.messagePrefix + ": " + message;

            // Log to file instead of event log if file defined
            if (Logger.logFile != null)
            {
                try
                {
                    Logger.logFile.WriteLine(System.DateTime.Now.ToString("yyyy-MM-dd:HH:mm:ss.ff ") + message);
                }
                catch
                {
                    Logger.logFile = null;
                }
            }
            else
            {
                // Attempt logging to the Windows event log
                string source = CheckSource();

                CheckIfSourceExists(source, logName);

                EventLog ev = null;
                try
                {
                    ev = new EventLog(logName, System.Environment.MachineName, source);
                    ev.WriteEntry(message, entryType, eventID);
                    ev.Close();
                }
                catch
                {
                }
            }

            // Log also to SharePoint portal logs
            //try
            //{
            //    if (Logger.SharePointEventLog != null)
            //        Logger.SharePointEventLog.WriteEntry(message);
            //}
            //catch
            //{
            //}

            if (Logger.logToConsole == true)
            {
                Console.WriteLine(message);
            }
        }

        /// <summary>
        /// Check if Windows event log source exists, and attempt to create if not.
        /// </summary>
        /// <param name="source">Name of the event log source</param>
        /// <param name="logName"></param>
        private static void CheckIfSourceExists(string source, string logName)
        {
            try
            {
                if (EventLog.SourceExists(source, System.Environment.MachineName) == false)
                {
                    System.Diagnostics.EventSourceCreationData creationData = new EventSourceCreationData(source, logName);
                    System.Diagnostics.EventLog.CreateEventSource(creationData);
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// Retrieve the assembly name of the calling assembly
        /// </summary>
        /// <returns></returns>
        private static string CheckSource()
        {
            try
            {
                Assembly assembly = new StackFrame(3, true).GetMethod().ReflectedType.Assembly;
                string[] arr = assembly.FullName.Split(new char[] { ',' });
                return arr[0];
            }
            catch
            {
            }
            return "Logger";
        }
        #endregion

 }
    #endregion
}