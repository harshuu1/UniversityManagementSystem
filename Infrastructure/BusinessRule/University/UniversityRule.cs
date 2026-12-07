using Entities.Models.University;
using Entities.Models.RuleCriteria;

namespace BusinessRule.University
{
    public class UniversityRule
    {
        public async Task<string> ValidateAllRule(UniversityModel university, string formName)
        {
            var errors = new List<string>();

            if (formName == "UniversityForm")
            {
                var formValidation = await ValidateForm_UniversityForm(university);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_University(UniversityModel university)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_UniversityForm(UniversityModel university)
        {
            var errors = new List<string>();
            var validateUniversity_Rule = ValidateUniversity_UniversityForm(university);
            if (!validateUniversity_Rule.All(v => v.Success))
            {
                errors.AddRange(validateUniversity_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateUniversity_UniversityForm(UniversityModel university)
        {
            var validations = new List<ValidationModel>();
                if ((university.Universitycode != ""))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "UniversityCode" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "University Code: University Code is required.", Success = false, FieldName = "UniversityCode" });
                }
                if (university.Officialemail.Contains("@"))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "OfficialEmail" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Registrar Email: Registrar Email must contain '@'.", Success = false, FieldName = "OfficialEmail" });
                }
            return validations;
        }

        }
    }
