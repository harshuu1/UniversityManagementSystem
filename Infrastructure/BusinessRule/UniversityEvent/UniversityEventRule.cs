using Entities.Models.UniversityEvent;
using Entities.Models.RuleCriteria;

namespace BusinessRule.UniversityEvent
{
    public class UniversityEventRule
    {
        public async Task<string> ValidateAllRule(UniversityEventModel universityevent, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_UniversityEvent(UniversityEventModel universityevent)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
