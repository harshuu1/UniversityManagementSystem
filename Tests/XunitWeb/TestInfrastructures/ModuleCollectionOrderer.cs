//using Xunit.Abstractions;
//using Xunit.Sdk;

//public class ModuleCollectionOrderer : ITestCollectionOrderer
//{
//    public IEnumerable<ITestCollection> OrderTestCollections(
//        IEnumerable<ITestCollection> collections)
//    {
//        var dependencies = ModuleDependencyLoader.Load();
//        var moduleOrder = ModuleDependencyResolver.Resolve(dependencies);

//        return collections.OrderBy(c =>
//        {
//            var name = c.DisplayName;

//            var index = moduleOrder.FindIndex(m => name.Contains(m));

//            return index == -1 ? int.MaxValue : index;
//        });
//    }
//}
//using Xunit.Abstractions;

//public class ModuleCollectionOrderer : ITestCollectionOrderer
//{
//    public IEnumerable<ITestCollection> OrderTestCollections(
//        IEnumerable<ITestCollection> collections)
//    {
//        var dependencies = ModuleDependencyLoader.Load();
//        var moduleOrder = ModuleDependencyResolver.Resolve(dependencies);

//        Console.WriteLine("MODULE EXECUTION ORDER (FROM JSON):");

//        foreach (var module in moduleOrder)
//        {
//            Console.WriteLine(module);
//        }

//        var ordered = collections.OrderBy(c =>
//        {
//            var name = c.DisplayName;

//            var index = moduleOrder.FindIndex(m => name.Contains(m));

//            Console.WriteLine($"Collection: {name} -> Order Index: {index}");

//            return index == -1 ? int.MaxValue : index;

//        }).ToList();

//        Console.WriteLine("\nFINAL COLLECTION ORDER:");

//        foreach (var c in ordered)
//        {
//            Console.WriteLine(c.DisplayName);
//        }

//        return ordered;
//    }
//}


using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Xunit;
using Xunit.Abstractions;

namespace XunitWeb.TestInfrastructures
{
    public class ModuleCollectionOrderer : ITestCollectionOrderer
    {
        public IEnumerable<ITestCollection> OrderTestCollections(
            IEnumerable<ITestCollection> collections)
        {
            var dependencies = ModuleDependencyLoader.Load();
            var moduleOrder = ModuleDependencyResolver.Resolve(dependencies);

            Console.WriteLine("\n" + new string('=', 80));
            Console.WriteLine("MODULE EXECUTION ORDER (FROM JSON):");
            Console.WriteLine(new string('=', 80));

            foreach (var module in moduleOrder)
            {
                Console.WriteLine(module);
            }

            Console.WriteLine("\n" + new string('=', 80));
            Console.WriteLine("COLLECTION ORDERING:");
            Console.WriteLine(new string('=', 80));

            var ordered = collections.OrderBy(c =>
            {
                var name = c.DisplayName;
                var index = moduleOrder.FindIndex(m => name.Contains(m));
                Console.WriteLine($"Collection: {name} -> Order Index: {index}");
                return index == -1 ? int.MaxValue : index;
            }).ToList();

            Console.WriteLine("\n" + new string('=', 80));
            Console.WriteLine("FINAL COLLECTION ORDER:");
            Console.WriteLine(new string('=', 80));

            foreach (var c in ordered)
            {
                Console.WriteLine(c.DisplayName);
            }

            Console.WriteLine(new string('=', 80) + "\n");

            return ordered;
        }
    }
}