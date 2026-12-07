using Entities.Models.ExamResultRecord;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ExamResultRecord
{
    public class ExamResultRecordRule
    {
        public async Task<string> ValidateAllRule(ExamResultRecordModel examresultrecord, string formName)
        {
            var errors = new List<string>();

            if (formName == "ExamResultRecordForm")
            {
                var formValidation = await ValidateForm_ExamResultRecordForm(examresultrecord);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ExamResultRecord(ExamResultRecordModel examresultrecord)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_ExamResultRecordForm(ExamResultRecordModel examresultrecord)
        {
            var errors = new List<string>();
            var validateExamResultRecord_Rule = ValidateExamResultRecord_ExamResultRecordForm(examresultrecord);
            if (!validateExamResultRecord_Rule.All(v => v.Success))
            {
                errors.AddRange(validateExamResultRecord_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateExamResultRecord_ExamResultRecordForm(ExamResultRecordModel examresultrecord)
        {
            var validations = new List<ValidationModel>();
                if ((examresultrecord.Semestersgpa <= 10m))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "SemesterSgpa" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "SGPA: SGPA cannot exceed 10.00.", Success = false, FieldName = "SemesterSgpa" });
                }
                if ((examresultrecord.Cumulativecgpa <= 10m))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "CumulativeCgpa" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "CGPA: CGPA cannot exceed 10.00.", Success = false, FieldName = "CumulativeCgpa" });
                }
            return validations;
        }

        }
    }
