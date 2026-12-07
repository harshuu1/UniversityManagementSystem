using Entities.Models.Curriculum;
using Entities.Models.RuleCriteria;

namespace BusinessRule.Curriculum
{
    public class CurriculumRule
    {
        public async Task<string> ValidateAllRule(CurriculumModel curriculum, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_Curriculum(CurriculumModel curriculum)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
