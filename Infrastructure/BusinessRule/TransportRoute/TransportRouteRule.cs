using Entities.Models.TransportRoute;
using Entities.Models.RuleCriteria;

namespace BusinessRule.TransportRoute
{
    public class TransportRouteRule
    {
        public async Task<string> ValidateAllRule(TransportRouteModel transportroute, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_TransportRoute(TransportRouteModel transportroute)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
