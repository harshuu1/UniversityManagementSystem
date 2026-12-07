using System.ComponentModel.DataAnnotations;

namespace Entities.Models.RuleCriteria
{
    public class RuleCriteriaModel
    {
        /// <summary> The RuleId associated with the rule definition.</summary>
        public int RuleId { get; set; } // Foreign Key to RuleDefine

        /// <summary> The FieldId used in rule evaluation.</summary>
        public string? FieldId { get; set; }

        /// <summary> The operator used for rule comparison.</summary>
        public string? Operator { get; set; }

        /// <summary> The value used to evaluate the rule condition.</summary>
        [Required]
        public string? FieldValue { get; set; }

        /// <summary> The failure message displayed when the rule condition fails.</summary>
        public string? FailMessage { get; set; }

        /// <summary> The name of the rule.</summary>
        public string? RuleName { get; set; }

        /// <summary> The field name associated with the rule.</summary>
        public string? FieldName { get; set; }

        /// <summary> The ConditionalId used for rule grouping or logic.</summary>
        public int ConditionalId { get; set; }
    }
}
