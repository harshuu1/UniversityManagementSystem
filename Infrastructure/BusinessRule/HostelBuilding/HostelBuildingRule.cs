using Entities.Models.HostelBuilding;
using Entities.Models.RuleCriteria;

namespace BusinessRule.HostelBuilding
{
    public class HostelBuildingRule
    {
        public async Task<string> ValidateAllRule(HostelBuildingModel hostelbuilding, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_HostelBuilding(HostelBuildingModel hostelbuilding)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
