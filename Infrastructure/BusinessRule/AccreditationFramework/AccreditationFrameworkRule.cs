using Entities.Models.AccreditationFramework;
using Entities.Models.RuleCriteria;

namespace BusinessRule.AccreditationFramework
{
    public class AccreditationFrameworkRule
    {
        public async Task<string> ValidateAllRule(AccreditationFrameworkModel accreditationframework, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_AccreditationFramework(AccreditationFrameworkModel accreditationframework)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
