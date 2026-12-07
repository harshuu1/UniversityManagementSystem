using Entities.Models.Request;
using Services;
using Xunit;

namespace XunitWeb
{
    public class RowLevelSecurityTests
    {
        private sealed class SampleWorkOrder
        {
            public int ID { get; set; }
            public int? PlantId { get; set; }
            public string? OrderNo { get; set; }
        }

        [Fact]
        public void AppendPlantWhere_InjectsWhereAndAndCorrectly()
        {
            string q1 = RowLevelSecurityHelper.AppendPlantWhere("SELECT * FROM [app].[WorkOrder] ORDER BY ID", "WorkOrder", 1);
            Assert.Contains("WHERE [WorkOrder].[PlantId] = @UserPlantId ORDER BY ID", q1);

            string q2 = RowLevelSecurityHelper.AppendPlantWhere("SELECT * FROM [app].[WorkOrder] WHERE ID = @Id", "WorkOrder", 2);
            Assert.Contains("WHERE ID = @Id AND [WorkOrder].[PlantId] = @UserPlantId", q2);
        }

        [Fact]
        public void GridQueryBuilder_InjectsSecurityWhereIntoBaseAndCountQueries()
        {
            var req = new Request { Skip = 0, Take = 20 };
            string sql = GridQueryBuilder.BuildGetAllQuery(
                req,
                "SELECT WorkOrder.* FROM [app].[WorkOrder] WorkOrder",
                "SELECT COUNT(*) FROM [app].[WorkOrder] WorkOrder",
                orderBy: "WorkOrder.Id",
                tableAlias: "WorkOrder",
                securityWhere: "[WorkOrder].[PlantId] = @UserPlantId");

            Assert.Contains("WHERE ([WorkOrder].[PlantId] = @UserPlantId)", sql);
            int countOccurrences = sql.Split("@UserPlantId").Length - 1;
            Assert.Equal(2, countOccurrences);
        }

        [Fact]
        public void StampPlantId_OverridesModelPlantIdForRestrictedUser()
        {
            var wo = new SampleWorkOrder { ID = 0, PlantId = 99, OrderNo = "WO-1" };
            RowLevelSecurityHelper.StampPlantId(wo, 1);
            Assert.Equal(1, wo.PlantId);

            var adminWo = new SampleWorkOrder { ID = 0, PlantId = 3, OrderNo = "WO-2" };
            RowLevelSecurityHelper.StampPlantId(adminWo, null);
            Assert.Equal(3, adminWo.PlantId);
        }
    }
}
