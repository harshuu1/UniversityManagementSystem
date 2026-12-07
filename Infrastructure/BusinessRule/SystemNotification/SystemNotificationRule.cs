using Entities.Models.SystemNotification;
using Entities.Models.RuleCriteria;

namespace BusinessRule.SystemNotification
{
    public class SystemNotificationRule
    {
        public async Task<string> ValidateAllRule(SystemNotificationModel systemnotification, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_SystemNotification(SystemNotificationModel systemnotification)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
