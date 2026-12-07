using Entities.Models.AcademicSubject;
using Entities.Models.RuleCriteria;

namespace BusinessRule.AcademicSubject
{
    public class AcademicSubjectRule
    {
        public async Task<string> ValidateAllRule(AcademicSubjectModel academicsubject, string formName)
        {
            var errors = new List<string>();

            if (formName == "AcademicSubjectForm")
            {
                var formValidation = await ValidateForm_AcademicSubjectForm(academicsubject);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_AcademicSubject(AcademicSubjectModel academicsubject)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_AcademicSubjectForm(AcademicSubjectModel academicsubject)
        {
            var errors = new List<string>();
            var validateAcademicSubject_Rule = ValidateAcademicSubject_AcademicSubjectForm(academicsubject);
            if (!validateAcademicSubject_Rule.All(v => v.Success))
            {
                errors.AddRange(validateAcademicSubject_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateAcademicSubject_AcademicSubjectForm(AcademicSubjectModel academicsubject)
        {
            var validations = new List<ValidationModel>();
                if ((academicsubject.Credits > 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "Credits" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Credits: Subject Credits must be greater than zero.", Success = false, FieldName = "Credits" });
                }
            return validations;
        }

        }
    }
