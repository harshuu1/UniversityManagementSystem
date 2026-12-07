using Entities.Models.AcademicCouncilMeeting;
using Entities.Models.RuleCriteria;

namespace BusinessRule.AcademicCouncilMeeting
{
    public class AcademicCouncilMeetingRule
    {
        public async Task<string> ValidateAllRule(AcademicCouncilMeetingModel academiccouncilmeeting, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_AcademicCouncilMeeting(AcademicCouncilMeetingModel academiccouncilmeeting)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
