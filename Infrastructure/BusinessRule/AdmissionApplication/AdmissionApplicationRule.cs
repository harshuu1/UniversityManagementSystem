using Entities.Models.AdmissionApplication;
using Entities.Models.RuleCriteria;

namespace BusinessRule.AdmissionApplication
{
    public class AdmissionApplicationRule
    {
        public async Task<string> ValidateAllRule(AdmissionApplicationModel admissionapplication, string formName)
        {
            var errors = new List<string>();

            if (formName == "AdmissionApplicationForm")
            {
                var formValidation = await ValidateForm_AdmissionApplicationForm(admissionapplication);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_AdmissionApplication(AdmissionApplicationModel admissionapplication)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_AdmissionApplicationForm(AdmissionApplicationModel admissionapplication)
        {
            var errors = new List<string>();
            var validateAdmissionApplication_Rule = ValidateAdmissionApplication_AdmissionApplicationForm(admissionapplication);
            if (!validateAdmissionApplication_Rule.All(v => v.Success))
            {
                errors.AddRange(validateAdmissionApplication_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateAdmissionApplication_AdmissionApplicationForm(AdmissionApplicationModel admissionapplication)
        {
            var validations = new List<ValidationModel>();
                if (admissionapplication.Applicantemail.Contains("@"))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "ApplicantEmail" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Email: Applicant Email must be valid.", Success = false, FieldName = "ApplicantEmail" });
                }
                if ((admissionapplication.Qualifyingpercent <= 100m))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "QualifyingPercent" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "12th / Qualifying Exam (%): Qualifying percentage cannot exceed 100%.", Success = false, FieldName = "QualifyingPercent" });
                }
            return validations;
        }

        }
    }
