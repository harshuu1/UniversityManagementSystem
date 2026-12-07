using Entities.Models.AttendanceRecord;
using Entities.Models.RuleCriteria;

namespace BusinessRule.AttendanceRecord
{
    public class AttendanceRecordRule
    {
        public async Task<string> ValidateAllRule(AttendanceRecordModel attendancerecord, string formName)
        {
            var errors = new List<string>();

            if (formName == "AttendanceRecordForm")
            {
                var formValidation = await ValidateForm_AttendanceRecordForm(attendancerecord);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_AttendanceRecord(AttendanceRecordModel attendancerecord)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_AttendanceRecordForm(AttendanceRecordModel attendancerecord)
        {
            var errors = new List<string>();
            var validateAttendanceRecord_Rule = ValidateAttendanceRecord_AttendanceRecordForm(attendancerecord);
            if (!validateAttendanceRecord_Rule.All(v => v.Success))
            {
                errors.AddRange(validateAttendanceRecord_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateAttendanceRecord_AttendanceRecordForm(AttendanceRecordModel attendancerecord)
        {
            var validations = new List<ValidationModel>();
                if ((attendancerecord.Conductedclasses > 0))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "ConductedClasses" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Classes Conducted: Conducted Classes must be greater than zero.", Success = false, FieldName = "ConductedClasses" });
                }
            return validations;
        }

        }
    }
