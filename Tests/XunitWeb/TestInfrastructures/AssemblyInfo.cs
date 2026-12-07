using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]
[assembly: TestCollectionOrderer(
    "XunitWeb.TestInfrastructures.ModuleCollectionOrderer", 
    "XunitWeb")]
//[assembly: TestCollectionOrderer("ModuleCollectionOrderer", "XunitWeb")]