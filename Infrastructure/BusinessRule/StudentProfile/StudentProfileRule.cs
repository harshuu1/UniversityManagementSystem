using Entities.Models.StudentProfile;
using Entities.Models.RuleCriteria;

namespace BusinessRule.StudentProfile
{
    public class StudentProfileRule
    {
        public async Task<string> ValidateAllRule(StudentProfileModel studentprofile, string formName)
        {
            var errors = new List<string>();

            if (formName == "StudentProfileForm")
            {
                var formValidation = await ValidateForm_StudentProfileForm(studentprofile);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_StudentProfile(StudentProfileModel studentprofile)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_StudentProfileForm(StudentProfileModel studentprofile)
        {
            var errors = new List<string>();
            var validateStudentProfile_Rule = ValidateStudentProfile_StudentProfileForm(studentprofile);
            if (!validateStudentProfile_Rule.All(v => v.Success))
            {
                errors.AddRange(validateStudentProfile_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateStudentProfile_StudentProfileForm(StudentProfileModel studentprofile)
        {
            var validations = new List<ValidationModel>();
                if ((studentprofile.Currentsemester > 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "CurrentSemester" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Current Semester: Current Semester must be at least 1.", Success = false, FieldName = "CurrentSemester" });
                }
                if (studentprofile.Email.Contains("@"))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "Email" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "University Email: Student Email must contain '@'.", Success = false, FieldName = "Email" });
                }
            return validations;
        }

        }
    }
