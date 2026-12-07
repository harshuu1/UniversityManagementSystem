using Entities.Models.FeeInvoiceLine;
using Entities.Models.RuleCriteria;

namespace BusinessRule.FeeInvoiceLine
{
    public class FeeInvoiceLineRule
    {
        public async Task<string> ValidateAllRule(FeeInvoiceLineModel feeinvoiceline, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_FeeInvoiceLine(FeeInvoiceLineModel feeinvoiceline)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
