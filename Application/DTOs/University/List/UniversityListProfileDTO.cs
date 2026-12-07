namespace DTOs.University.List
{
    public class UniversityListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Universitycode
        /// </summary>
        public string? Universitycode { get; set; }

        /// <summary>
        /// Universityname
        /// </summary>
        public string? Universityname { get; set; }

        /// <summary>
        /// Universitytype
        /// </summary>
        public string? Universitytype { get; set; }

        /// <summary>
        /// Establishedyear
        /// </summary>
        public int? Establishedyear { get; set; }

        /// <summary>
        /// Chancellorname
        /// </summary>
        public string? Chancellorname { get; set; }

        /// <summary>
        /// Vicechancellorname
        /// </summary>
        public string? Vicechancellorname { get; set; }

        /// <summary>
        /// Ugcaccreditationid
        /// </summary>
        public string? Ugcaccreditationid { get; set; }

        /// <summary>
        /// Officialemail
        /// </summary>
        public string? Officialemail { get; set; }

        /// <summary>
        /// Isactive
        /// </summary>
        public bool? Isactive { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
