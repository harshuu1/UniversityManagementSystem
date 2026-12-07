using Entities.Models.Department;
using Entities.Models.RuleCriteria;

namespace BusinessRule.Department
{
    public class DepartmentRule
    {
        public async Task<string> ValidateAllRule(DepartmentModel department, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_Department(DepartmentModel department)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
