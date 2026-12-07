//public static class ModuleDependencyResolver
//{
//    public static List<string> Resolve(Dictionary<string, List<string>> modules)
//    {
//        var visited = new HashSet<string>();
//        var result = new List<string>();

//        void Visit(string module)
//        {
//            if (visited.Contains(module))
//                return;

//            visited.Add(module);

//            foreach (var dep in modules[module])
//                Visit(dep);

//            result.Add(module);
//        }

//        foreach (var module in modules.Keys)
//            Visit(module);

//        return result;
//    }
//}

using System;
using System.Collections.Generic;

namespace XunitWeb.TestInfrastructures
{
    public static class ModuleDependencyResolver
    {
        public static List<string> Resolve(Dictionary<string, List<string>> modules)
        {
            var visited = new HashSet<string>();
            var visiting = new HashSet<string>(); // For cycle detection
            var result = new List<string>();

            void Visit(string module)
            {
                if (visited.Contains(module))
                    return;

                if (visiting.Contains(module))
                {
                    throw new InvalidOperationException(
                        $"Circular dependency detected involving module: {module}");
                }

                visiting.Add(module);

                if (modules.ContainsKey(module))
                {
                    foreach (var dep in modules[module])
                    {
                        Visit(dep);
                    }
                }

                visiting.Remove(module);
                visited.Add(module);
                result.Add(module);
            }

            foreach (var module in modules.Keys)
            {
                Visit(module);
            }

            return result;
        }
    }
}