using Entities.Enums;

namespace Entities.Models.RestPullIntegration
{
    /// <summary>
    /// Represents the header configuration for a REST Pull Integration.
    /// This model contains all the settings needed to configure API connections, authentication, and scheduling.
    /// </summary>
    public class RestPullIntegrationHeaderModel:CommonFields
    {
        /// <summary>
        /// The unique identifier for this REST Pull Integration configuration.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// The name of the integration. 
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Optional description of what this integration does or its purpose.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// The type of authentication to use (e.g., None, ApiKey, BasicAuth, OAuth2).
        /// </summary>
        public AuthenticationType? AuthenticationType { get; set; }

        /// <summary>
        /// The base URL of the REST API endpoint to pull data from.
        /// </summary>
        public string? APIURL { get; set; }

        /// <summary>
        /// Indicates whether the login API uses parameters (true) or bearer token (false).
        /// </summary>
        public bool? ParameterTypeForLoginAPI { get; set; }

        /// <summary>
        /// The type of parameter format for API requests (0=Query, 1=FormData, 2=RawJSON, etc.).
        /// </summary>
        public int? ParameterType { get; set; }

        /// <summary>
        /// The header name for API key authentication (e.g., "X-API-Key", "Authorization").
        /// </summary>
        public string? APIKeyName { get; set; }

        /// <summary>
        /// The actual API key value for authentication.
        /// </summary>
        public string? APIKeyValue { get; set; }

        /// <summary>
        /// The URL endpoint used to obtain authentication tokens via login credentials.
        /// </summary>
        public string? LoginAPIURL { get; set; }

        /// <summary>
        /// The parameter key name for username in login API requests (e.g., "username", "user_name").
        /// </summary>
        public string? KeyNameOfUserName { get; set; }

        /// <summary>
        /// The actual username value to use for authentication.
        /// </summary>
        public string? KeyValueOfUserName { get; set; }

        /// <summary>
        /// The parameter key name for password in login API requests (e.g., "password", "pwd").
        /// </summary>
        public string? KeyNameOfPassword { get; set; }

        /// <summary>
        /// The actual password value to use for authentication.
        /// </summary>
        public string? KeyValueOfPassword { get; set; }

        /// <summary>
        /// The key name in the login response that contains the authentication token.
        /// </summary>
        public string? TokenKeyNameAfterLogin { get; set; }

        /// <summary>
        /// The value of the token extracted from the login response.
        /// </summary>
        public string? TokenKeyValueAfterLogin { get; set; }

        /// <summary>
        /// The name of the OAuth token parameter (e.g., "access_token", "token").
        /// </summary>
        public string? TokenNameOAuth { get; set; }

        /// <summary>
        /// The OAuth 2.0 grant type (e.g., "client_credentials", "password", "authorization_code").
        /// </summary>
        public string? GrantType { get; set; }

        /// <summary>
        /// The URL endpoint to request access tokens from in OAuth 2.0 flow.
        /// </summary>
        public string? AccessTokenURL { get; set; }

        /// <summary>
        /// The OAuth 2.0 client ID provided by the API provider.
        /// </summary>
        public string? ClientID { get; set; }

        /// <summary>
        /// The OAuth 2.0 client secret for authenticating the application.
        /// </summary>
        public string? ClientSecret { get; set; }

        /// <summary>
        /// The scope of permissions requested in OAuth 2.0 (e.g., "read write delete").
        /// </summary>
        public string? Scope { get; set; }

        /// <summary>
        /// The client authentication method for OAuth 2.0 (e.g., "client_secret_basic", "client_secret_post").
        /// </summary>
        public string? ClientAuthentication { get; set; }

        /// <summary>
        /// The key name in the OAuth response containing the access token.
        /// </summary>
        public string? OAuthTokenKey { get; set; }

        /// <summary>
        /// Indicates whether this integration task is enabled and should run.
        /// </summary>
        public bool? TaskEnabled { get; set; }

        /// <summary>
        /// The date when this integration should start running.
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// The date when this integration should stop running.
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// The recurrence rule for scheduling this integration.
        /// </summary>
        public string? RecurrenceRule { get; set; }

        /// <summary>
        /// Additional recurrence rule for processing logic.
        /// </summary>
        public string? RecurrenceRuleForProcess { get; set; }

        /// <summary>
        /// The ID of the entity that this integration pulls data into.
        /// </summary>
        public int? Entity { get; set; }

        /// <summary>
        /// The name of the entity.
        /// </summary>
        public string? EntityName { get; set; }

        /// <summary>
        /// The JSON response from the last API call for validation or testing purposes.
        /// </summary>
        public string? RestPullResponse { get; set; }

        ///// <summary>
        ///// The user ID of who created this integration.
        ///// </summary>
        //public int? CreatedBy { get; set; }

        ///// <summary>
        ///// The date when this integration was created.
        ///// </summary>
        //public DateTime? CreatedDate { get; set; }

        ///// <summary>
        ///// The user ID of who last modified this integration.
        ///// </summary>
        //public int? ModifiedBy { get; set; }

        ///// <summary>
        ///// The date when this integration was last modified.
        ///// </summary>
        //public DateTime? ModifiedDate { get; set; }

        /// <summary>
        /// The date and time when this integration was last executed.
        /// </summary>
        public DateTime? LastRun { get; set; }

        /// <summary>
        /// The username for basic HTTP authentication.
        /// </summary>
        public string? BasicAuthUsername { get; set; }

        /// <summary>
        /// The password for basic HTTP authentication.
        /// </summary>
        public string? BasicAuthPassword { get; set; }

        /// <summary>
        /// A template for tokenized request body with variable placeholders.
        /// </summary>
        public string? TokenizedRequestTemplate { get; set; }

        /// <summary>
        /// The HTTP verb/method to use for API requests (e.g., "GET", "POST", "PUT", "DELETE").
        /// </summary>
        public string? ApiUrlverb { get; set; }

        /// <summary>
        /// Indicates whether the API uses GraphQL instead of REST.
        /// </summary>
        public bool IsGraphQL { get; set; }

        /// <summary>
        /// Edit Time jsonFileName Fetch..
        /// </summary>
        public string? jsonFileName { get; set; }


        /// <summary>
        /// Indicates whether the API should be dynamically validated during configuration.
        /// </summary>
        public bool ValidateApi { get; set; } = false;

        /// <summary>
        /// Indicates whether API validation should be skipped.
        /// </summary>
        public bool? SkipApiValidation { get; set; }

        /// <summary>
        /// The response handling mode.
        /// </summary>
        public ResponseMode? ResponseMode { get; set; }

        /// <summary>
        /// A manual template for API response data.
        /// </summary>
        public string? ResponseTemplate { get; set; }

        /// <summary>
        /// Collection of request parameters (query, headers, body, etc.) for this integration.
        /// </summary>
        public List<RequestParameter>? RequestParameters { get; set; }
    }

    /// <summary>
    /// Represents an individual request parameter for the REST API call.
    /// Parameters can be of different types: query , header, or body.
    /// </summary>
    public class RequestParameter:CommonFields
    {
        /// <summary>
        /// The unique identifier for this request parameter.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// The ID of the parent REST Pull Integration header this parameter belongs to.
        /// </summary>
        public int HeaderID { get; set; }

        /// <summary>
        /// The location of the parameter (e.g., "Query", "Path", "Header", "Body", "Body-Raw", "Body-GraphQL", "Body-Form").
        /// </summary>
        public string? ParameterType { get; set; }

        /// <summary>
        /// The name of the parameter (e.g., "api_key", "page", "limit").
        /// </summary>
        public string? ParameterName { get; set; }

        /// <summary>
        /// The value of the parameter. Can be static or contain tokens for replacement.
        /// </summary>
        public string? ParameterValue { get; set; }

        /// <summary>
        /// The request format type (e.g., "none", "form-data", "x-www-form-urlencoded", "raw", "binary", "graphql").
        /// </summary>
        public string? RequestParameterType { get; set; }

        /// <summary>
        /// The data type of the parameter value (e.g., "Text", "Number", "Boolean", "JSON", "XML", "HTML").
        /// </summary>
        public string? DataType { get; set; }

        /// <summary>
        /// Indicates whether this parameter is required for the API call.
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// The order in which this parameter should appear in the request (for sorting/ordering).
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        ///  Description of what this parameter does or its purpose.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// The GraphQL query string (GraphQL parameter).
        /// </summary>
        public string? GraphQLQuery { get; set; }

        /// <summary>
        /// Variables to pass with the GraphQL query.
        /// </summary>
        public string? GraphQLVariables { get; set; }

        /// <summary>
        /// The date/time format for this parameter if it's a date type.
        /// </summary>
        public string? DateType { get; set; }

        /// <summary>
        /// An offset value for pagination or date calculations.
        /// </summary>
        public int Offset { get; set; }

        /// <summary>
        /// The type of raw body content (e.g., JSON, XML, Plain Text).
        /// </summary>
        public RawBodyType? RawBodyType { get; set; }
    }

    /// <summary>
    /// Response model for authentication validation operations.
    /// Contains the result and details of attempting to authenticate with the configured API.
    /// </summary>
    public class AuthenticationValidationResponse
    {
        /// <summary>
        /// Indicates whether the authentication was successful.
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        ///  message about the authentication result.
        /// </summary>
        public string? Message { get; set; }

        /// <summary>
        /// The raw response object from the API.
        /// </summary>
        public object? ApiResponse { get; set; }

        /// <summary>
        /// Detailed error information if authentication failed.
        /// </summary>
        public string? ErrorDetails { get; set; }

        /// <summary>
        /// The HTTP status code returned by the API.
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// Parsed JSON data from the API response.
        /// </summary>
        public Newtonsoft.Json.Linq.JToken? Data { get; set; }

        /// <summary>
        /// The complete raw response body as a string.
        /// </summary>
        public string? RawResponse { get; set; }
    }
}