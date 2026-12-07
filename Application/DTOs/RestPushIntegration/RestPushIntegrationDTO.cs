using Entities.Enums;

namespace DTOs.RestPushIntegration
{
    public class RestPushIntegrationDTO
    {
        /// <summary> The unique ID of RestPushIntegration.</summary>
        public int ID { get; set; }

        /// <summary> The Name of RestPushIntegration.</summary>
        public string? Name { get; set; }

        /// <summary> The Description of RestPushIntegration.</summary>
        public string? Description { get; set; }

        /// <summary> The AuthenticationType of RestPushIntegration.</summary>
        public AuthenticationType? AuthenticationType { get; set; }

        /// <summary> The APIURL of RestPushIntegration.</summary>
        public string? APIURL { get; set; }

        /// <summary> The APIKeyName of RestPushIntegration.</summary>
        public string? APIKeyName { get; set; }

        /// <summary> The ParameterType of RestPushIntegration.</summary>
        public int? ParameterType { get; set; }

        /// <summary> The APIKeyValue of RestPushIntegration.</summary>
        public string? APIKeyValue { get; set; }

        /// <summary> The LoginAPIURL of RestPushIntegration.</summary>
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

        /// <summary> The OAuth Token Name.</summary>
        public string? TokenNameOAuth { get; set; }

        /// <summary> The GrantType of OAuth authentication.</summary>
        public string? GrantType { get; set; }

        /// <summary> The JSON file name used for request payload.</summary>
        public string? jsonFileName { get; set; }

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

        /// <summary> The Entity of RestPushIntegration.</summary>
        public int? Entity { get; set; }

        /// <summary> The OAuthTokenKey used in API response.</summary>
        public string? OAuthTokenKey { get; set; }

        /// <summary> Indicates whether the task is enabled.</summary>
        public bool? TaskEnabled { get; set; }

        /// <summary> The StartDate of RestPushIntegration task.</summary>
        public DateTime? StartDate { get; set; }

        /// <summary> The EndDate of RestPushIntegration task.</summary>
        public DateTime? EndDate { get; set; }

        /// <summary> The RecurrenceRule of RestPushIntegration.</summary>
        public string? RecurrenceRule { get; set; }

        /// <summary> The Username for Basic Authentication.</summary>
        public string? BasicAuthUsername { get; set; }

        /// <summary> The Password for Basic Authentication.</summary>
        public string? BasicAuthPassword { get; set; }

        /// <summary> The RecurrenceRule used for process execution.</summary>
        public string? RecurrenceRuleForProcess { get; set; }

        /// <summary> The FilterQuery applied to RestPushIntegration.</summary>
        public string? FilterQuery { get; set; }

        /// <summary> The EntityName of RestPushIntegration.</summary>
        public string? EntityName { get; set; }

        /// <summary> The HTTP verb used for API call.</summary>
        public string? ApiUrlverb { get; set; }

        /// <summary> The JSON request template for push integration.</summary>
        public string? RequestJsonTemplate { get; set; }
    }

    public class RequestParameterDTO
    {
        /// <summary> The unique ID of RequestParameter.</summary>
        public int ID { get; set; }

        /// <summary> The HeaderID of RestPushIntegration.</summary>
        public int HeaderID { get; set; }

        /// <summary> The ParameterType of RestPushIntegration.</summary>
        public string? ParameterType { get; set; }

        /// <summary> The ParameterName of RestPushIntegration.</summary>
        public string? ParameterName { get; set; }

        /// <summary> The ParameterValue of RestPushIntegration.</summary>
        public string? ParameterValue { get; set; }

        /// <summary> The RequestParameterType of RestPushIntegration.</summary>
        public string? RequestParameterType { get; set; }

        /// <summary> The Description of RequestParameter.</summary>
        public string? Description { get; set; }

        /// <summary> The GraphQLQuery of RestPushIntegration.</summary>
        public string? GraphQLQuery { get; set; }

        /// <summary> The GraphQLVariables of RestPushIntegration.</summary>
        public string? GraphQLVariables { get; set; }

        /// <summary> The RawBodyType of RestPushIntegration.</summary>
        public RawBodyType? RawBodyType { get; set; }
    }

    public class GetTableIdFromHeaderDTO
    {
        /// <summary> The Entity of RestPushIntegration.</summary>
        public int? Entity { get; set; }

        /// <summary> The QueryID associated with RestPushIntegration.</summary>
        public int? QueryID { get; set; }
    }

    public class PredefinedQueryDto
    {
        /// <summary> The unique ID of predefined query.</summary>
        public int ID { get; set; }

        /// <summary> The Name of predefined query.</summary>
        public string? Name { get; set; }
    }
}
