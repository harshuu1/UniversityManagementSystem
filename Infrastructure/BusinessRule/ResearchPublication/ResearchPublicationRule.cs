using Entities.Models.ResearchPublication;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ResearchPublication
{
    public class ResearchPublicationRule
    {
        public async Task<string> ValidateAllRule(ResearchPublicationModel researchpublication, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ResearchPublication(ResearchPublicationModel researchpublication)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
