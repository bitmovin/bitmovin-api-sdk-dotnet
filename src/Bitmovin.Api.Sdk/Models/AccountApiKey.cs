using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using JsonSubTypes;
using Newtonsoft.Json;

using Bitmovin.Api.Sdk.Common;
using Bitmovin.Api.Sdk.Models;

namespace Bitmovin.Api.Sdk.Models
{
    /// <summary>
    /// API key of the account. &#x60;name&#x60; holds the optional name given when the key was created (see &#x60;AccountApiKeyCreateRequest&#x60;); it is &#x60;null&#x60; for keys created without a name and cannot be changed afterwards.
    /// </summary>
    public class AccountApiKey : BitmovinResource
    {
        /// <summary>
        /// Key value for authentication with the Bitmovin API (required)
        /// </summary>
        [JsonProperty(PropertyName = "value")]
        public string Value { get; set; }
    }
}
