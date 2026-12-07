#region Satish Sir's Code
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ImporterIntegrationFrameworkApp
//{
//    public class FieldValueListCollection
//    {
//        #region Properties

//        public virtual string Name { get; set; }
//        public virtual int ValueList { get; set; }

//        #endregion

//        public virtual List<FieldCollections> GetFieldValueListCollections(string connectionName, string importType, int userId, int languageID)
//        {
//            var dtfieldDefinition = eQuipLib.FieldDefinition.GetAllDropdownTypeFields(connectionName, importType);
//            var fields = dtfieldDefinition.Rows.Cast<DataRow>();

//            //var fieldDefinition = new List<FieldDefinition>();

//            var fieldDefinition = fields.Select(rw => new FieldDefinition()
//            {
//                FieldDefinitionID = (int)rw["FieldDefinitionID"],
//                Name = rw["Name"].ToString(),
//                UseMultiSelect = rw["UseMultiSelect"] == DBNull.Value ? false : Convert.ToBoolean(rw["UseMultiSelect"]),
//                DisplayName = rw["DisplayName"].ToString(),
//                IsFixed = rw["IsFixed"] == DBNull.Value ? false : Convert.ToBoolean(rw["IsFixed"]),
//            }
//                                              );
//            var strname = string.Empty;
//            var fieldCollectionlist = new List<FieldCollections>();
//            try
//            {

//                foreach (var item in fieldDefinition)
//                {
//                    var fieldCollection = new FieldCollections();
//                    fieldCollection.FieldDefinitionID = item.FieldDefinitionID;

//                    fieldCollection.FieldName = item.Name;
//                    fieldCollection.IsUseMultiSelect = item.UseMultiSelect;
//                    fieldCollection.DisplayName = item.DisplayName;
//                    fieldCollection.IsExists = false;
//                    strname = item.Name;
//                    //fieldCollection.DataSource = new List<FieldDataSource>();
//                    switch (item.Name.ToLower())
//                    {
//                        case "siteid":
//                            fieldCollection.FieldName = "SiteID";
//                            var dtSite = eQuipLib.Site.GetAllSitesWithPaging(connectionName,0,0).Rows.Cast<DataRow>();
//                            var sitelist = dtSite.Select(rw => new FieldDataSource()
//                            {
//                                DisplayFieldValue = rw["SiteName"].ToString(),
//                                ValueField = rw["SiteID"].ToString(),
//                                //IsScopeExists = Convert.ToBoolean(rw["ScopeExists"]),
//                            }
//                                              );
//                            fieldCollection.IsFixedField = true;

//                            fieldCollection.IsExists = true;
//                            fieldCollection.DataSource = sitelist.ToList();
//                            break;
//                        case "locationid":
//                            fieldCollection.FieldName = "LocationID";
//                            var dtLocations = eQuipLib.Location.GetAllLocation(connectionName).Rows.Cast<DataRow>();
//                            var locationList = dtLocations.Select(rw => new FieldDataSource()
//                            {
//                                DisplayFieldValue = rw["LocationName"].ToString(),
//                                ValueField = rw["LocationID"].ToString(),
//                                //IsScopeExists = Convert.ToBoolean(rw["ScopeExists"]),
//                            }
//                                              );
//                            fieldCollection.IsFixedField = true;
//                            fieldCollection.IsExists = true;
//                            fieldCollection.DataSource = locationList.ToList();
//                            break;
//                        case "planid":
//                            fieldCollection.FieldName = "PlanID";
//                            var dtPlan = eQuipLib.Plan.GetAllPlan(connectionName).Rows.Cast<DataRow>();
//                            var planList = dtPlan.Select(rw => new FieldDataSource()
//                            {
//                                DisplayFieldValue = rw["PlanName"].ToString(),
//                                ValueField = rw["PlanID"].ToString(),
//                                //IsScopeExists = Convert.ToBoolean(rw["ScopeExists"]),
//                            }
//                                              );
//                            fieldCollection.IsFixedField = true;
//                            fieldCollection.IsExists = true;
//                            fieldCollection.DataSource = planList.ToList();
//                            break;
//                        case "zoneid":
//                            fieldCollection.FieldName = "ZoneID";
//                            var dtZone = eQuipLib.Zone.GetAllZone(connectionName).Rows.Cast<DataRow>();
//                            var zoneList = dtZone.Select(rw => new FieldDataSource()
//                            {
//                                DisplayFieldValue = rw["ZoneName"].ToString(),
//                                ValueField = rw["ZoneID"].ToString(),
//                                //IsScopeExists = Convert.ToBoolean(rw["ScopeExists"]),
//                            }
//                                              );
//                            fieldCollection.IsFixedField = true;
//                            fieldCollection.IsExists = true;
//                            fieldCollection.DataSource = zoneList.ToList();
//                            break;
//                        case "peoplecategoryid":
//                            fieldCollection.FieldName = "PeopleCategoryID";
//                            var dtPeopleCategory = eQuipLib.PeopleCategory.GetAllPeopleCategory(connectionName).Rows.Cast<DataRow>();
//                            var peopleCategoryList = dtPeopleCategory.Select(rw => new FieldDataSource()
//                            {
//                                DisplayFieldValue = rw["PeopleCategoryName"].ToString(),
//                                ValueField = rw["PeopleCategoryID"].ToString(),
//                                //IsScopeExists = Convert.ToBoolean(rw["ScopeExists"]),
//                                //RootCategory = Convert.ToString(rw["RootCategory"]),
//                                //ParentCategoryName = Convert.ToString(rw["ParentPeopleCategoryName"]),
//                            }
//                                              );
//                            fieldCollection.IsFixedField = true;
//                            fieldCollection.IsExists = true;
//                            fieldCollection.DataSource = peopleCategoryList.ToList();
//                            break;
//                        default:
//                            fieldCollection.IsFixedField = false;
//                            var dtValuList = eQuipLib.FieldDefinition.GetValueListDataByFieldDefinitionID(connectionName, item.FieldDefinitionID);
//                            if (dtValuList == null || dtValuList.Rows.Count <= 0)
//                            {
//                                break;
//                            }

//                            int valueListType = Convert.ToInt32(dtValuList.Rows[0]["ValueListType"]);

//                            //var dtValueListData = eQuipLib.FieldDefinition.getValueListTableWithScope(item.FieldDefinitionID, connectionName, userId, languageID);
//                            var dtValueListData = eQuipLib.FieldDefinition.getValueListTable(item.FieldDefinitionID, connectionName, userId,0,0,0,string.Empty, languageID,0,0,0);
//                            //
//                            fieldCollection.TemplateTableID = dtValuList.Rows[0]["TemplateTableID"] != DBNull.Value ? Convert.ToInt32(dtValuList.Rows[0]["TemplateTableID"]) : 0;
//                            fieldCollection.ValueListType = valueListType;

//                            if (dtValueListData.Rows.Count > 0)
//                            {
//                                DataColumnCollection columns = dtValueListData.Columns;
//                                if (!(columns.Contains("NameField") || columns.Contains("EditorListView")))
//                                {
//                                    break;
//                                }
//                                if (!columns.Contains("ValueField"))
//                                {
//                                    break;
//                                }
//                                //if (!columns.Contains("ScopeExists"))
//                                //{
//                                //    System.Data.DataColumn newColumn = new System.Data.DataColumn("ScopeExists", typeof(System.Boolean));
//                                //    newColumn.DefaultValue = true;
//                                //    dtValueListData.Columns.Add(newColumn);
//                                //}
//                            }

//                            var valuelist = dtValueListData.Rows.Cast<DataRow>();
//                            fieldCollection.IsExists = true;
//                            var valueListCoolection = valuelist.Select(rw => new FieldDataSource()
//                            {
//                                DisplayFieldValue = valueListType == 0 ? rw["NameField"].ToString() : rw["EditorListView"].ToString(),
//                                ValueField = rw["ValueField"].ToString(),
//                                //IsScopeExists = valueListType == 3 ? Convert.ToBoolean(rw["ScopeExists"]) : true,
//                            }
//                                           );

//                            fieldCollection.DataSource = valueListCoolection.ToList();
//                            break;
//                    }
//                    fieldCollectionlist.Add(fieldCollection);
//                }
//            }
//            catch (Exception ex)
//            {
//                var dd = strname;
//                throw ex;
//            }
//            return fieldCollectionlist;
//        }
//    }

//    public class FieldCollections
//    {
//        public virtual int FieldDefinitionID { get; set; }
//        public virtual string FieldName { get; set; }
//        public virtual bool IsUseMultiSelect { get; set; }
//        public virtual int TemplateTableID { get; set; }
//        public virtual int ValueListType { get; set; }
//        public virtual string DisplayName { get; set; }
//        public List<FieldDataSource> DataSource { get; set; }
//        public virtual bool IsFixedField { get; set; }
//        public virtual bool IsExists { get; set; }
//    }
//    public class FieldDataSource
//    {
//        public virtual string DisplayFieldValue { get; set; }
//        public virtual string ValueField { get; set; }
//        public virtual bool IsScopeExists { get; set; }
//        public virtual string RootCategory { get; set; }
//        public virtual string ParentCategoryName { get; set; }
//    }
//}

#endregion


using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImporterIntegrationFrameworkApp
{
    public class FieldValueListCollection
    {
        #region Properties

        public virtual string Name { get; set; }
        public virtual int ValueList { get; set; }

        #endregion

        public virtual List<FieldCollections> GetFieldValueListCollections(string connectionName, string importType, int userId, int languageID)
        {

            var strname = string.Empty;
            var fieldCollectionlist = new List<FieldCollections>();
            return fieldCollectionlist;
        }
    }

    public class FieldCollections
    {
        public virtual int FieldDefinitionID { get; set; }

        public virtual string FieldName { get; set; }
        public virtual bool IsUseMultiSelect { get; set; }
        public virtual int TemplateTableID { get; set; }
        public virtual int ValueListType { get; set; }
        public virtual string DisplayName { get; set; }
        public List<FieldDataSource> DataSource { get; set; }
        public virtual bool IsFixedField { get; set; }
        public virtual bool IsExists { get; set; }
    }
    public class FieldDataSource
    {
        public virtual string DisplayFieldValue { get; set; }
        public virtual string ValueField { get; set; }
        public virtual bool IsScopeExists { get; set; }
        public virtual string RootCategory { get; set; }
        public virtual string ParentCategoryName { get; set; }
    }
}