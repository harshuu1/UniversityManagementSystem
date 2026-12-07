using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models.RestPushIntegration
{
    public class TaskStatusModel
    {
        /// Primary key identifier of the integration task status record.
        public int ID { get; set; }

        /// Foreign key reference to the Integration master record.
        public int IntegrationID { get; set; }
        /// Foreign key reference to the Integration master record Name.
        public string? IntegrationName { get; set; }

        /// Current runtime when the integration task was executed.
   
        public DateTime? Integration_Runtime { get; set; }

        /// Last successful or failed execution time of the integration.
   
        public DateTime? Integration_Last_Runtime { get; set; }

        /// Status of the last integration run (e.g., Success, Failed).
     
        public string? Integration_Last_Run_Status { get; set; }

        /// Status of the last integration run (e.g., Success, Failed).
        public string? StatusName { get; set; }

        /// Status of the last integration run (e.g., Success, Failed).
        public string? LogMessage { get; set; }

        /// Indicates whether the integration task was executed.

        public bool Executed { get; set; }

        /// Type of integration (e.g., REST Push, File Import).
        public string? IntegrationType { get; set; }
    }
}
