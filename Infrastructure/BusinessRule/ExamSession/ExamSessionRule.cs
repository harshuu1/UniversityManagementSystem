using Entities.Models.ExamSession;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ExamSession
{
    public class ExamSessionRule
    {
        public async Task<string> ValidateAllRule(ExamSessionModel examsession, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ExamSession(ExamSessionModel examsession)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
