using Entities.Enums;

namespace Entities.Models.RestPushIntegration
{
    /// <summary>
    /// Represents the header configuration for a REST Push Integration.
    /// This model contains all the settings needed to configure API connections, authentication, and scheduling.
    /// </summary>
    public class RestPushIntegrationFrameworkHeaderModel : CommonFields
    {
        /// <summary> The unique identifier for this REST Push Integration configuration. </summary>
        public int ID { get; set; }

        /// <summary> The name of the integration. </summary>
        public required string Name { get; set; }

        /// <summary> Optional description of what this integration does or its purpose. </summary>
        public string? Description { get; set; }

        /// <summary> The type of authentication to use (e.g., None, ApiKey, BasicAuth, OAuth). </summary>
        public AuthenticationType? AuthenticationType { get; set; }

        /// <summary> The base URL of the REST API endpoint to push data from. </summary>
        public string? APIURL { get; set; }

        /// <summary> The header name for API key authentication (e.g., "X-API-Key", "Authorization"). </summary>
        public string? APIKeyName { get; set; }

        /// <summary> The type of parameter format for API requests (Header, Query Parameter). </summary>
        public int? ParameterType { get; set; }

        /// <summary> The actual API key value for authentication. </summary>
        public string? APIKeyValue { get; set; }

        /// <summary> The URL endpoint used to obtain authentication tokens via login credentials. </summary>
        public string? LoginAPIURL { get; set; }

        /// <summary> The parameter key name for username in login API requests (e.g., "username", "user_name"). </summary>
        public string? KeyNameOfUserName { get; set; }

        /// <summary> The actual username value to use for authentication. </summary>
        public string? KeyValueOfUserName { get; set; }

        /// <summary> The parameter key name for password in login API requests (e.g., "password", "pwd"). </summary>
        public string? KeyNameOfPassword { get; set; }

        /// <summary> The actual password value to use for authentication. </summary>
        public string? KeyValueOfPassword { get; set; }

        /// <summary>The key name in the login response that contains the authentication token. </summary>
        public string? TokenKeyNameAfterLogin { get; set; }

        /// <summary> The name of the OAuth token parameter (e.g., "access_token", "token"). </summary>
        public string? TokenNameOAuth { get; set; }

        /// <summary> The OAuth 2.0 grant type (e.g., "client_credentials", "password", "authorization_code"). </summary>
        public string? GrantType { get; set; }

        /// <summary>Edit Time jsonFileName Fetch.. </summary>
        public string? jsonFileName { get; set; }

        /// <summary> The URL endpoint to request access tokens from in OAuth 2.0 flow. </summary>
        public string? AccessTokenURL { get; set; }

        /// <summary> The OAuth 2.0 client ID provided by the API provider. </summary>
        public string? ClientID { get; set; }

        /// <summary> The scope of permissions requested in OAuth 2.0 (e.g., "read write delete"). </summary>
        public string? Scope { get; set; }

        /// <summary> The OAuth 2.0 client secret for authenticating the application. </summary>
        public string? ClientSecret { get; set; }

        /// <summary> The client authentication method for OAuth 2.0 (e.g., "client_secret_basic", "client_secret_post"). </summary>
        public string? ClientAuthentication { get; set; }

        /// <summary> The ID of the entity that this integration push data from. </summary>
        public int? Entity { get; set; }

        /// <summary> The key name in the OAuth response containing the access token. </summary>
        public string? OAuthTokenKey { get; set; }

        /// <summary> Indicates whether this integration task is enabled and should run. </summary>
        public bool? TaskEnabled { get; set; }

        /// <summary> The date when this integration should start running. </summary>
        public DateTime? StartDate { get; set; }

        /// <summary> The date when this integration should stop running. </summary>
        public DateTime? EndDate { get; set; }

        /// <summary> The recurrence rule for scheduling this integration. </summary>
        public string? RecurrenceRule { get; set; }

        /// <summary> The username for basic HTTP authentication. </summary>
        public string? BasicAuthUsername { get; set; }

        /// <summary> The password for basic HTTP authentication. </summary>
        public string? BasicAuthPassword { get; set; }

        /// <summary> Additional recurrence rule for processing logic. </summary>
        public string? RecurrenceRuleForProcess { get; set; }

        /// <summary>
        /// Specifies the optional SQL filter condition applied to the REST Push API query.
        /// This allows narrowing down the data returned by applying WHERE-clause style filters.
        /// </summary>
        public string? FilterQuery { get; set; }

        /// <summary> The name of the entity. </summary>
        public string? EntityName { get; set; }

        /// <summary> The HTTP verb/method to use for API requests (e.g.,"POST", "PUT"). </summary>
        public string? ApiUrlverb { get; set; }

        /// <summary> A manual template for API Request data. </summary>
        public string? RequestJsonTemplate { get; set; }

        /// <summary> The date and time when this integration was last executed. </summary>
        public DateTime? LastRun { get; set; }
       
    }

    /// <summary>
    /// Represents an individual request parameter for the REST API call.
    /// Parameters can be of different types: query , header, or body.
    /// </summary>
    public class RESTPushIntegrationRequestParametersModel : CommonFields
    {
        /// <summary> The unique identifier for this request parameter. </summary>
        public int ID { get; set; }

        /// <summary> The ID of the parent REST Push Integration header this parameter belongs to. </summary>
        public int HeaderID { get; set; }

        /// <summary> The location of the parameter (e.g., "Query", "Path", "Header", "Body", "Body-Raw", "Body-GraphQL", "Body-Form").
        /// </summary>
        public string? ParameterType { get; set; }

        /// <summary> The name of the parameter (e.g., "api_key", "page", "limit"). </summary>
        public string? ParameterName { get; set; }

        /// <summary> The value of the parameter. Can be static or contain tokens for replacement. </summary>
        public string? ParameterValue { get; set; }

        /// <summary> The request format type (e.g., "none", "form-data", "x-www-form-urlencoded", "raw", "binary", "graphql"). </summary>
        public string? RequestParameterType { get; set; }

        /// <summary> The data type of the parameter value (e.g., "Text", "Number", "Boolean", "JSON", "XML", "HTML"). </summary>
        public string? DataType { get; set; }

        /// <summary> Indicates whether this parameter is required for the API call. </summary>
        public bool IsRequired { get; set; }

        /// <summary> The order in which this parameter should appear in the request (for sorting/ordering). </summary>
        public int SortOrder { get; set; }

        /// <summary>  Description of what this parameter does or its purpose. </summary>
        public string? Description { get; set; }

        /// <summary> The GraphQL query string (GraphQL parameter). </summary>
        public string? GraphQLQuery { get; set; }

        /// <summary> Variables to pass with the GraphQL query. </summary>
        public string? GraphQLVariables { get; set; }

        /// <summary> The type of raw body content (e.g., JSON, XML, Plain Text). </summary>
        public RawBodyType? RawBodyType { get; set; }

        /// <summary> The date/time format for this parameter if it's a date type. </summary>
        public string? DateType { get; set; }

        /// <summary> An offset value for pagination or date calculations. </summary>
        public int Offset { get; set; }
    }

    /// <summary>
    /// Represents the detail configuration model for REST Push Integration field mappings.
    /// This model stores mapping relationships between REST API request fields and database table fields.
    /// </summary>
    public class RestPushIntegrationFrameworkDetailModel : CommonFields
    {

        /// <summary> the unique identifier for the REST push integration detail record. </summary>
        public int ID { get; set; }

        /// <summary> the foreign key reference to the parent RestPushIntegrationHeader record. </summary>
        public int HeaderID { get; set; }

        /// <summary> field identifier from the detail (child) table for mapping. </summary>
        public int? DetailFieldID { get; set; }

        /// <summary>
        /// Gets or sets the name of the detail object associated with this record.
        /// </summary>
        public string? DetailObjectName { get; set; }

        /// <summary> the identifier of the detail (child) table in the database schema. </summary>
        public int? DetailEntityId { get; set; }

        /// <summary> the list of detail entity identifiers for multi-entity mapping scenarios. </summary>
        public List<int>? DetailEntityCollection { get; set; }

        /// <summary> the list of detail query identifiers for multi-query mapping scenarios. </summary>
        public List<int>? DetailQueryCollection { get; set; }

        /// <summary> the field name from the REST API request JSON that will be mapped to database fields. </summary>
        public string? RequestParam { get; set; }

        /// <summary> the entity identifier representing the header (parent) table in the database. </summary>
        public int? Entity { get; set; }

        /// <summary> Gets or sets the reference ID of the associated header table field. </summary>
        public int? HeaderFieldID { get; set; }

        /// <summary> The identifier of the parent query associated with this detail query. </summary>
        public int? ParentqueryId { get; set; }

        /// <summary> Gets or sets the ID of the query used for retrieving detail data. </summary>
        public int? QueryID { get; set; }

        /// <summary> Gets or sets the name of the field selected from the query. </summary>
        public string? QueryFieldName { get; set; }

        /// <summary>
        /// Specifies the optional SQL filter condition applied to the REST Push API query.
        /// This allows narrowing down the data returned by applying WHERE-clause style filters.
        /// </summary>
        public string? FilterQuery { get; set; }

        /// <summary> Gets or sets the name of the associated header field. </summary>
        public string? HeaderFieldName { get; set; }

        /// <summary> Gets or sets the table field name to be mapped in the detail configuration. </summary>
        public string? TableFieldName { get; set; }

        /// <summary> the unique identifier for the field definition in the database schema. </summary>
       public int? FieldId { get; set; }

        /// <summary>  the display name of the entity for UI purposes.</summary>
        public string? EntityName { get; set; }

        /// <summary> the name of the field in the detail (child) database table. </summary>
        public string? DetailFieldName { get; set; }

        /// <summary> The display name of the detail (child) query. </summary>
        public string? DetailQueryName { get; set; }

        /// <summary> the name of the Query. </summary>
        public string? QueryName { get; set; }

        /// <summary>  the name of the detail (child) table in the database. </summary>
        public string? DetailTableName { get; set; }

        /// <summary> the identifier of the detail (child) table in the database schema.
        /// </summary>
        public int? DetailTableId { get; set; }

        /// <summary> The field name used in the detail query for mapping data.</summary>
        public string? DetailQueryFieldName { get; set; }

        /// <summary> The unique identifier of the detail (child) query. </summary>
        public int? DetailQueryID { get; set; }

    }
}


