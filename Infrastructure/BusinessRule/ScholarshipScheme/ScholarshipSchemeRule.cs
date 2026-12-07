using Entities.Models.ScholarshipScheme;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ScholarshipScheme
{
    public class ScholarshipSchemeRule
    {
        public async Task<string> ValidateAllRule(ScholarshipSchemeModel scholarshipscheme, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ScholarshipScheme(ScholarshipSchemeModel scholarshipscheme)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
