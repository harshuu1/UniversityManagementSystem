using System;
using System.Collections.Generic;

namespace Entities.Models.CreationResponse
{
    public class CreationResponseModel<T>
    {
        /// <summary> The ID of the created entity.</summary>
        public T? Id { get; set; }

        /// <summary> The response message describing the result.</summary>
        public string? Message { get; set; }

        /// <summary> The URL to redirect after successful creation.</summary>
        public string? RedirectUrl { get; set; }

        /// <summary> Indicates whether the create operation was successful.</summary>
        public bool Success { get; set; }

        /// <summary> Additional data related to the creation response.</summary>
        public List<string>? ExtraData { get; set; }
    }

    public class CreationResponseModel
    {
        /// <summary> The ID of the created entity.</summary>
        public int Id { get; set; }

        /// <summary> The response message describing the result.</summary>
        public string? Message { get; set; }

        /// <summary> The URL to redirect after successful creation.</summary>
        public string? RedirectUrl { get; set; }

        /// <summary> Indicates whether the create operation was successful.</summary>
        public bool Success { get; set; }

        /// <summary> Additional data related to the creation response.</summary>
        public List<string>? ExtraData { get; set; }
    }
}
