namespace Entities.Models.RuleCriteria
{
    public class ValidationModel
    {
        /// <summary> The failure message returned when validation fails.</summary>
        public string? FailMessage { get; set; }

        /// <summary> The name of the field being validated.</summary>
        public string? FieldName { get; set; }

        /// <summary> Indicates whether the validation was successful.</summary>
        public bool Success { get; set; }
    }
}
