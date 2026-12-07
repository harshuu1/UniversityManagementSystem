using DTOs.RestPullIntegration;
using Interfaces;
using MediatR;
using Newtonsoft.Json.Linq;
using static Application.Modules.RestPullIntegration.Queries.RestPullIntegrationQueries;

namespace Application.Modules.RestPullIntegration.Handlers
{
    public class GetRestResponseFieldsByTableIdHandler(IRestPullIntegration repository) : IRequestHandler<GetRestResponseFieldsByTableIdQuery, RestResponseFieldsResponseDto>
    {
        private readonly IRestPullIntegration _repository = repository;

        public async Task<RestResponseFieldsResponseDto> Handle(
      GetRestResponseFieldsByTableIdQuery request,
      CancellationToken cancellationToken)
        {
            var rawResponse = await _repository.GetRawRestResponseByTableIdAsync(request.TableId);
            if (string.IsNullOrWhiteSpace(rawResponse))
                return new RestResponseFieldsResponseDto();

            var token = JToken.Parse(rawResponse);

           
            if (request.Mode?.ToLower() == "parent")
            {
                var headerKeys = new HashSet<string>();
                ExtractHeaderKeys(token, headerKeys);
                var headerKeyDtos = headerKeys.OrderBy(h => h)
                    .Select(h => new RestResponseFieldDto { JsonKey = h, JsonValue = h });
                return new RestResponseFieldsResponseDto { HeaderKeys = headerKeyDtos };
            }

           
            if (request.Mode?.ToLower() == "detailonly")
            {
                var detailLeafKeys = new List<string>();
                ExtractDetailOnlyKeys(token, detailLeafKeys);
                var detailKeyDtos = detailLeafKeys.Distinct()
                    .Select(k => new RestResponseFieldDto { JsonKey = k, JsonValue = k });
                return new RestResponseFieldsResponseDto { LeafKeys = detailKeyDtos };
            }

            if (!string.IsNullOrWhiteSpace(request.ParentKey))
            {
                var parentLeafKeys = new List<string>();
                ExtractLeafKeysUnderParent(token, request.ParentKey, parentLeafKeys);
                var parentKeyDtos = parentLeafKeys.Distinct()
                    .Select(k => new RestResponseFieldDto { JsonKey = k, JsonValue = k });
                return new RestResponseFieldsResponseDto { LeafKeys = parentKeyDtos };
            }

           
            var leafKeys = new List<string>();
            ExtractLeafKeys(token, leafKeys);
            var leafKeyDtosFull = leafKeys.Distinct()
                .Select(k => new RestResponseFieldDto { JsonKey = k, JsonValue = k });
            var allHeaderKeys = new HashSet<string>();
            ExtractHeaderKeys(token, allHeaderKeys);
            var allHeaderKeyDtos = allHeaderKeys.OrderBy(h => h)
                .Select(h => new RestResponseFieldDto { JsonKey = h, JsonValue = h });

            return new RestResponseFieldsResponseDto
            {
                LeafKeys = leafKeyDtosFull,
                HeaderKeys = allHeaderKeyDtos
            };
        }

        // -------------------------------
        private static void ExtractLeafKeys(JToken token, IList<string> keys)
        {
            if (token.Type == JTokenType.Object)
            {
                foreach (var prop in ((JObject)token).Properties())
                {
                    if (prop.Value.Type != JTokenType.Object && prop.Value.Type != JTokenType.Array)
                        keys.Add(prop.Name);

                    if (prop.Value.Type == JTokenType.Object || prop.Value.Type == JTokenType.Array)
                        ExtractLeafKeys(prop.Value, keys);
                }
            }
            else if (token.Type == JTokenType.Array)
            {
                foreach (var item in token)
                    ExtractLeafKeys(item, keys);
            }
        }

        // -------------------------------
        private static void ExtractHeaderKeys(JToken token, ISet<string> headers)
        {
            if (token.Type == JTokenType.Object)
            {
                foreach (var prop in ((JObject)token).Properties())
                {
                    if (prop.Value.Type == JTokenType.Object || prop.Value.Type == JTokenType.Array)
                        headers.Add(prop.Name);

                    if (prop.Value.Type == JTokenType.Object || prop.Value.Type == JTokenType.Array)
                        ExtractHeaderKeys(prop.Value, headers);
                }
            }
            else if (token.Type == JTokenType.Array)
            {
                foreach (var item in token)
                    ExtractHeaderKeys(item, headers);
            }
        }

        private static void ExtractDetailOnlyKeys(JToken token, IList<string> keys)
        {
            if (token.Type != JTokenType.Object) return;

            foreach (var prop in ((JObject)token).Properties())
            {
                if (prop.Value.Type == JTokenType.Object || prop.Value.Type == JTokenType.Array)
                    ExtractLeafKeys(prop.Value, keys); 
                                                      
            }
        }

        // ADD — parentKey: return leaf keys inside specific named object only
        private static void ExtractLeafKeysUnderParent(JToken token, string parentKey, IList<string> keys)
        {
            if (token.Type == JTokenType.Object)
            {
                foreach (var prop in ((JObject)token).Properties())
                {
                    if (string.Equals(prop.Name, parentKey, StringComparison.OrdinalIgnoreCase))
                    {
                        ExtractLeafKeys(prop.Value, keys);
                        return; 
                    }
                    ExtractLeafKeysUnderParent(prop.Value, parentKey, keys);
                }
            }
            else if (token.Type == JTokenType.Array)
            {
                foreach (var item in token)
                    ExtractLeafKeysUnderParent(item, parentKey, keys);
            }
        }
    }
}
