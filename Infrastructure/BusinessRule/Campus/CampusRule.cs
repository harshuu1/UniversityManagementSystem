using Entities.Models.Campus;
using Entities.Models.RuleCriteria;

namespace BusinessRule.Campus
{
    public class CampusRule
    {
        public async Task<string> ValidateAllRule(CampusModel campus, string formName)
        {
            var errors = new List<string>();

            if (formName == "CampusForm")
            {
                var formValidation = await ValidateForm_CampusForm(campus);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_Campus(CampusModel campus)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_CampusForm(CampusModel campus)
        {
            var errors = new List<string>();
            var validateCampus_Rule = ValidateCampus_CampusForm(campus);
            if (!validateCampus_Rule.All(v => v.Success))
            {
                errors.AddRange(validateCampus_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateCampus_CampusForm(CampusModel campus)
        {
            var validations = new List<ValidationModel>();
                if ((campus.Campuscode != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "CampusCode" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Campus Code: Campus Code is required.", Success = false, FieldName = "CampusCode" });
                }
            return validations;
        }

        }
    }
