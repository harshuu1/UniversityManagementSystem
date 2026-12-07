
using Microsoft.Win32.TaskScheduler;
using System;
using TaskScheduler;
using Windows.ApplicationModel.Background;
using TimeTrigger = Microsoft.Win32.TaskScheduler.TimeTrigger;


namespace BackGroundServices
{
    public static class SchedulerHelper
    {
        public static void CreateTask(SchedulerOptions options)
        {
            using (TaskService ts = new TaskService())
            {
                // Delete existing task if it exists
                var existingTask = ts.FindTask(options.TaskName);
                if (existingTask != null)
                {
                    ts.RootFolder.DeleteTask(options.TaskName);
                }

                var td = ts.NewTask();
                td.RegistrationInfo.Description = options.TaskDescription;

                // Trigger
                Trigger trigger;
                switch (options.TriggerType)
                {
                    case TaskTriggerType.Daily:
                        trigger = new DailyTrigger
                        {
                            StartBoundary = options.StartTime,
                            DaysInterval = (short)options.RepeatEveryXDays
                        };
                        break;

                    case TaskTriggerType.Weekly:
                        trigger = new WeeklyTrigger
                        {
                            StartBoundary = options.StartTime,
                            WeeksInterval = (short)options.RepeatEveryXWeeks,
                            DaysOfWeek = options.DaysOfWeek
                        };
                        break;

                    case TaskTriggerType.OneTime:
                    default:
                        trigger = new TimeTrigger
                        {
                            StartBoundary = options.StartTime
                        };
                        break;
                }

                // Add repetition if specified
                if (options.RepetitionInterval.HasValue && options.RepetitionDuration.HasValue)
                {
                    trigger.Repetition = new RepetitionPattern(
                        options.RepetitionInterval.Value,
                        options.RepetitionDuration.Value
                    );
                }

                td.Triggers.Add(trigger);

                // Action
                td.Actions.Add(new ExecAction(options.ExecutablePath, options.Arguments, options.WorkingDirectory));

                // Run options
                // Run options
                // Set RunLevel
                td.Principal.RunLevel = options.RunWithHighestPrivileges ? TaskRunLevel.Highest : TaskRunLevel.LUA;

                // Determine logon type based on config
                TaskLogonType logonType = options.RunWhetherUserLoggedIn
                    ? TaskLogonType.Password               // Run whether user is logged in or not
                    : TaskLogonType.InteractiveToken;     // Run only when user is logged in

                td.Principal.UserId = options.Username;
                td.Principal.LogonType = logonType;

                // Register the task
                if (logonType == TaskLogonType.Password)
                {
                    ts.RootFolder.RegisterTaskDefinition(
                        options.TaskName,
                        td,
                        TaskCreation.CreateOrUpdate,
                        options.Username,
                        options.Password,
                        logonType
                    );
                }
                else
                {
                    // InteractiveToken does NOT require password
                    ts.RootFolder.RegisterTaskDefinition(
                        options.TaskName,
                        td,
                        TaskCreation.CreateOrUpdate,
                        options.Username,
                        null,
                        logonType
                    );
                }


                // Register the task

            }
        }
    }
}
