using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32.TaskScheduler;

namespace ImporterIntegrationFrameworkApp
{
    public class ScheduledTasksConfig
    {
        public string ExecutablePath { get; set; }
        public string WorkingDirectory { get; set; }
        //public TaskConfig Importer { get; set; }
        //public TaskConfig Kpi { get; set; }
        public TaskConfig FileIntegration { get; set; }
        public TaskConfig XmlFileIntegration { get; set; }
        public TaskConfig RestPullIntegration { get; set; }
        public TaskConfig RestPushIntegration { get; set; }

    }

    public class TaskConfig
    {
        public string TaskName { get; set; }
        public string TaskDescription { get; set; }
        public int StartHour { get; set; }
        public int StartMinute { get; set; }
        public TaskTriggerType TriggerType { get; set; }
        public int RepeatEveryXDays { get; set; }
        public int RepeatEveryXWeeks { get; set; }
        public string DaysOfWeek { get; set; }  // <-- keep as string
        public int RepetitionIntervalMinutes { get; set; }
        public int RepetitionDurationHours { get; set; }
        public bool RunWithHighestPrivileges { get; set; }
        public bool RunWhetherUserLoggedIn { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class SchedulerOptions
    {
        public string TaskName { get; set; } = "MyScheduledTask";
        public string TaskDescription { get; set; } = "Scheduled task created by app";
        public string ExecutablePath { get; set; } = string.Empty;
        public string WorkingDirectory { get; set; } = string.Empty; // Add this
        // Trigger Options
        public TaskTriggerType TriggerType { get; set; } = TaskTriggerType.Daily;
        public DateTime StartTime { get; set; } = DateTime.Now.AddMinutes(1); // default: 1 minute later
        public string Arguments { get; set; }
        // Daily
        public int RepeatEveryXDays { get; set; } = 1;

        // Weekly
        public int RepeatEveryXWeeks { get; set; } = 1;
        public DaysOfTheWeek DaysOfWeek { get; set; }

        // Repetition (e.g., every 15 mins)
        public TimeSpan? RepetitionInterval { get; set; }
        public TimeSpan? RepetitionDuration { get; set; }

        // Run as highest privilege and logon settings
        public bool RunWithHighestPrivileges { get; set; }
        public bool RunWhetherUserLoggedIn { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public enum TaskTriggerType
    {
        OneTime,
        Daily,
        Weekly
    }
}
