using Entities.Models.FeeStructure;
using Entities.Models.RuleCriteria;

namespace BusinessRule.FeeStructure
{
    public class FeeStructureRule
    {
        public async Task<string> ValidateAllRule(FeeStructureModel feestructure, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_FeeStructure(FeeStructureModel feestructure)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
