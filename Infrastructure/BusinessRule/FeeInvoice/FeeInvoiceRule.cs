using Entities.Models.FeeInvoice;
using Entities.Models.RuleCriteria;

namespace BusinessRule.FeeInvoice
{
    public class FeeInvoiceRule
    {
        public async Task<string> ValidateAllRule(FeeInvoiceModel feeinvoice, string formName)
        {
            var errors = new List<string>();

            if (formName == "FeeInvoiceForm")
            {
                var formValidation = await ValidateForm_FeeInvoiceForm(feeinvoice);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_FeeInvoice(FeeInvoiceModel feeinvoice)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_FeeInvoiceForm(FeeInvoiceModel feeinvoice)
        {
            var errors = new List<string>();
            var validateFeeInvoice_Rule = ValidateFeeInvoice_FeeInvoiceForm(feeinvoice);
            if (!validateFeeInvoice_Rule.All(v => v.Success))
            {
                errors.AddRange(validateFeeInvoice_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateFeeInvoice_FeeInvoiceForm(FeeInvoiceModel feeinvoice)
        {
            var validations = new List<ValidationModel>();
                if ((feeinvoice.Tuitionfee >= 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "TuitionFee" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Tuition & Academic Fee: Tuition Fee cannot be negative.", Success = false, FieldName = "TuitionFee" });
                }
            return validations;
        }

        }
    }
