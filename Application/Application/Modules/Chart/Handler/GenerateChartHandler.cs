using Entities.Enums;
using Interfaces;
using MediatR;
using OpenQA.Selenium;
using System.Text.RegularExpressions;
using static Application.Modules.Chart.Queries.ChartQueries;

namespace Application.Modules.Chart.Handler
{
    public class GenerateChartQueryHandler(IChartConfig repo) : IRequestHandler<GenerateChartQuery, object>
    {
        private readonly IChartConfig _repo = repo;

        public async Task<object> Handle(GenerateChartQuery request, CancellationToken cancellationToken)
        {

            #region Configuration

            // 1) Fetch config from DB
            var chartConfig = await _repo.GetConfig(request.ConfigId);

            if (chartConfig == null)
                throw new KeyNotFoundException("Chart configuration not found.");

            if (chartConfig.Query == null)
                throw new ArgumentOutOfRangeException("Query is null for chart configuration.");

            // 2) Run dynamic query
            string rawSql = chartConfig.Query.ToString();
            rawSql = Regex.Replace(rawSql, @"\[?DynamicDemo\]?\.\[?dbo\]?\.\[?Kpi\]?", "[admin].[Kpi]", RegexOptions.IgnoreCase);
            rawSql = Regex.Replace(rawSql, @"\[?DynamicDemo\]?\.\[?dbo\]?\.\[?Notification\]?", "[admin].[Notification]", RegexOptions.IgnoreCase);
            rawSql = Regex.Replace(rawSql, @"\[?DynamicDemo\]?\.\[?dbo\]?\.\[?Link\]?", "[admin].[Link]", RegexOptions.IgnoreCase);
            rawSql = Regex.Replace(rawSql, @"\[?DynamicDemo\]?\.\[?admin\]?\.", "[admin].", RegexOptions.IgnoreCase);
            rawSql = Regex.Replace(rawSql, @"\[?DynamicDemo\]?\.", "", RegexOptions.IgnoreCase);
            rawSql = Regex.Replace(rawSql, @"\[?dbo\]?\.\[?Kpi\]?", "[admin].[Kpi]", RegexOptions.IgnoreCase);
            rawSql = Regex.Replace(rawSql, @"\[?dbo\]?\.\[?Notification\]?", "[admin].[Notification]", RegexOptions.IgnoreCase);
            rawSql = Regex.Replace(rawSql, @"\[?dbo\]?\.\[?Link\]?", "[admin].[Link]", RegexOptions.IgnoreCase);
            var rawData = await _repo.RunSql(rawSql);

            // 3) Determine chart type
            string chartType = chartConfig.Type?.ToString()?.ToLowerInvariant() ?? "";

            Enum.TryParse(chartType, true, out ChartTypeEnum typeEnum);

            #endregion

            #region SWITCH CODE

            switch (typeEnum)
            {
                #region BoxPlot

                case ChartTypeEnum.boxplot:
                    var grouped = rawData
                        .Select(x => (IDictionary<string, object>)x)
                        .GroupBy(x => new
                        {
                            Category = x[chartConfig.CategoryField],
                            Series = string.IsNullOrEmpty(chartConfig.SeriesField) ? "Default" : x[chartConfig.SeriesField]
                        })
                        .Select(group =>
                        {
                            var values = group
                                .Select(x => Convert.ToDouble(x[chartConfig.ValueField]))
                                .OrderBy(x => x)
                                .ToList();

                            double GetPercentile(double p)
                            {
                                if (values.Count == 0) return 0;
                                double realIndex = p * (values.Count - 1);
                                int index = (int)realIndex;
                                double frac = realIndex - index;

                                return index + 1 < values.Count
                                    ? values[index] + frac * (values[index + 1] - values[index])
                                    : values[index];
                            }

                            // Calculate mean manually
                            double mean = 0;
                            if (values.Count > 0)
                            {
                                double sum = 0;
                                foreach (var value in values)
                                {
                                    sum += value;
                                }
                                mean = sum / values.Count;
                            }

                            return new
                            {
                                category = group.Key.Category,
                                series = group.Key.Series,
                                low = values.FirstOrDefault(),
                                open = GetPercentile(0.25),
                                value = GetPercentile(0.5), // median
                                close = GetPercentile(0.75),
                                high = values.LastOrDefault(),
                                mean
                            };
                        })
                        .ToList();

                    return new
                    {
                        configId = chartConfig.ConfigId,
                        chartId = chartConfig.ChartId,
                        queryId = chartConfig.QueryId,
                        type = typeEnum.ToString(),                  // int
                        typeName = typeEnum.ToString(),   // string
                        title = chartConfig.Title,
                        displayName = chartConfig.DisplayName,
                        categoryField = chartConfig.CategoryField,
                        valueField = chartConfig.ValueField,
                        seriesField = chartConfig.SeriesField,
                        showLegend = chartConfig.ShowLegend,
                        meanField = "mean",
                        xAxisTitle = chartConfig.XAxisTitle,
                        yAxisTitle = chartConfig.YAxisTitle,
                        data = grouped
                    };

                #endregion

                #region Drilldowns & RangeBar

                case ChartTypeEnum.drilldowns:
                case ChartTypeEnum.rangeBar:
                    return new
                    {
                        configId = chartConfig.ConfigId,
                        chartId = chartConfig.ChartId,
                        queryId = chartConfig.QueryId,
                        type = typeEnum.ToString(),
                        typeName = typeEnum.ToString(),
                        title = chartConfig.Title,
                        displayName = chartConfig.DisplayName,
                        xField = chartConfig.XField,
                        yField = chartConfig.YField,
                        toField = chartConfig.ToField,
                        fromField = chartConfig.FromField,
                        seriesField = chartConfig.SeriesField,
                        xAxisTitle = chartConfig.XAxisTitle,
                        yAxisTitle = chartConfig.YAxisTitle,
                        showLegend = chartConfig.ShowLegend,
                        data = rawData
                    };

                #endregion

                #region Bubble

                case ChartTypeEnum.bubble:
                    return new
                    {
                        configId = chartConfig.ConfigId,
                        chartId = chartConfig.ChartId,
                        queryId = chartConfig.QueryId,
                        type = typeEnum.ToString(),
                        title = chartConfig.Title,

                        displayName = chartConfig.DisplayName,
                        xField = chartConfig.XField,
                        yField = chartConfig.YField,
                        seriesField = chartConfig.SeriesField,
                        sizeField = chartConfig.SizeField,
                        categoryField = chartConfig.CategoryField,
                        valueField = chartConfig.ValueField,
                        xAxisTitle = chartConfig.XAxisTitle,
                        yAxisTitle = chartConfig.YAxisTitle,
                        showLegend = chartConfig.ShowLegend,
                        data = rawData
                    };

                #endregion

                #region Bar

                case ChartTypeEnum.bar:

                    return new
                    {
                        configId = chartConfig.ConfigId,
                        chartId = chartConfig.ChartId,
                        queryId = chartConfig.QueryId,
                        type = typeEnum.ToString(),                  // int
                        typeName = typeEnum.ToString(),
                        title = chartConfig.Title,

                        displayName = chartConfig.DisplayName,
                        xField = chartConfig.XField,
                        yField = chartConfig.YField,
                        seriesField = chartConfig.SeriesField,
                        xAxisTitle = chartConfig.XAxisTitle,
                        yAxisTitle = chartConfig.YAxisTitle,
                        showLegend = chartConfig.ShowLegend,
                        data = rawData
                    };

                #endregion

                #region WaterFall

                case ChartTypeEnum.waterfall:
                    //  DYNAMIC: Use chartConfig fields
                    var transformed = rawData
                        .Select(item =>
                        {
                            var dict = (IDictionary<string, object>)item;

                            // Helper function for case-insensitive lookup
                            object? GetValue(string fieldName)
                            {
                                if (string.IsNullOrEmpty(fieldName)) return null;

                                // Try exact match first
                                if (dict.ContainsKey(fieldName))
                                    return dict[fieldName];

                                // Try case-insensitive match
                                var key = dict.Keys.FirstOrDefault(k =>
                                    k.Equals(fieldName, StringComparison.OrdinalIgnoreCase));

                                return key != null ? dict[key] : null;
                            }

                            return new
                            {
                                // Use XField from chartConfig (e.g., "category", "Name", etc.)
                                category = GetValue(chartConfig.XField)?.ToString() ?? "",

                                // Use YField from chartConfig (e.g., "value", "Price", "Amount")
                                value = GetValue(chartConfig.YField) != null
                                    ? Convert.ToDecimal(GetValue(chartConfig.YField))
                                    : 0,

                                // Use SeriesField from chartConfig (optional)
                                series = !string.IsNullOrEmpty(chartConfig.SeriesField)
                                    ? GetValue(chartConfig.SeriesField)?.ToString() ?? "Default"
                                    : "Default"
                            };
                        })
                        .ToList();


                    return new
                    {
                        configId = chartConfig.ConfigId,
                        chartId = chartConfig.ChartId,
                        queryId = chartConfig.QueryId,
                        type = typeEnum.ToString(),
                        typeName = typeEnum.ToString(),
                        title = chartConfig.Title,
                        displayName = chartConfig.DisplayName,

                        // Generic field names for JavaScript
                        xField = "category",
                        yField = "value",
                        seriesField = !string.IsNullOrEmpty(chartConfig.SeriesField) ? "series" : null,

                        xAxisTitle = chartConfig.XAxisTitle ?? chartConfig.XField,
                        yAxisTitle = chartConfig.YAxisTitle ?? chartConfig.YField,
                        showLegend = chartConfig.ShowLegend,
                        legendPosition = chartConfig.LegendPosition,

                        data = transformed
                    };

                #endregion

                #region Area

                case ChartTypeEnum.area:
                    return new
                    {
                        configId = chartConfig.ConfigId,
                        chartId = chartConfig.ChartId,
                        queryId = chartConfig.QueryId,
                        type = typeEnum.ToString(),
                        categoryField = chartConfig.CategoryField, // e.g., "Label"
                        valueFieldList = (chartConfig.YField ?? chartConfig.ValueField)?.Split(',') ?? new string[0], // Multi Y fields
                        xAxisTitle = chartConfig.XAxisTitle,

                        displayName = chartConfig.DisplayName,
                        yAxisTitle = chartConfig.YAxisTitle,
                        showLegend = chartConfig.ShowLegend,

                        data = rawData
                    };

                #endregion

                #region Stock & Line

                case ChartTypeEnum.stock:
                case ChartTypeEnum.line:
                    return new
                    {
                        configId = chartConfig.ConfigId,
                        chartId = chartConfig.ChartId,
                        queryId = chartConfig.QueryId,
                        type = typeEnum.ToString(),                  // int
                        typeName = typeEnum.ToString(),
                        title = chartConfig.Title,

                        displayName = chartConfig.DisplayName,
                        xField = chartConfig.XField,
                        yField = chartConfig.YField,
                        seriesField = chartConfig.SeriesField,
                        categoryField = chartConfig.CategoryField,
                        valueField = chartConfig.ValueField,
                        xAxisTitle = chartConfig.XAxisTitle,
                        yAxisTitle = chartConfig.YAxisTitle,
                        showLegend = chartConfig.ShowLegend,
                        data = rawData
                    };

                #endregion

                #region Pyramid, Scatter, Radar & Funnel

                case ChartTypeEnum.pyramid:
                case ChartTypeEnum.scatter:
                case ChartTypeEnum.radar:
                case ChartTypeEnum.funnel:

                    return new
                    {
                        configId = chartConfig.ConfigId,
                        chartId = chartConfig.ChartId,
                        queryId = chartConfig.QueryId,
                        type = typeEnum.ToString(),
                        title = chartConfig.Title,

                        displayName = chartConfig.DisplayName,
                        xField = chartConfig.XField,
                        yField = chartConfig.YField,
                        seriesField = chartConfig.SeriesField,
                        categoryField = chartConfig.CategoryField,
                        valueField = chartConfig.ValueField,
                        xAxisTitle = chartConfig.XAxisTitle,
                        yAxisTitle = chartConfig.YAxisTitle,
                        showLegend = chartConfig.ShowLegend,
                        data = rawData
                    };

                #endregion

                #region Donut, Bullet, Polar & Pie

                case ChartTypeEnum.donut:
                case ChartTypeEnum.bullet:
                case ChartTypeEnum.polar:
                case ChartTypeEnum.pie:

                    //  Fetch selected fields from ChartFieldMapping
                    var selectedFields = await _repo.GetMappedFields(request.ConfigId);
                    var selectedFieldSet = new HashSet<string>(selectedFields ?? new List<string>(), StringComparer.OrdinalIgnoreCase);

                    var row = rawData?.FirstOrDefault() as IDictionary<string, object>;

                    string catCol = chartConfig.CategoryField ?? string.Empty;
                    string valCol = chartConfig.ValueField ?? string.Empty;
                    bool isMultiRowCategoryValue = row != null
                        && !string.IsNullOrEmpty(catCol)
                        && !string.IsNullOrEmpty(valCol)
                        && row.Keys.Any(k => k.Equals(catCol, StringComparison.OrdinalIgnoreCase))
                        && row.Keys.Any(k => k.Equals(valCol, StringComparison.OrdinalIgnoreCase));

                    var transformedData = new List<object>();
                    if (!isMultiRowCategoryValue && row != null && selectedFieldSet.Count > 0)
                    {
                        transformedData = row
                            .Where(kvp => selectedFieldSet.Contains(kvp.Key))
                            .Select(kvp => (object)new
                            {
                                category = kvp.Key,
                                value = Convert.ToDouble(kvp.Value ?? 0)
                            }).ToList();
                    }

                    // Fallback 1: Multi-row CategoryField/ValueField projection
                    if (transformedData.Count == 0 && !string.IsNullOrEmpty(catCol) && !string.IsNullOrEmpty(valCol) && rawData != null)
                    {
                        transformedData = rawData
                            .Select(x => (IDictionary<string, object>)x)
                            .Select(x => {
                                var cKey = x.Keys.FirstOrDefault(k => k.Equals(catCol, StringComparison.OrdinalIgnoreCase));
                                var vKey = x.Keys.FirstOrDefault(k => k.Equals(valCol, StringComparison.OrdinalIgnoreCase));
                                return (object)new
                                {
                                    category = cKey != null ? x[cKey]?.ToString() : x.Values.FirstOrDefault()?.ToString(),
                                    value = vKey != null ? Convert.ToDouble(x[vKey] ?? 0) : 0
                                };
                            }).ToList();
                    }

                    // Fallback 2: If transformedData is still empty, take all numeric columns from the first row
                    if (transformedData.Count == 0 && row != null)
                    {
                        transformedData = row
                            .Where(kvp => double.TryParse(kvp.Value?.ToString(), out _))
                            .Select(kvp => (object)new
                            {
                                category = kvp.Key,
                                value = Convert.ToDouble(kvp.Value ?? 0)
                            }).ToList();
                    }

                    //  Return the config + data

                    return new

                    {
                        configId = chartConfig.ConfigId,

                        chartId = chartConfig.ChartId,

                        queryId = chartConfig.QueryId,

                        type = typeEnum.ToString(),

                        typeName = typeEnum.ToString(),

                        title = chartConfig.Title,



                        displayName = chartConfig.DisplayName,

                        categoryField = "category",

                        valueField = "value",

                        xAxisTitle = chartConfig.XAxisTitle,

                        yAxisTitle = chartConfig.YAxisTitle,

                        showLegend = chartConfig.ShowLegend,

                        data = transformedData

                    };

                    #endregion

            }

            throw new NotSupportedException($"Unsupported chart type: {chartConfig.Type}");

            #endregion

        }
    }
}