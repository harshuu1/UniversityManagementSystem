using Entities.Models.ExamRegistration;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ExamRegistration
{
    public class ExamRegistrationRule
    {
        public async Task<string> ValidateAllRule(ExamRegistrationModel examregistration, string formName)
        {
            var errors = new List<string>();

            if (formName == "ExamRegistrationForm")
            {
                var formValidation = await ValidateForm_ExamRegistrationForm(examregistration);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ExamRegistration(ExamRegistrationModel examregistration)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_ExamRegistrationForm(ExamRegistrationModel examregistration)
        {
            var errors = new List<string>();
            var validateExamRegistration_Rule = ValidateExamRegistration_ExamRegistrationForm(examregistration);
            if (!validateExamRegistration_Rule.All(v => v.Success))
            {
                errors.AddRange(validateExamRegistration_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateExamRegistration_ExamRegistrationForm(ExamRegistrationModel examregistration)
        {
            var validations = new List<ValidationModel>();
                if (((bool)examregistration.Isattendanceeligible))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "IsAttendanceEligible" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Attendance >= 75% Verified: Student cannot register for exam without meeting attendance eligibility.", Success = false, FieldName = "IsAttendanceEligible" });
                }
            return validations;
        }

        }
    }
