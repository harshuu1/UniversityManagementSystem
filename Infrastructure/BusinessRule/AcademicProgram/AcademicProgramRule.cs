using Entities.Models.AcademicProgram;
using Entities.Models.RuleCriteria;

namespace BusinessRule.AcademicProgram
{
    public class AcademicProgramRule
    {
        public async Task<string> ValidateAllRule(AcademicProgramModel academicprogram, string formName)
        {
            var errors = new List<string>();

            if (formName == "AcademicProgramForm")
            {
                var formValidation = await ValidateForm_AcademicProgramForm(academicprogram);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_AcademicProgram(AcademicProgramModel academicprogram)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_AcademicProgramForm(AcademicProgramModel academicprogram)
        {
            var errors = new List<string>();
            var validateAcademicProgram_Rule = ValidateAcademicProgram_AcademicProgramForm(academicprogram);
            if (!validateAcademicProgram_Rule.All(v => v.Success))
            {
                errors.AddRange(validateAcademicProgram_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateAcademicProgram_AcademicProgramForm(AcademicProgramModel academicprogram)
        {
            var validations = new List<ValidationModel>();
                if ((academicprogram.Durationsemesters > 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "DurationSemesters" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Duration (Semesters): Duration Semesters must be greater than zero.", Success = false, FieldName = "DurationSemesters" });
                }
            return validations;
        }

        }
    }
