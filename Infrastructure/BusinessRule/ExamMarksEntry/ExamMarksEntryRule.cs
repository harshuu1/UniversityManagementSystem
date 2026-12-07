using Entities.Models.ExamMarksEntry;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ExamMarksEntry
{
    public class ExamMarksEntryRule
    {
        public async Task<string> ValidateAllRule(ExamMarksEntryModel exammarksentry, string formName)
        {
            var errors = new List<string>();

            if (formName == "ExamMarksEntryForm")
            {
                var formValidation = await ValidateForm_ExamMarksEntryForm(exammarksentry);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ExamMarksEntry(ExamMarksEntryModel exammarksentry)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_ExamMarksEntryForm(ExamMarksEntryModel exammarksentry)
        {
            var errors = new List<string>();
            var validateExamMarksEntry_Rule = ValidateExamMarksEntry_ExamMarksEntryForm(exammarksentry);
            if (!validateExamMarksEntry_Rule.All(v => v.Success))
            {
                errors.AddRange(validateExamMarksEntry_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateExamMarksEntry_ExamMarksEntryForm(ExamMarksEntryModel exammarksentry)
        {
            var validations = new List<ValidationModel>();
                if ((exammarksentry.Internalmarks <= 40m))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "InternalMarks" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Internal Marks (Max 40): Internal Marks cannot exceed 40.", Success = false, FieldName = "InternalMarks" });
                }
                if ((exammarksentry.Externalmarks <= 60m))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "ExternalMarks" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "External Exam Marks (Max 60): External Marks cannot exceed 60.", Success = false, FieldName = "ExternalMarks" });
                }
            return validations;
        }

        }
    }
