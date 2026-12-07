using Entities.Models.RecruiterCompany;
using Entities.Models.RuleCriteria;

namespace BusinessRule.RecruiterCompany
{
    public class RecruiterCompanyRule
    {
        public async Task<string> ValidateAllRule(RecruiterCompanyModel recruitercompany, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_RecruiterCompany(RecruiterCompanyModel recruitercompany)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
