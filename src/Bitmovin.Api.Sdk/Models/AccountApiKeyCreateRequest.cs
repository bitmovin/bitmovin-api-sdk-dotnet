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
    /// AccountApiKeyCreateRequest
    /// </summary>
    public class AccountApiKeyCreateRequest
    {
        /// <summary>
        /// Optional human-readable name of the API key, e.g. to tell keys apart in the dashboard. Allowed characters are ASCII letters, digits, spaces and &#x60;_ - . , : ( ) # / @ +&#x60;. The name must not start with &#x60;+&#x60;, &#x60;-&#x60; or &#x60;@&#x60; (leading spaces are ignored for this check). Leading and trailing whitespace is trimmed and a blank name is treated as no name. Names do not have to be unique and cannot be changed after the API key has been created. An invalid name results in a &#x60;400 Bad Request&#x60;.
        /// </summary>
        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }
    }
}
