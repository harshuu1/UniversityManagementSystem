using Entities.Models.ScholarshipAward;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ScholarshipAward
{
    public class ScholarshipAwardRule
    {
        public async Task<string> ValidateAllRule(ScholarshipAwardModel scholarshipaward, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ScholarshipAward(ScholarshipAwardModel scholarshipaward)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
