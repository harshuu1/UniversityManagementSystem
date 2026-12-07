using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImporterIntegrationFrameworkApp
{
    [Flags]
    public enum IntegrationType
    {
        File = 1,
        XmlFile = 2,
        RestGet = 4,
        RestPush = 8,
        Soap = 128,
    }
    public static class IntegrationTypeHelper
    {
        // Set to whatever these mappings are in the data store
        // This is not required if we stored the string value of the enumeration directly using enumValue.ToString(), instead of a mapped string
        // For example IntegrationType.XmlFile.ToString() returns "XmlFile".
        public static Dictionary<IntegrationType, string> IntegrationTypeDataValueMapping = new Dictionary<IntegrationType, string>
        {
            { IntegrationType.File, "1" },
            { IntegrationType.RestGet, "2" },
            { IntegrationType.RestPush, "3" },
            { IntegrationType.XmlFile, "4" }
            //{ IntegrationType.Soap, "Soap Integration" },
        };
    }
    public class CommonIntegrationData
    {
        public string strConnection { get; set; }
        public int IntegrationFrameworkHeaderID { get; set; }
        public string strCustomerID { get; set; }

        public int HeaderID { get; set; }
    }




    
}
