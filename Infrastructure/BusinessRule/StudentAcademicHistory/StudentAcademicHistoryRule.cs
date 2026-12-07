using Entities.Models.StudentAcademicHistory;
using Entities.Models.RuleCriteria;

namespace BusinessRule.StudentAcademicHistory
{
    public class StudentAcademicHistoryRule
    {
        public async Task<string> ValidateAllRule(StudentAcademicHistoryModel studentacademichistory, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_StudentAcademicHistory(StudentAcademicHistoryModel studentacademichistory)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
