using Entities.Enums;

namespace DTOs.RestPullIntegration
{
    public class RequestParameterDto
    {
        /// <summary> The unique HeaderID of RestPullIntegration.</summary>
        public int HeaderID { get; set; }

        /// <summary> The unique id of RestPullIntegration.</summary>
        public int ID { get; set; }

        /// <summary> The unique ParameterType of RestPullIntegration.</summary>
        public string? ParameterType { get; set; }

        /// <summary> The ParameterName of RestPullIntegration.</summary>
        public string? ParameterName { get; set; }

        /// <summary> The ParameterValue of RestPullIntegration.</summary>
        public string? ParameterValue { get; set; }

        /// <summary> The RequestParameterType of RestPullIntegration.</summary>
        public string? RequestParameterType { get; set; }

        /// <summary> The DataType of RestPullIntegration.</summary>
        public string? DataType { get; set; }

        /// <summary> The IsRequired of RestPullIntegration.</summary>
        public bool IsRequired { get; set; }

        /// <summary> The SortOrder of RestPullIntegration.</summary>
        public int SortOrder { get; set; }

        /// <summary> The Description of RestPullIntegration.</summary>
        public string? Description { get; set; }

        /// <summary> The GraphQLQuery of RestPullIntegration.</summary>
        public string? GraphQLQuery { get; set; }

        /// <summary> The GraphQLVariables of RestPullIntegration.</summary>
        public string? GraphQLVariables { get; set; }

        /// <summary> The DateType of RestPullIntegration.</summary>
        public string? DateType { get; set; }

        /// <summary> The Offset of RestPullIntegration.</summary>
        public int Offset { get; set; }

        /// <summary> The RawBodyType of RestPullIntegration.</summary>
        public RawBodyType? RawBodyType { get; set; }
    }
}
