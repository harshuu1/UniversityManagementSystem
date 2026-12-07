using Application.Modules.RestPullIntegration.Queries;
using Dapper;
using DTOs.RestPullIntegration;
using Entities.Enums;
using Entities.Models.Auth;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.RestPullIntegration;
using Interfaces;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Services;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class RestPullIntegrationRepository(DapperDB.DapperDbContext.DbContext context, UserInfo userInfo) : IRestPullIntegration
    {
        #region MEMBER VARIABLES
        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region Integration CRUD Operations

        #region GET

        public async Task<IEnumerable<RestPullIntegrationHeaderModel>> GetAllIntegrations()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<RestPullIntegrationHeaderModel>(RestPullIntegrationSQLQuery.GetAllHeaders);
        }

        public async Task<RestPullIntegrationHeaderDto?> GetIntegrationById(int id)
        {
            using var connection = _context.CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<RestPullIntegrationHeaderDto>(RestPullIntegrationSQLQuery.GetHeaderById, new { Id = id });

            if (result != null)
            {
                result.KeyValueOfPassword = EncryptionHelper.Decrypt(result.KeyValueOfPassword ?? string.Empty);
                result.BasicAuthPassword = EncryptionHelper.Decrypt(result.BasicAuthPassword ?? string.Empty);
            }

            return result;
        }

        #endregion GET

        #region POST & PUT

        public async Task<int> CreateIntegration(RestPullIntegrationHeaderModel model)
        {
            model.KeyValueOfPassword = EncryptionHelper.Encrypt(model.KeyValueOfPassword ?? "");
            model.BasicAuthPassword = EncryptionHelper.Encrypt(model.BasicAuthPassword ?? "");

            using var connection = _context.CreateConnection();
            return await connection.ExecuteScalarAsync<int>(RestPullIntegrationSQLQuery.InsertHeader, model);
        }

        public async Task<int> UpdateIntegration(int id, RestPullIntegrationHeaderModel integration)
        {
            integration.KeyValueOfPassword = EncryptionHelper.Encrypt(integration.KeyValueOfPassword ?? "");
            integration.BasicAuthPassword = EncryptionHelper.Encrypt(integration.BasicAuthPassword ?? "");

            using var connection = _context.CreateConnection();
            return await connection.ExecuteAsync(RestPullIntegrationSQLQuery.UpdateHeader, integration);
        }

        public async Task<Response> GetPagedListAsyncHeader(Request request)
        {
            string sql = GridQueryBuilder.BuildGetAllQuery(request,RestPullIntegrationSQLQuery.BaseQuery,RestPullIntegrationSQLQuery.CountQuery);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<RestPullIntegrationGridDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);

        }

        #endregion POST & PUT

        #region DELETE

        public async Task<bool> DeleteIntegration(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.ExecuteAsync(
                RestPullIntegrationSQLQuery.DeleteHeader,
                new { Id = id }) > 0;
        }

        #endregion DELETE

        #endregion Integration CRUD Operations

        #region API Validation and Authentication

        public async Task<AuthenticationValidationResponse> ValidateApiBasedOnMode(
     RestPullIntegrationHeaderModel header,
     List<RequestParameter>? parameters = null)
        {
            var response = new AuthenticationValidationResponse();

            try
            {
                // CASE 1: Upload JSON Template Mode (ValidateApi is false)

                if (header.ResponseMode == ResponseMode.Upload || !header.ResponseMode.HasValue)
                {
                    if (string.IsNullOrWhiteSpace(header.ResponseTemplate))
                    {
                        return new AuthenticationValidationResponse
                        {
                            IsValid = false,
                            Message = "Response Template is required when using Upload JSON Template mode.",
                            StatusCode = 400
                        };
                    }

                    try
                    {
                        // Validate JSON format
                        var parsedJson = JToken.Parse(header.ResponseTemplate);
                        response.IsValid = true;
                        response.Message = "JSON template validated successfully.";
                        response.StatusCode = 200;
                        response.ApiResponse = parsedJson;

                        // Store the template in RestPullResponse for later use
                        header.RestPullResponse = header.ResponseTemplate;
                    }
                    catch (JsonReaderException ex)
                    {
                        response.IsValid = false;
                        response.Message = "Invalid JSON format in Response Template.";
                        response.ErrorDetails = ex.Message;
                        response.StatusCode = 400;
                    }

                    return response;
                }

                // CASE 2: Get From API Call Mode (ValidateApi is true)
                if (!header.AuthenticationType.HasValue)
                {
                    header.AuthenticationType = AuthenticationType.NoAuth;
                }

                var authResponse = await ValidateAuthentication(header, parameters);
                if (!authResponse.IsValid)
                    return authResponse;

                // If authentication is valid, use the actual API response
                response.IsValid = true;
                response.Message = header.AuthenticationType == AuthenticationType.NoAuth
                    ? "API validated successfully with live response (No Authentication)."
                    : "API validated successfully with live response.";
                response.StatusCode = 200;
                response.ApiResponse = authResponse.ApiResponse;

                // Store the actual API response
                if (authResponse.ApiResponse != null)
                {
                    if (authResponse.ApiResponse is string jsonString)
                    {
                        header.RestPullResponse = jsonString;
                    }
                    else
                    {
                        header.RestPullResponse = JsonConvert.SerializeObject(
                            authResponse.ApiResponse,
                            Formatting.Indented
                        );
                    }
                }

                return response;
            }
            catch (Exception ex)
            {
                response.IsValid = false;
                response.Message = "Exception occurred during API validation.";
                response.ErrorDetails = ex.Message;
                response.StatusCode = 500;
                return response;
            }
        }

        public async Task<AuthenticationValidationResponse> ValidateAuthentication(
            RestPullIntegrationHeaderModel request,
            List<RequestParameter>? requestParams = null)
        {
            if (requestParams == null && request.ID > 0)
            {
                requestParams = (await GetRequestParametersByHeaderId(request.ID)).ToList();
            }

            var response = new AuthenticationValidationResponse
            {
                IsValid = false,
                Message = "Authentication validation failed",
                StatusCode = 400
            };

            try
            {
                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback =
                    (httpRequestMessage, cert, cetChain, policyErrors) => true;

                using var httpClient = new HttpClient(handler);
                httpClient.Timeout = TimeSpan.FromSeconds(10);

                string apiUrl = request.APIURL ?? string.Empty;
                HttpResponseMessage? httpResponse = null;

                // ---- ADD HEADER PARAMETERS FROM REQUEST PARAMS ----
                if (requestParams != null)
                {
                    var headerParams = requestParams
                        .Where(p => (p.ParameterType?.Equals("Header", StringComparison.OrdinalIgnoreCase) ?? false))
                        .ToList();

                    foreach (var headerParam in headerParams)
                    {
                        if (!string.IsNullOrWhiteSpace(headerParam.ParameterName) &&
                            !string.IsNullOrWhiteSpace(headerParam.ParameterValue))
                        {
                            httpClient.DefaultRequestHeaders.TryAddWithoutValidation(
                                headerParam.ParameterName,
                                headerParam.ParameterValue
                            );
                        }
                    }
                }

                // ---- Authentication Handling ----
                switch (request.AuthenticationType)
                {
                    case AuthenticationType.NoAuth:
                    case null:
                        break;

                    case AuthenticationType.ApiKey:

                        #region API Key

                        if (string.IsNullOrWhiteSpace(request.APIKeyName) ||
                            string.IsNullOrWhiteSpace(request.APIKeyValue))
                        {
                            response.Message = "API Key Name and Value are required";
                            return response;
                        }

                        var parameterType = request.ParameterType ?? 1;
                        if (parameterType == 1) // Header
                            httpClient.DefaultRequestHeaders.Add(request.APIKeyName, request.APIKeyValue);
                        else if (parameterType == 2) // URL
                        {
                            char separator = apiUrl.Contains('?') ? '&' : '?';
                            apiUrl = $"{apiUrl}{separator}{request.APIKeyName}={request.APIKeyValue}";
                        }
                        else
                            httpClient.DefaultRequestHeaders.Add(request.APIKeyName, request.APIKeyValue);
                        break;

                    #endregion API Key

                    case AuthenticationType.UserNamePassword:

                        #region Username/Password

                        if (string.IsNullOrWhiteSpace(request.LoginAPIURL) ||
                            string.IsNullOrWhiteSpace(request.KeyNameOfUserName) ||
                            string.IsNullOrWhiteSpace(request.KeyValueOfUserName) ||
                            string.IsNullOrWhiteSpace(request.KeyNameOfPassword) ||
                            string.IsNullOrWhiteSpace(request.KeyValueOfPassword) ||
                            string.IsNullOrWhiteSpace(request.TokenKeyNameAfterLogin))
                        {
                            response.Message = "All username/password authentication fields are required";
                            return response;
                        }

                        var loginData = new Dictionary<string, string>
                        {
                            [request.KeyNameOfUserName] = request.KeyValueOfUserName,
                            [request.KeyNameOfPassword] = request.KeyValueOfPassword
                        };

                        var loginContent = new StringContent(
                            JsonConvert.SerializeObject(loginData),
                            Encoding.UTF8,
                            "application/json"
                        );
                        var loginResponse = await httpClient.PostAsync(request.LoginAPIURL, loginContent);

                        if (!loginResponse.IsSuccessStatusCode)
                        {
                            response.Message = $"Login failed: {loginResponse.StatusCode} - {loginResponse.ReasonPhrase}";
                            response.StatusCode = (int)loginResponse.StatusCode;
                            response.ErrorDetails = await loginResponse.Content.ReadAsStringAsync();
                            return response;
                        }

                        var loginResponseJson = JsonConvert.DeserializeObject<JObject>(
                            await loginResponse.Content.ReadAsStringAsync()
                        );
                        string? token = null;

                        // Try direct key
                        token = loginResponseJson?[request.TokenKeyNameAfterLogin]?.ToString();

                        // Try nested key like data.token
                        if (string.IsNullOrWhiteSpace(token) && loginResponseJson?["data"] != null)
                        {
                            token = loginResponseJson["data"]?[request.TokenKeyNameAfterLogin]?.ToString();
                        }

                        if (string.IsNullOrWhiteSpace(token))
                        {
                            response.Message = $"Token key '{request.TokenKeyNameAfterLogin}' not found in login response";
                            return response;
                        }

                        httpClient.DefaultRequestHeaders.Authorization =
                            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                        break;

                    #endregion Username/Password

                    case AuthenticationType.OAuth:

                        #region OAuth

                        //  Validate required fields
                        if (string.IsNullOrWhiteSpace(request.AccessTokenURL) ||
                            string.IsNullOrWhiteSpace(request.ClientID) ||
                            string.IsNullOrWhiteSpace(request.ClientSecret) ||
                            string.IsNullOrWhiteSpace(request.GrantType))
                        {
                            response.Message = "All OAuth fields are required (AccessTokenURL, ClientID, ClientSecret, GrantType)";
                            return response;
                        }

                        // Ensure grant type is correct (for server-to-server calls)
                        if (!request.GrantType.Equals("client_credentials", StringComparison.OrdinalIgnoreCase))
                            request.GrantType = "client_credentials";

                        //  Step 1: Build token request parameters
                        var tokenRequestData = new List<KeyValuePair<string, string>>
                {
                    new("grant_type", request.GrantType),
                    new("client_id", request.ClientID),
                    new("client_secret", request.ClientSecret)
                };

                        if (!string.IsNullOrWhiteSpace(request.Scope))
                            tokenRequestData.Add(new KeyValuePair<string, string>("scope", request.Scope));

                        httpClient.DefaultRequestHeaders.Accept.Clear();
                        httpClient.DefaultRequestHeaders.Accept.Add(
                            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json")
                        );

                        //  Step 2: Handle client authentication method
                        string clientAuthMethod = request.ClientAuthentication ?? "Send as Basic Auth header";

                        if (clientAuthMethod == "Send as Basic Auth header")
                        {
                            // Send credentials as Basic Auth header
                            var basicAuthCredentials = Convert.ToBase64String(
                                Encoding.ASCII.GetBytes($"{request.ClientID}:{request.ClientSecret}")
                            );
                            httpClient.DefaultRequestHeaders.Authorization =
                                new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", basicAuthCredentials);

                            // Remove client_secret from body when using Basic Auth
                            tokenRequestData = tokenRequestData.Where(x => x.Key != "client_secret").ToList();
                        }

                        //  Step 3: Request OAuth token
                        var tokenContent = new FormUrlEncodedContent(tokenRequestData);
                        tokenContent.Headers.ContentType =
                            new System.Net.Http.Headers.MediaTypeHeaderValue("application/x-www-form-urlencoded");

                        var tokenResponse = await httpClient.PostAsync(request.AccessTokenURL, tokenContent);
                        var tokenBody = await tokenResponse.Content.ReadAsStringAsync();

                        if (!tokenResponse.IsSuccessStatusCode)
                        {
                            response.Message = $"OAuth token request failed: {tokenResponse.StatusCode} - {tokenResponse.ReasonPhrase}";
                            response.StatusCode = (int)tokenResponse.StatusCode;
                            response.ErrorDetails = tokenBody;
                            return response;
                        }

                        //  Step 4: Extract token
                        JObject? tokenJson;
                        try
                        {
                            tokenJson = JsonConvert.DeserializeObject<JObject>(tokenBody);
                        }
                        catch (JsonReaderException)
                        {
                            var queryParams = System.Web.HttpUtility.ParseQueryString(tokenBody);
                            tokenJson = new JObject();
                            foreach (string key in queryParams.AllKeys)
                            {
                                if (key != null)
                                {
                                    tokenJson[key] = queryParams[key];
                                }
                            }
                        }

                        var accessToken = tokenJson?["access_token"]?.ToString();
                        if (string.IsNullOrWhiteSpace(accessToken))
                        {
                            response.Message = "Access token not found in OAuth response";
                            return response;
                        }

                        //  Step 5: Use the access token for actual API call
                        httpClient.DefaultRequestHeaders.Authorization =
                            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                        if (string.IsNullOrWhiteSpace(request.APIURL))
                        {
                            response.Message = "API URL not provided for data request.";
                            response.StatusCode = 400;
                            return response;
                        }

                        var apiResponse = await httpClient.GetAsync(request.APIURL);
                        var apiResponseBody = await apiResponse.Content.ReadAsStringAsync();

                        // CHANGE THIS PART - PARSE THE JSON PROPERLY:
                        response.StatusCode = (int)apiResponse.StatusCode;
                        response.Message = apiResponse.IsSuccessStatusCode
                            ? "API call successful"
                            : $"API call failed: {apiResponse.StatusCode}";

                        //  Parse the response as JSON object, don't keep it as string
                        if (apiResponse.IsSuccessStatusCode)
                        {
                            try
                            {
                                // Try to parse as JSON
                                response.ApiResponse = TryParseJson(apiResponseBody);
                                response.IsValid = true;
                            }
                            catch (Exception ex)
                            {
                                response.ErrorDetails = ex.Message;
                                response.ApiResponse = new { rawResponse = apiResponseBody };
                            }
                        }
                        else
                        {
                            response.ErrorDetails = apiResponseBody;
                        }

                        break;

                    #endregion OAuth

                    case AuthenticationType.Basic:

                        #region Basic

                        if (string.IsNullOrWhiteSpace(request.BasicAuthUsername) ||
                            string.IsNullOrWhiteSpace(request.BasicAuthPassword))
                        {
                            response.Message = "Basic Auth username and password are required";
                            return response;
                        }

                        var credentials = Convert.ToBase64String(
                            Encoding.ASCII.GetBytes($"{request.BasicAuthUsername}:{request.BasicAuthPassword}")
                        );
                        httpClient.DefaultRequestHeaders.Authorization =
                            new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
                        break;

                    #endregion Basic

                    default:
                        response.Message = "Invalid authentication type";
                        return response;
                }

                // ---- Prepare Request Body ----
                HttpContent? requestContent = null;

                // Get body parameters
                var bodyParams = requestParams?
                    .Where(p => (p.ParameterType?.Equals("Body", StringComparison.OrdinalIgnoreCase) ?? false))
                    .ToList();

                if (bodyParams != null && bodyParams.Any())
                {
                    requestContent = BuildRequestBodyContent(bodyParams, request);
                }

                // ---- DETERMINE HTTP METHOD ----
                var httpMethod = GetHttpMethod(request.ApiUrlverb);

                // ---- SEND REQUEST ----
                if (httpMethod == HttpMethod.Post || httpMethod == HttpMethod.Put ||
                    httpMethod.Method.Equals("PATCH", StringComparison.OrdinalIgnoreCase))
                {
                    // For POST, PUT, PATCH - include body if available
                    if (requestContent != null)
                    {
                        httpResponse = await httpClient.SendAsync(new HttpRequestMessage(httpMethod, apiUrl)
                        {
                            Content = requestContent
                        });
                    }
                    else
                    {
                        // If no body parameters but method requires body, send empty content
                        httpResponse = await httpClient.SendAsync(new HttpRequestMessage(httpMethod, apiUrl)
                        {
                            Content = new StringContent("", Encoding.UTF8, "application/json")
                        });
                    }
                }
                else
                {
                    // For GET, DELETE, HEAD - no body
                    httpResponse = await httpClient.SendAsync(new HttpRequestMessage(httpMethod, apiUrl));
                }

                // ---- Process Response ----
                if (httpResponse != null)
                {
                    response.StatusCode = (int)httpResponse.StatusCode;
                    if (httpResponse.IsSuccessStatusCode)
                    {
                        var responseContent = await httpResponse.Content.ReadAsStringAsync();
                        response.IsValid = true;
                        response.Message = request.AuthenticationType == AuthenticationType.NoAuth
                            ? "API call successful (No Authentication)"
                            : $"{request.AuthenticationType} authentication successful";
                        response.ApiResponse = TryParseJson(responseContent);
                    }
                    else
                    {
                        response.Message = $"{request.AuthenticationType} authentication failed: {httpResponse.StatusCode} - {httpResponse.ReasonPhrase}";
                        response.ErrorDetails = await httpResponse.Content.ReadAsStringAsync();
                    }
                }
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                response.Message = "Request timeout - API did not respond within 10 seconds";
                response.StatusCode = 408;
            }
            catch (HttpRequestException ex)
            {
                response.Message = "Network error occurred";
                response.ErrorDetails = ex.Message;
                response.StatusCode = 500;
            }
            catch (Exception ex)
            {
                response.Message = "Unexpected error during authentication validation";
                response.ErrorDetails = ex.Message;
                response.StatusCode = 500;
            }

            return response;
        }

        // Helper method to build request body content
        private HttpContent? BuildRequestBodyContent(List<RequestParameter> bodyParams, RestPullIntegrationHeaderModel request)
        {
            try
            {
                // Group by request parameter type
                var formDataParams = bodyParams.Where(p =>
                    p.RequestParameterType?.Equals("form-data", StringComparison.OrdinalIgnoreCase) ?? false).ToList();

                var urlEncodedParams = bodyParams.Where(p =>
                    p.RequestParameterType?.Equals("x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase) ?? false).ToList();

                var rawParams = bodyParams.Where(p =>
                    p.RequestParameterType?.Equals("raw", StringComparison.OrdinalIgnoreCase) ?? false).ToList();

                var graphqlParams = bodyParams.Where(p =>
                    p.RequestParameterType?.Equals("graphql", StringComparison.OrdinalIgnoreCase) ?? false).ToList();

                // Handle Form Data
                if (formDataParams.Any())
                {
                    var formData = new MultipartFormDataContent();
                    foreach (var param in formDataParams)
                    {
                        if (!string.IsNullOrWhiteSpace(param.ParameterName) && !string.IsNullOrWhiteSpace(param.ParameterValue))
                        {
                            formData.Add(new StringContent(param.ParameterValue), param.ParameterName);
                        }
                    }
                    return formData;
                }

                // Handle URL Encoded
                if (urlEncodedParams.Any())
                {
                    var formData = new List<KeyValuePair<string, string>>();
                    foreach (var param in urlEncodedParams)
                    {
                        if (!string.IsNullOrWhiteSpace(param.ParameterName) && !string.IsNullOrWhiteSpace(param.ParameterValue))
                        {
                            formData.Add(new KeyValuePair<string, string>(param.ParameterName, param.ParameterValue));
                        }
                    }
                    return new FormUrlEncodedContent(formData);
                }

                // Handle Raw Body
                if (rawParams.Any())
                {
                    var rawParam = rawParams.First();
                    if (!string.IsNullOrWhiteSpace(rawParam.ParameterValue))
                    {
                        var mediaType = GetMediaTypeForRawBody(rawParam.RawBodyType);
                        return new StringContent(rawParam.ParameterValue, Encoding.UTF8, mediaType);
                    }
                }

                // Handle GraphQL
                if (graphqlParams.Any())
                {
                    var graphqlParam = graphqlParams.First();
                    var graphqlRequest = new
                    {
                        query = graphqlParam.GraphQLQuery,
                        variables = !string.IsNullOrEmpty(graphqlParam.GraphQLVariables)
                            ? JsonConvert.DeserializeObject(graphqlParam.GraphQLVariables)
                            : null
                    };

                    return new StringContent(
                        JsonConvert.SerializeObject(graphqlRequest),
                        Encoding.UTF8,
                        "application/json"
                    );
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error building request body: {ex.Message}");
                return null;
            }
        }

        // Helper method to get media type for raw body
        private string GetMediaTypeForRawBody(RawBodyType? rawBodyType)
        {
            return rawBodyType switch
            {
                RawBodyType.Text => "text/plain",        // Text
                RawBodyType.Json => "application/json",  // JSON
                RawBodyType.Html => "text/html",         // HTML
                RawBodyType.Xml => "application/xml",    // XML
                _ => "application/json"                  // Default
            };
        }

        // Helper method to get HttpMethod from string
        private HttpMethod GetHttpMethod(string? method)
        {
            if (string.IsNullOrWhiteSpace(method))
                return HttpMethod.Get;

            return method.ToUpper() switch
            {
                "GET" => HttpMethod.Get,
                "POST" => HttpMethod.Post,
                "PUT" => HttpMethod.Put,
                "DELETE" => HttpMethod.Delete,
                "PATCH" => new HttpMethod("PATCH"),
                "HEAD" => HttpMethod.Head,
                "OPTIONS" => HttpMethod.Options,
                _ => HttpMethod.Get
            };
        }

        private object? TryParseJson(string jsonString)
        {
            if (string.IsNullOrWhiteSpace(jsonString))
                return null;

            try
            {
                // Use proper deserialization with formatting
                var obj = JsonConvert.DeserializeObject(jsonString);
                // Return as formatted string for storage, or as object for immediate use
                return obj;
            }
            catch
            {
                // If it's not JSON, return as raw response
                return new { rawResponse = jsonString };
            }
        }

        #endregion API Validation and Authentication

        #region Response Data Operations

        public async Task<string?> GetRestPullResponse(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<string>(
                RestPullIntegrationSQLQuery.GetRestPullResponse,
                new { Id = id }
            );
        }

        public async Task<RestPullIntegrationHeaderModel?> GetTableIdFromHeaderAsync(int Id)
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<RestPullIntegrationHeaderModel>(
                RestPullIntegrationSQLQuery.GetTableIdFromHeader,
                new { Id });

            return result;
        }

        #endregion Response Data Operations

        #region Field and Table Operations

        public async Task<IEnumerable<GetFieldsByTableIdDTO>> GetFieldsByTableIdAsync(int tableId)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<GetFieldsByTableIdDTO>(
                RestPullIntegrationSQLQuery.GetFieldsByTableId,
                new { TableId = tableId }
            );
        }
        public async Task<string?> GetRawRestResponseByTableIdAsync(int tableId)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<string>(
                RestPullIntegrationSQLQuery.JsonResponseExtraction,
                new { TableId = tableId }
            );
        }



        public async Task<IEnumerable<GetDetailTableDTO>> GetDetailTable(int tableId)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<GetDetailTableDTO>(
                RestPullIntegrationSQLQuery.GetDetailTable,
                new { TableId = tableId });
        }

        #endregion Field and Table Operations

        #region Detail CRUD

        #region GET

        public async Task<IEnumerable<RestPullIntegrationDetailDto?>> GetDetailById(int headerId)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<RestPullIntegrationDetailDto>(RestPullIntegrationSQLQuery.GetDetailById, new { HeaderID = headerId });
        }

        #endregion

        #region POST & PUT

        public async Task<Response> GetPagedListAsyncDetail(
    Request request,
    int? headerId,
    int? detailTableId) 
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["fileFieldName"] = "d.FileFieldName",
                ["dynamicField"] = "f.DisplayName",
                ["tableFieldName"] = "fEntity.Name",
                ["detailTableFieldName"] = "fDetail.Name"
            };

            using var connection = _context.CreateConnection();

            // Build the WHERE clause based on detailTableId
            string additionalWhere = "";

            if (detailTableId.HasValue && detailTableId.Value > 0)
            {
                // Get detail table records
                additionalWhere = " AND d.DetailTableId = @DetailTableId AND d.DetailEntityFieldId IS NOT NULL";
            }
            else
            {
                // Get entity records (no detail table)
                additionalWhere = " AND (d.DetailTableId IS NULL OR d.DetailTableId = 0) AND d.EntityFieldId IS NOT NULL";
            }

            var param = new
            {
                HeaderId = headerId,
                DetailTableId = detailTableId,
                skip = request.Skip,
                take = request.Take
            };

            string baseQuery = RestPullIntegrationSQLQuery.BaseQueryDetail + additionalWhere;
            string countQuery = RestPullIntegrationSQLQuery.CountQueryDetail + additionalWhere;

            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                baseQuery,
                countQuery,
                orderBy: "d.ID",
                fieldMappings: fieldMappings
            );

            using var multi = await connection.QueryMultipleAsync(sql, param);
            var data = await multi.ReadAsync<RestPullIntegrationDetailDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }
        public async Task<int> Create(RestPullIntegrationDetailModel response)
        {
            if (response == null)
                throw new ArgumentNullException(nameof(response), "Detail data is required.");

            using var connection = _context.CreateConnection();
            connection.Open(); // must open for transaction
            using var transaction = connection.BeginTransaction();

            try
            {
                if (response.DetailEntityId != null)
                {
                    await UpdateHeaderEntityIfNeeded(response, connection, transaction);
                    await HandleDetailTables(response, connection, transaction);
                    transaction.Commit();
                    return response.DetailEntityId.Count > 0 ? response.DetailEntityId.Count : 1;
                }

                await HandleFieldMapping(response, connection, transaction);
                transaction.Commit();
                return 1;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        #region Private Methods

        private async Task UpdateHeaderEntityIfNeeded(RestPullIntegrationDetailModel response, IDbConnection connection, IDbTransaction transaction)
        {
            if (response.Entity.HasValue)
            {
                await connection.ExecuteAsync(
                    RestPullIntegrationSQLQuery.UpdateHeaderEntity,
                    new { response.Entity, response.HeaderID },
                    transaction);
            }
        }

        private async Task HandleDetailTables(RestPullIntegrationDetailModel? response, IDbConnection connection, IDbTransaction transaction)
        {
            if (!response.HeaderID.HasValue)
            {
                throw new ArgumentException("HeaderID cannot be null.");
            }

            var existingDetails = await GetExistingDetailTables(response.HeaderID.Value, connection, transaction);

            var toDelete = existingDetails.Except(response.DetailEntityId).ToList();
            if (!response.DetailEntityId.Any())
                toDelete = existingDetails;

            if (toDelete.Any())
            {
                await DeleteDetailTables(response.HeaderID.Value, toDelete, connection, transaction);
            }

            await InsertOrUpdateDetailRecords(response, connection, transaction);
        }

        private async Task<List<int>> GetExistingDetailTables(int headerId, IDbConnection connection, IDbTransaction transaction)
        {
            return (await connection.QueryAsync<int?>(
                RestPullIntegrationSQLQuery.GetDetailTables,
                new { headerId },
                transaction))
                .Where(x => x.HasValue)
                .Select(x => (int)x!)
                .ToList();
        }

        private async Task DeleteDetailTables(int headerId, List<int> toDelete, IDbConnection connection, IDbTransaction transaction)
        {
            await connection.ExecuteAsync(
                RestPullIntegrationSQLQuery.DeleteDetailTables,
                new { headerId, ToDelete = toDelete },
                transaction);
        }

        private async Task InsertOrUpdateDetailRecords(RestPullIntegrationDetailModel response, IDbConnection connection, IDbTransaction transaction)
        {
            foreach (var detailTableId in response.DetailEntityId)
            {
                var existingId = await connection.ExecuteScalarAsync<int?>(
                    RestPullIntegrationSQLQuery.GetExistingDetailRecordId,
                    new { response.HeaderID, DetailTableId = detailTableId },
                    transaction);

                if (existingId.HasValue)
                {
                    await UpdateDetailRecord(existingId.Value, response, connection, transaction);
                }
                else
                {
                    await InsertDetailRecord(response, detailTableId, connection, transaction);
                }
            }
        }

        private async Task UpdateDetailRecord(int existingId, RestPullIntegrationDetailModel response, IDbConnection connection, IDbTransaction transaction)
        {
            await connection.ExecuteAsync(
                RestPullIntegrationSQLQuery.UpdateDetailRecord,
                new
                {
                    ID = existingId,
                    ModifiedBy = response.MODIFIEDBY,
                    ModifiedDate = response.MODIFIEDDATE
                },
                transaction);
        }

        private async Task InsertDetailRecord(RestPullIntegrationDetailModel response, int detailTableId, IDbConnection connection, IDbTransaction transaction)
        {
            await connection.ExecuteAsync(
                RestPullIntegrationSQLQuery.InsertDetailRecord,
                new
                {
                    response.HeaderID,
                    DetailTableId = detailTableId,
                    CreatedBy = response.CREATEDBY,
                    CreatedDate = response.CREATEDDATE
                },
                transaction);
        }

        private async Task HandleFieldMapping(RestPullIntegrationDetailModel response, IDbConnection connection, IDbTransaction transaction)
        {
            var existingPlaceholderId = await connection.ExecuteScalarAsync<int?>(
                RestPullIntegrationSQLQuery.GetPlaceholderRecord,
                response,
                transaction);

            // Duplicate check
            await CheckForDuplicateMapping(response, existingPlaceholderId, connection, transaction);

            // Insert or update mapping
            if (existingPlaceholderId.HasValue)
            {
                await UpdateFieldMapping(existingPlaceholderId.Value, response, connection, transaction);
            }
            else
            {
                await InsertFieldMapping(response, connection, transaction);
            }

            // Update Header Entity if provided
            await UpdateHeaderEntityIfNeeded(response, connection, transaction);
        }

        private async Task CheckForDuplicateMapping(RestPullIntegrationDetailModel response, int? existingPlaceholderId, IDbConnection connection, IDbTransaction transaction)
        {
            var duplicateCount = await connection.ExecuteScalarAsync<int>(
                RestPullIntegrationSQLQuery.DuplicateMappingCheck,
                new
                {
                    response.HeaderID,
                    ID = existingPlaceholderId,
                    response.ResponseField,
                    response.EntityFieldId,
                    response.DetailEntityFieldId
                },
                transaction);

            if (duplicateCount > 0)
                throw new InvalidOperationException("Selected response field or table field is already mapped with another field.");
        }

        private async Task UpdateFieldMapping(int existingPlaceholderId, RestPullIntegrationDetailModel response, IDbConnection connection, IDbTransaction transaction)
        {
            await connection.ExecuteAsync(
                RestPullIntegrationSQLQuery.UpdateFieldMapping,
                new
                {
                    ID = existingPlaceholderId,
                    response.ResponseField,
                    response.EntityFieldId,
                    response.DetailEntityFieldId,
                    response.DetailObjectName,
                    response.HeaderTableFieldDefaultValue,
                    response.DetailTableFieldDefaultValue,
                    CreatedBy = response.MODIFIEDBY,
                    CreatedDate = response.MODIFIEDDATE
                },
                transaction);
        }

        private async Task InsertFieldMapping(RestPullIntegrationDetailModel response, IDbConnection connection, IDbTransaction transaction)
        {
            await connection.ExecuteAsync(
                RestPullIntegrationSQLQuery.InsertFieldMapping,
                response,
                transaction);
        }

        #endregion Private Methods

        #endregion POST & PUT

        #region DELETE

        public async Task<bool> DeleteRestPullIntegrationFrameworkDetail(int id)
        {
            using var connection = _context.CreateConnection();

            // Step 1: Find detail info
            var detailInfo = await connection.QueryFirstOrDefaultAsync<(int HeaderID, int? DetailTableId)>(
                RestPullIntegrationSQLQuery.GetDetailInfo, new { Id = id });

            // If no record found
            if (detailInfo.Equals(default((int, int?))))
                return false;

            // Step 2: Count how many details exist under the same header + table
            int recordCount = await connection.ExecuteScalarAsync<int>(
                RestPullIntegrationSQLQuery.GetDetailCountByHeaderAndTable,
                new { detailInfo.HeaderID, detailInfo.DetailTableId });

            // Step 3: If last record, clear instead of delete
            if (recordCount == 1)
            {
                int affected = await connection.ExecuteAsync(
                    RestPullIntegrationSQLQuery.ClearDetailInsteadOfDelete,
                    new { Id = id });

                return affected > 0;
            }

            // Step 4: Delete normally
            int deleted = await connection.ExecuteAsync(
                RestPullIntegrationSQLQuery.DeleteDetail,
                new { Id = id });

            return deleted > 0;
        }

        public async Task<bool> DeleteRestPullIntegrationFrameworkDetailByHeaderId(int headerId)
        {
            using var connection = _context.CreateConnection();

            return await connection.ExecuteAsync(
       RestPullIntegrationSQLQuery.DeleteDetailsByHeaderId,
       new { HeaderID = headerId }
   ) > 0;
        }

        #endregion DELETE

        #endregion Detail CRUD

        #region Request Parameter

        #region GET

        public async Task<IEnumerable<RequestParameter>> GetRequestParametersByHeaderId(int headerId)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<RequestParameter>(
                RestPullIntegrationSQLQuery.GetRequestParametersByHeaderId,
                new { HeaderID = headerId }
            );
        }

        #endregion GET

        #region POST

        public async Task<int> SaveRequestParameter(RequestParameter param)
        {
            using var connection = _context.CreateConnection();

            if (param.ID > 0)
            {
                // Update

                await connection.ExecuteAsync(
                    RestPullIntegrationSQLQuery.UpdateParameter,
                    param
                );

                return param.ID;
            }
            else
            {
                // Insert

                int newId = await connection.QuerySingleAsync<int>(
                    RestPullIntegrationSQLQuery.InsertParameter,
                    param
                );
                return newId;
            }
        }

        #endregion POST

        #region DELETE

        public async Task<bool> DeleteRequestParametersByHeaderId(int headerId)
        {
            using var connection = _context.CreateConnection();

            return await connection.ExecuteAsync(
                RestPullIntegrationSQLQuery.DeleteRequestParametersByHeaderId,
                new { ID = headerId }) > 0;
        }

        #endregion DELETE

        #endregion Request Parameter

        #region Helper

        public static class EncryptionHelper
        {
            private static readonly string EncryptionKey = "YourStrongSecretKey123!";
            private static readonly byte[] Salt = Encoding.UTF8.GetBytes("SomeSaltValue");

            public static string Encrypt(string plainText)
            {
                if (string.IsNullOrEmpty(plainText)) return plainText;

                using var aes = Aes.Create();
                var key = new Rfc2898DeriveBytes(
                    password: EncryptionKey,
                    salt: Salt,
                    iterations: 100000, // recommended: at least 100,000
                    hashAlgorithm: HashAlgorithmName.SHA256);

                aes.Key = key.GetBytes(32);
                aes.IV = key.GetBytes(16);

                using var ms = new MemoryStream();
                using (var cryptoStream = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                using (var writer = new StreamWriter(cryptoStream))
                {
                    writer.Write(plainText);
                }

                return Convert.ToBase64String(ms.ToArray());
            }

            public static string Decrypt(string cipherText)
            {
                if (string.IsNullOrEmpty(cipherText)) return cipherText;

                using var aes = Aes.Create();
                var key = new Rfc2898DeriveBytes(
                    password: EncryptionKey,
                    salt: Salt,
                    iterations: 100000, // recommended: at least 100,000
                    hashAlgorithm: HashAlgorithmName.SHA256);

                aes.Key = key.GetBytes(32);
                aes.IV = key.GetBytes(16);

                using var ms = new MemoryStream(Convert.FromBase64String(cipherText));
                using var cryptoStream = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
                using var reader = new StreamReader(cryptoStream);

                return reader.ReadToEnd();
            }
        }

        public async Task<bool> HasDetailRecords(int headerId)
        {
            using var connection = _context.CreateConnection();
            var sql = RestPullIntegrationSQLQuery.HasDetailRecords;

            var count = await connection.ExecuteScalarAsync<int>(sql, new { HeaderID = headerId });
            return count > 0;
        }

        public async Task<(string? JsonContent, string? FileName)>GetJsonTemplateByIntegrationId(int integrationId, bool isPush)
        {
            using var connection = _context.CreateConnection();

            var sql = isPush
                ? RestPullIntegrationSQLQuery.GetPushJsonTemplateByIntegrationId
                : RestPullIntegrationSQLQuery.GetPullJsonTemplateByIntegrationId;

            var result = await connection.QueryFirstOrDefaultAsync<(string?, string?)>(sql,new { Id = integrationId });

            return result;
        }




        #endregion Helper


        
    }
}