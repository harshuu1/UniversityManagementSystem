using Entities.Models.AcademicSession;
using Entities.Models.RuleCriteria;

namespace BusinessRule.AcademicSession
{
    public class AcademicSessionRule
    {
        public async Task<string> ValidateAllRule(AcademicSessionModel academicsession, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_AcademicSession(AcademicSessionModel academicsession)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
