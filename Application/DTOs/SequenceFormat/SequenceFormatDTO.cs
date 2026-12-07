using Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace DTOs.SequenceFormat
{
    public class SequenceFormatDTO
    {
        public int Id { get; set; }
        /// <summary> The unique name of the SequenceFormat.</summary>
        [Required(ErrorMessage = "Sequence name is required")]
        public string SequenceName { get; set; } = string.Empty;

        public int SequenceType { get; set; }

        /// <summary>The prefix added before the generated sequence number.</summary>
        public string FormatPrefix { get; set; } = string.Empty;

        /// <summary>The current running counter value for the sequence.</summary>
        [Required(ErrorMessage = "Sequential counter is required")]
        public int SequentialCounter { get; set; }

        /// <summary>The starting value for the sequence.</summary>
        [Required(ErrorMessage = "Start value is required")]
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
    }
}
