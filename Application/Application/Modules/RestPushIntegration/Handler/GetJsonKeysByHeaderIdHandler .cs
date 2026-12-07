using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using static Application.Modules.RestPushIntegration.Queries.RestPushIntegrationQuery;

namespace Application.Modules.RestPushIntegration.Handler
{
    public class GetJsonKeysByHeaderIdHandler(IRestPushIntegration repository) : IRequestHandler<GetJsonKeysByHeaderIdQuery, List<string>>
    {
        public async Task<List<string>> Handle(
     GetJsonKeysByHeaderIdQuery request,
     CancellationToken cancellationToken)
        {
            if (request.HeaderId <= 0)
                throw new ArgumentOutOfRangeException(nameof(request.HeaderId));

            var jsonString = await repository.GetJsonKeysByHeadreIdAsync(request.HeaderId);
            if (string.IsNullOrWhiteSpace(jsonString))
                throw new ValidationException("No JSON found.");

            using var doc = JsonDocument.Parse(jsonString);
            var keys = new HashSet<string>();

            if (request.Mode?.ToLower() == "parent")
                ExtractParentKeys(doc.RootElement, keys);

            else if (request.Mode?.ToLower() == "detailonly")  
                ExtractDetailOnlyKeys(doc.RootElement, keys);

            else if (!string.IsNullOrWhiteSpace(request.ParentKey))
                ExtractLeafKeysUnderParent(doc.RootElement, request.ParentKey, keys);
          
            else
                ExtractLeafKeys(doc.RootElement, keys);

            return keys.ToList();
        }

        // ================== PARENT KEYS ==================
        private static void ExtractParentKeys(JsonElement element, HashSet<string> keys)
        {
            if (element.ValueKind != JsonValueKind.Object)
                return;

            foreach (var prop in element.EnumerateObject())
            {
                if (prop.Value.ValueKind == JsonValueKind.Object ||
                    prop.Value.ValueKind == JsonValueKind.Array)
                {
                    keys.Add(prop.Name);
                    ExtractParentKeys(prop.Value, keys);
                }
            }
        }

        // ================== LEAF KEYS ==================
        private static void ExtractLeafKeys(JsonElement element, HashSet<string> keys)
        {
            if (element.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in element.EnumerateObject())
                {
                    if (prop.Value.ValueKind != JsonValueKind.Object &&
                        prop.Value.ValueKind != JsonValueKind.Array)
                    {
                        keys.Add(prop.Name);
                    }
                    else
                    {
                        ExtractLeafKeys(prop.Value, keys);
                    }
                }
            }
            else if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in element.EnumerateArray())
                {
                    ExtractLeafKeys(item, keys);
                }
            }
        }

        /// <summary>
        /// Walks the JSON tree looking for a property whose name matches
        /// <paramref name="parentKey"/>, then returns only the leaf keys
        /// found inside that property (works for both object and array values).
        /// </summary>
        private static void ExtractLeafKeysUnderParent(JsonElement element, string parentKey, HashSet<string> keys)
        {
            if (element.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in element.EnumerateObject())
                {
                    if (string.Equals(prop.Name, parentKey, StringComparison.OrdinalIgnoreCase))
                    {
                        ExtractLeafKeys(prop.Value, keys);
                        return; 
                    }

                    ExtractLeafKeysUnderParent(prop.Value, parentKey, keys);
                }
            }
            else if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in element.EnumerateArray())
                    ExtractLeafKeysUnderParent(item, parentKey, keys);
            }
        }

        private static void ExtractDetailOnlyKeys(JsonElement element, HashSet<string> keys)
        {
            if (element.ValueKind != JsonValueKind.Object)
                return;

            foreach (var prop in element.EnumerateObject())
            {
                //  Only go inside Objects and Arrays — skip root scalars
                if (prop.Value.ValueKind == JsonValueKind.Object ||
                    prop.Value.ValueKind == JsonValueKind.Array)
                {
                    ExtractLeafKeys(prop.Value, keys);
                    
                }
            }
        }

    }

}
