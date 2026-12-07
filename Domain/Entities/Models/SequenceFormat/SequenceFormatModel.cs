using Entities.Enums;

namespace Entities.Models.SequenceFormat
{
    public class SequenceFormatModel:CommonFields
    {
        /// <summary> The unique id of the SequenceFormat.</summary>
        public int Id { get; set; }
        /// <summary> The unique name of the SequenceFormat.</summary>
        public string SequenceName { get; set; } = string.Empty;
        /// <summary>The prefix added before the generated sequence number.</summary>
        public int SequenceType { get; set; }
        public string FormatPrefix { get; set; } = string.Empty;
        /// <summary>The current running counter value for the sequence.</summary>
        public int SequentialCounter { get; set; }
        /// <summary>The starting value for the sequence.</summary>
        public int StartValue { get; set; }
        /// <summary>The suffix added after the generated sequence number.</summary>
        public string FormatSuffix { get; set; } = string.Empty;
        /// <summary>The character used for padding the numeric sequence.</summary>
        public string PaddingCharacter { get; set; } = string.Empty;
        /// <summary>The required length for the padded numeric part.</summary>
        public int? PaddingCharacterLength { get; set; }
        /// <summary>Indicates whether the year should be added to the prefix.</summary>
        public bool AddYearPrefix { get; set; }
        /// <summary>Indicates whether the counter resets when the year changes.</summary>
        public bool ResetWhenYearChanges { get; set; }
        public int? LastGeneratedYear { get; set; }
    }
}
