using Entities.Models.AdmissionSession;
using Entities.Models.RuleCriteria;

namespace BusinessRule.AdmissionSession
{
    public class AdmissionSessionRule
    {
        public async Task<string> ValidateAllRule(AdmissionSessionModel admissionsession, string formName)
        {
            var errors = new List<string>();

            if (formName == "AdmissionSessionForm")
            {
                var formValidation = await ValidateForm_AdmissionSessionForm(admissionsession);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_AdmissionSession(AdmissionSessionModel admissionsession)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_AdmissionSessionForm(AdmissionSessionModel admissionsession)
        {
            var errors = new List<string>();
            var validateAdmissionSession_Rule = ValidateAdmissionSession_AdmissionSessionForm(admissionsession);
            if (!validateAdmissionSession_Rule.All(v => v.Success))
            {
                errors.AddRange(validateAdmissionSession_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateAdmissionSession_AdmissionSessionForm(AdmissionSessionModel admissionsession)
        {
            var validations = new List<ValidationModel>();
                if ((admissionsession.Approvedintakeseats > 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "ApprovedIntakeSeats" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Approved Intake Seats: Intake Seats must be positive.", Success = false, FieldName = "ApprovedIntakeSeats" });
                }
            return validations;
        }

        }
    }
