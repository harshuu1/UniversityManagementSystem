using Entities.Models.TransportPass;
using Entities.Models.RuleCriteria;

namespace BusinessRule.TransportPass
{
    public class TransportPassRule
    {
        public async Task<string> ValidateAllRule(TransportPassModel transportpass, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_TransportPass(TransportPassModel transportpass)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
