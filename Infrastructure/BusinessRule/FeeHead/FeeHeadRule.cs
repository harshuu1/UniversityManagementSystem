using Entities.Models.FeeHead;
using Entities.Models.RuleCriteria;

namespace BusinessRule.FeeHead
{
    public class FeeHeadRule
    {
        public async Task<string> ValidateAllRule(FeeHeadModel feehead, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_FeeHead(FeeHeadModel feehead)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
