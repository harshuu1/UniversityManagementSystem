using System;
using System.Linq;

namespace XunitWeb.TestInfrastructures
{
    public static class TestDataGenerator
    {
        private static readonly Random _random = new Random();
        
        public static string RandomAlphabet(int length = 6)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            return new string(Enumerable.Range(0, length)
                .Select(x => chars[_random.Next(chars.Length)])
                .ToArray());
        }

        public static string DashboardName()
        {
            return $"Dashboard{RandomAlphabet()}";
        }

        public static string SettingName()
        {
            return $"Setting{RandomAlphabet()}";
        }

        public static string UserName()
        {
            return $"User{RandomAlphabet()}";
        }

        public static string KpiName()
        {
            return $"KPI{RandomAlphabet()}";
        }
        public static string LinkName()
        {
            return $"Link{RandomAlphabet()}";
        }

        public static string QueryName()
        {
            return $"Query{RandomAlphabet()}";
        }

        public static string RoleName()
        {
            return $"Role{RandomAlphabet()}";
        }

        public static string PredefinedQueryName()
        {
            return $"Query{RandomAlphabet()}";
        }
        public static string NotificationName()
        {
            return $"Notification{RandomAlphabet()}";
        }

        public static string ReportCategoryName()
        {
            return $"ReportCategory{RandomAlphabet()}";
        }

        public static string ChartConfigName()
        {
            return $"Chart{RandomAlphabet(10)}";
        }
        public static string PdfReportConfigurationName()
        {
            return $"PdfReportConfiguration{RandomAlphabet(10)}";
        }
    }
}