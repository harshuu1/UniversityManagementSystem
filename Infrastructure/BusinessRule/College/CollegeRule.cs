using Entities.Models.College;
using Entities.Models.RuleCriteria;

namespace BusinessRule.College
{
    public class CollegeRule
    {
        public async Task<string> ValidateAllRule(CollegeModel college, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_College(CollegeModel college)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
