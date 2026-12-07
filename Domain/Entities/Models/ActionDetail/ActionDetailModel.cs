namespace Entities.Models.ActionDetail
{
    public class ActionDetailModel
    {
        /// <summary> The unique ActionName of the ActionDetail.</summary>
        public string? ActionName { get; set; }

        /// <summary> A brief description explaining the purpose or effect of the ActionDetail</summary>
        public string? Description { get; set; }

        /// <summary> The unique name of the ActionDetail.</summary>
        public string? Name { get; set; }

        /// <summary> The unique ActionID of the ActionDetail.</summary>
        public int ActionID { get; set; }

        /// <summary> The unique FieldID of the ActionDetail.</summary>
        public int FieldID { get; set; }

        /// <summary> The unique Value of the ActionDetail.</summary>
        public string? Value { get; set; }

        /// <summary> The unique FormID of the ActionDetail.</summary>
        public int FormID { get; set; }
    }
}
