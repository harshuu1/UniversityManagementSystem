using DTOs;
namespace DTOs.TransportRoute.CardView
{
    public class TransportRouteCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Routecode
        /// </summary>
        public string Routecode { get; set; }

        /// <summary>
        /// Routename
        /// </summary>
        public string Routename { get; set; }

        /// <summary>
        /// Vehicleregno
        /// </summary>
        public string Vehicleregno { get; set; }

        /// <summary>
        /// Drivername
        /// </summary>
        public string Drivername { get; set; }

        /// <summary>
        /// Seatingcapacity
        /// </summary>
        public int Seatingcapacity { get; set; }

        /// <summary>
        /// Semesterpassfee
        /// </summary>
        public decimal Semesterpassfee { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
