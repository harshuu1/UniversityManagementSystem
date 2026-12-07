namespace DTOs.ScholarshipScheme.List
{
    public class ScholarshipSchemeListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Schemecode
        /// </summary>
        public string? Schemecode { get; set; }

        /// <summary>
        /// Schemename
        /// </summary>
        public string? Schemename { get; set; }

        /// <summary>
        /// Eligibilitytype
        /// </summary>
        public string? Eligibilitytype { get; set; }

        /// <summary>
        /// Mincgparequired
        /// </summary>
        public decimal? Mincgparequired { get; set; }

        /// <summary>
        /// Maxwaiverpercent
        /// </summary>
        public decimal? Maxwaiverpercent { get; set; }

        /// <summary>
        /// Annualcapamount
        /// </summary>
        public decimal? Annualcapamount { get; set; }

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
