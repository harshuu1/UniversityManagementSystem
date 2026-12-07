using DTOs;
namespace DTOs.TransportPass.CardView
{
    public class TransportPassCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Passnumber
        /// </summary>
        public string Passnumber { get; set; }

        /// <summary>
        /// Routeid
        /// </summary>
        public Int32 Routeid { get; set; }

        /// <summary>
        /// Routeid_TransportRouteIds
        /// </summary>
        public string? Routeid_TransportRouteIds { get; set; }

        /// <summary>
        /// Routeid_TransportRouteIds
        /// </summary>
        public string? Routeid_TransportRoute { get; set; }

        /// <summary>
        /// Studentid
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Studentid_StudentProfileIds
        /// </summary>
        public string? Studentid_StudentProfileIds { get; set; }

        /// <summary>
        /// Studentid_StudentProfileIds
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Boardingstop
        /// </summary>
        public string Boardingstop { get; set; }

        /// <summary>
        /// Validuntil
        /// </summary>
        public DateOnly Validuntil { get; set; }

        /// <summary>
        /// Passbarcode
        /// </summary>
        public string? Passbarcode { get; set; }

        /// <summary>
        /// Passstatus
        /// </summary>
        public string Passstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
