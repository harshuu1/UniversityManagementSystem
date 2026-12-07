using Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace DTOs.RestPullIntegration
{
    public class RestPullIntegrationHeaderDto
    {
        /// <summary> The unique ID of RestPullIntegration.</summary>
        public int ID { get; set; }

        /// <summary> The Name of RestPullIntegration.</summary>
        public string? Name { get; set; } 

        /// <summary> The Description of RestPullIntegration.</summary>
        public string? Description { get; set; }

        /// <summary> The Entity of RestPullIntegration.</summary>
        public int? Entity { get; set; }

        /// <summary> The AuthenticationType of RestPullIntegration.</summary>
        public AuthenticationType? AuthenticationType { get; set; }

        /// <summary> The APIURL of RestPullIntegration.</summary>
        public string? APIURL { get; set; }

        /// <summary> The ParameterType of RestPullIntegration.</summary>
        public int? ParameterType { get; set; }

        /// <summary> Indicates whether ParameterType is used for Login API.</summary>
        public bool? ParameterTypeForLoginAPI { get; set; }

        /// <summary> The APIKeyName of RestPullIntegration.</summary>
        public string? APIKeyName { get; set; }

        /// <summary> The APIKeyValue of RestPullIntegration.</summary>
        public string? APIKeyValue { get; set; }

        /// <summary> The LoginAPIURL of RestPullIntegration.</summary>
        public string? LoginAPIURL { get; set; }

        /// <summary> The KeyName of Username for authentication.</summary>
        public string? KeyNameOfUserName { get; set; }

        /// <summary> The KeyValue of Username for authentication.</summary>
        public string? KeyValueOfUserName { get; set; }

        /// <summary> The KeyName of Password for authentication.</summary>
        public string? KeyNameOfPassword { get; set; }

        /// <summary> The KeyValue of Password for authentication.</summary>
        public string? KeyValueOfPassword { get; set; }

        /// <summary> The TokenKeyName received after Login API call.</summary>
        public string? TokenKeyNameAfterLogin { get; set; }

        /// <summary> The TokenKeyValue received after Login API call.</summary>
        public string? TokenKeyValueAfterLogin { get; set; }

        /// <summary> The OAuth Token Name.</summary>
        public string? TokenNameOAuth { get; set; }

        /// <summary> The GrantType of OAuth authentication.</summary>
        public string? GrantType { get; set; }

        /// <summary> The AccessTokenURL for OAuth authentication.</summary>
        public string? AccessTokenURL { get; set; }

        /// <summary> The ClientID for OAuth authentication.</summary>
        public string? ClientID { get; set; }

        /// <summary> The Scope for OAuth authentication.</summary>
        public string? Scope { get; set; }

        /// <summary> The ClientSecret for OAuth authentication.</summary>
        public string? ClientSecret { get; set; }

        /// <summary> The ClientAuthentication method.</summary>
        public string? ClientAuthentication { get; set; }

        /// <summary> The OAuthTokenKey used in response.</summary>
        public string? OAuthTokenKey { get; set; }

        /// <summary> The Username for Basic Authentication.</summary>
        public string? BasicAuthUsername { get; set; }

        /// <summary> The Password for Basic Authentication.</summary>
        public string? BasicAuthPassword { get; set; }

        /// <summary> The HTTP verb used for API call.</summary>
        public string? ApiUrlverb { get; set; }

        /// <summary> The Raw API response of RestPullIntegration.</summary>
        public string? RestPullResponse { get; set; }

        /// <summary> The StartDate of RestPullIntegration task.</summary>
        public DateTime? StartDate { get; set; }

        /// <summary> The EndDate of RestPullIntegration task.</summary>
        public DateTime? EndDate { get; set; }

        /// <summary> The RecurrenceRule of RestPullIntegration.</summary>
        public string? RecurrenceRule { get; set; }

        /// <summary> Indicates whether the task is enabled.</summary>
        public bool? TaskEnabled { get; set; }

        /// <summary> The ResponseMode of RestPullIntegration.</summary>
        public ResponseMode? ResponseMode { get; set; }

        /// <summary> The ResponseTemplate of RestPullIntegration.</summary>
        public string? ResponseTemplate { get; set; }

        /// <summary> The JSON file name used for response storage.</summary>
        public string? jsonFileName { get; set; }

        /// <summary> The Request Parameters of RestPullIntegration.</summary>
        public List<RequestParameterDto>? RequestParameters { get; set; }
    }
}
