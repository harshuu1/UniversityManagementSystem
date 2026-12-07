using Entities.Models.ResearchProject;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ResearchProject
{
    public class ResearchProjectRule
    {
        public async Task<string> ValidateAllRule(ResearchProjectModel researchproject, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ResearchProject(ResearchProjectModel researchproject)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
