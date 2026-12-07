using Microsoft.Extensions.Configuration;
using Microsoft.Win32.TaskScheduler;
using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;

namespace BackGroundServices
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Load config from appsettings.json
            IConfiguration config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var scheduledTasksConfig = config.GetSection("ScheduledTasks").Get<ScheduledTasksConfig>();
            if (scheduledTasksConfig == null)
            {
                Console.WriteLine("ScheduledTasks configuration section is missing.");
                return;
            }

            string exePath = !string.IsNullOrEmpty(scheduledTasksConfig.ExecutablePath)
       ? scheduledTasksConfig.ExecutablePath
       : Process.GetCurrentProcess().MainModule.FileName;
            string startinpath = scheduledTasksConfig.WorkingDirectory;

            if (args.Length > 0)
            {
                switch (args[0])
                {
                    case "--schedule-importer":
                        Console.WriteLine("Scheduling Importer Task...");
                        var importerOptions = MapToSchedulerOptions(scheduledTasksConfig.Importer, startinpath, exePath, "--run-importer");
                        SchedulerHelper.CreateTask(importerOptions);
                        Console.WriteLine("Importer task scheduled successfully.");
                        return;

                    case "--schedule-kpi":
                        Console.WriteLine("Scheduling KPI Task...");
                        Console.WriteLine($"shedule= {scheduledTasksConfig.WorkingDirectory}KPI Task Config: TaskName={scheduledTasksConfig.Kpi.TaskName}, TriggerType={scheduledTasksConfig.Kpi.TriggerType}, StartHour={scheduledTasksConfig.Kpi.StartHour}");
                        var kpiOptions = MapToSchedulerOptions(scheduledTasksConfig.Kpi, startinpath, exePath, "--run-kpi");
                        Console.WriteLine($"Mapped KPI Options: TaskName={kpiOptions.TaskName}, Arguments={kpiOptions.Arguments}, TriggerType={kpiOptions.TriggerType}");
                        SchedulerHelper.CreateTask(kpiOptions);
                        Console.WriteLine("KPI task scheduled successfully.");
                        return;


                    case "--run-importer":
                        Console.WriteLine("Running Importer...");
                        await InvokeStaticRun("BackGroundServices.ImportBulkInsert");
                        return;

                    case "--run-kpi":
                        Console.WriteLine("Running KPI Update...");
                        await InvokeStaticRun("BackGroundServices.KpiStatus");
                        return;
                }
            }

            // Default behavior (run both)
            Console.WriteLine("Starting full background service...");

            try
            {
                Console.WriteLine("Running Importer...");
                await InvokeStaticRun("BackGroundServices.ImportBulkInsert");

                Console.WriteLine("Running KPI Update...");
                await InvokeStaticRun("BackGroundServices.KpiStatus");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            Console.WriteLine("All tasks completed.");
        }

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
    }
}
