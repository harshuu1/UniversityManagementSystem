using Entities.Models.PaymentCollection;
using Entities.Models.RuleCriteria;

namespace BusinessRule.PaymentCollection
{
    public class PaymentCollectionRule
    {
        public async Task<string> ValidateAllRule(PaymentCollectionModel paymentcollection, string formName)
        {
            var errors = new List<string>();

            if (formName == "PaymentCollectionForm")
            {
                var formValidation = await ValidateForm_PaymentCollectionForm(paymentcollection);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_PaymentCollection(PaymentCollectionModel paymentcollection)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_PaymentCollectionForm(PaymentCollectionModel paymentcollection)
        {
            var errors = new List<string>();
            var validatePaymentCollection_Rule = ValidatePaymentCollection_PaymentCollectionForm(paymentcollection);
            if (!validatePaymentCollection_Rule.All(v => v.Success))
            {
                errors.AddRange(validatePaymentCollection_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidatePaymentCollection_PaymentCollectionForm(PaymentCollectionModel paymentcollection)
        {
            var validations = new List<ValidationModel>();
                if ((paymentcollection.Amountpaid > 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "AmountPaid" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Amount Paid: Payment Amount must be greater than zero.", Success = false, FieldName = "AmountPaid" });
                }
            return validations;
        }

        }
    }
