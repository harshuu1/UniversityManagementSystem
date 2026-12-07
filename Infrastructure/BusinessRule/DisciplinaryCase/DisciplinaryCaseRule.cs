using Entities.Models.DisciplinaryCase;
using Entities.Models.RuleCriteria;

namespace BusinessRule.DisciplinaryCase
{
    public class DisciplinaryCaseRule
    {
        public async Task<string> ValidateAllRule(DisciplinaryCaseModel disciplinarycase, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_DisciplinaryCase(DisciplinaryCaseModel disciplinarycase)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
