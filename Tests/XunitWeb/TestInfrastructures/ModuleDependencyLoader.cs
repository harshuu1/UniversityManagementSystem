//using System.Text.Json;

//public static class ModuleDependencyLoader
//{
//    public static Dictionary<string, List<string>> Load()
//    {
//        var json = File.ReadAllText("module-dependencies.json");

//        return JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json);
//    }
//}

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace XunitWeb.TestInfrastructures
{
    public static class ModuleDependencyLoader
    {
        public static Dictionary<string, List<string>> Load()
        {
            var jsonPath = Path.Combine(AppContext.BaseDirectory, "module-dependencies.json");

            if (!File.Exists(jsonPath))
            {
                Console.WriteLine($"WARNING: module-dependencies.json not found at {jsonPath}");
                return new Dictionary<string, List<string>>();
            }

            var json = File.ReadAllText(jsonPath);
            return JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json)
                   ?? new Dictionary<string, List<string>>();
        }
    }
}