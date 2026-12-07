using Microsoft.AspNetCore.Mvc.Filters;
using System.Reflection;

namespace Services.Filters
{
    public class DateTimeConversionFilter : IActionFilter
    {
        private const string TimezoneOffsetHeader = "X-Timezone-Offset";

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var offsetMinutes = GetClientTimezoneOffset(context.HttpContext);
            foreach (var arg in context.ActionArguments.Values)
            {
                if (arg != null)
                {
                    ConvertToUtc(arg, offsetMinutes);
                }
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Result is Microsoft.AspNetCore.Mvc.ObjectResult objectResult && objectResult.Value != null)
            {
                var offsetMinutes = GetClientTimezoneOffset(context.HttpContext);
                ConvertFromUtc(objectResult.Value, offsetMinutes);
            }
        }

        private int GetClientTimezoneOffset(Microsoft.AspNetCore.Http.HttpContext httpContext)
        {
            if (httpContext.Request.Headers.TryGetValue(TimezoneOffsetHeader, out var offsetValue))
            {
                if (int.TryParse(offsetValue, out var offset))
                {
                    return offset;
                }
            }
            return 0; // Default to UTC if no offset provided
        }

        private void ConvertToUtc(object obj, int offsetMinutes)
        {
            if (obj == null) return;
            var type = obj.GetType();
            if (type.IsPrimitive || type == typeof(string)) return;

            foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!prop.CanRead || !prop.CanWrite || prop.GetIndexParameters().Length > 0) continue;

                try
                {
                    if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                    {
                        var value = prop.GetValue(obj);
                        if (value is DateTime dt && dt != DateTime.MinValue)
                        {
                            if (dt.Kind == DateTimeKind.Unspecified)
                            {
                                prop.SetValue(obj, DateTime.SpecifyKind(dt, DateTimeKind.Utc));
                            }
                        }
                    }
                    else if (!prop.PropertyType.IsPrimitive && prop.PropertyType != typeof(string))
                    {
                        var value = prop.GetValue(obj);
                        if (value != null)
                        {
                            if (value is System.Collections.IEnumerable enumerable && !(value is string))
                            {
                                foreach (var item in enumerable) ConvertToUtc(item, offsetMinutes);
                            }
                            else
                            {
                                ConvertToUtc(value, offsetMinutes);
                            }
                        }
                    }
                }
                catch { }
            }
        }

        private void ConvertFromUtc(object obj, int offsetMinutes)
        {
            if (obj == null) return;
            var type = obj.GetType();
            if (type.IsPrimitive || type == typeof(string)) return;

            foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!prop.CanRead || prop.GetIndexParameters().Length > 0) continue;

                try
                {
                    if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                    {
                        if (!prop.CanWrite) continue;
                        var value = prop.GetValue(obj);
                        if (value is DateTime dt && dt != DateTime.MinValue)
                        {
                            var utcDt = dt.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(dt, DateTimeKind.Utc) : dt;
                            var localDt = utcDt.AddMinutes(-offsetMinutes);
                            prop.SetValue(obj, DateTime.SpecifyKind(localDt, DateTimeKind.Unspecified));
                        }
                    }
                    else if (!prop.PropertyType.IsPrimitive && prop.PropertyType != typeof(string))
                    {
                        var value = prop.GetValue(obj);
                        if (value != null)
                        {
                            if (value is System.Collections.IEnumerable enumerable && !(value is string))
                            {
                                foreach (var item in enumerable) ConvertFromUtc(item, offsetMinutes);
                            }
                            else
                            {
                                ConvertFromUtc(value, offsetMinutes);
                            }
                        }
                    }
                }
                catch { }
            }
        }
    }
}
