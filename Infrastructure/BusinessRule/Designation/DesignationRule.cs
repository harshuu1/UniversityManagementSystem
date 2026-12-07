using Entities.Models.Designation;
using Entities.Models.RuleCriteria;

namespace BusinessRule.Designation
{
    public class DesignationRule
    {
        public async Task<string> ValidateAllRule(DesignationModel designation, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_Designation(DesignationModel designation)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
