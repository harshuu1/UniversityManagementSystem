using Entities.Models.GradeScaleConfig;
using Entities.Models.RuleCriteria;

namespace BusinessRule.GradeScaleConfig
{
    public class GradeScaleConfigRule
    {
        public async Task<string> ValidateAllRule(GradeScaleConfigModel gradescaleconfig, string formName)
        {
            var errors = new List<string>();

            if (formName == "GradeScaleConfigForm")
            {
                var formValidation = await ValidateForm_GradeScaleConfigForm(gradescaleconfig);
                if (!string.IsNullOrEmpty(formValidation))
                {
                    errors.Add(formValidation);
                }
            }

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_GradeScaleConfig(GradeScaleConfigModel gradescaleconfig)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        private async Task<string> ValidateForm_GradeScaleConfigForm(GradeScaleConfigModel gradescaleconfig)
        {
            var errors = new List<string>();
            var validateGradeScaleConfig_Rule = ValidateGradeScaleConfig_GradeScaleConfigForm(gradescaleconfig);
            if (!validateGradeScaleConfig_Rule.All(v => v.Success))
            {
                errors.AddRange(validateGradeScaleConfig_Rule.Where(e => !e.Success).Select(e => e.FailMessage));
            }
            return errors.Any() ? string.Join(", ", errors) : string.Empty;
        }

        public List<ValidationModel> ValidateGradeScaleConfig_GradeScaleConfigForm(GradeScaleConfigModel gradescaleconfig)
        {
            var validations = new List<ValidationModel>();
                if ((gradescaleconfig.Maxpercentage <= 100m))
                {
                    validations.Add(new ValidationModel { Success = true, FieldName = "MaxPercentage" });
                }
                else
                {
                    validations.Add(new ValidationModel { FailMessage = "Max Percentage (%): Max Percentage cannot exceed 100%.", Success = false, FieldName = "MaxPercentage" });
                }
            return validations;
        }

        }
    }
