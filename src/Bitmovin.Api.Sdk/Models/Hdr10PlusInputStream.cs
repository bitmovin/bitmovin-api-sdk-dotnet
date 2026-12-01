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
    /// **BETA:** HDR10+ support is a beta feature. Hdr10PlusInputStream bundles an input video with a JSON file containing HDR10+ metadata. 
    /// </summary>
    public class Hdr10PlusInputStream : InputStream
    {
        [JsonProperty(PropertyName = "type")]
#pragma warning disable CS0414
        private readonly string _type = "HDR10_PLUS";
#pragma warning restore CS0414

        /// <summary>
        /// Id of input (required)
        /// </summary>
        [JsonProperty(PropertyName = "inputId")]
        public string InputId { get; set; }

        /// <summary>
        /// Path to the HDR10 input video file. (required)
        /// </summary>
        [JsonProperty(PropertyName = "videoInputPath")]
        public string VideoInputPath { get; set; }

        /// <summary>
        /// Path to the HDR10+ JSON metadata file. (required)
        /// </summary>
        [JsonProperty(PropertyName = "metadataInputPath")]
        public string MetadataInputPath { get; set; }

        /// <summary>
        /// Specifies the strategy for selecting a video stream from the input file. Only AUTO, POSITION_ABSOLUTE and VIDEO_RELATIVE are supported.
        /// </summary>
        [JsonProperty(PropertyName = "selectionMode")]
        public StreamSelectionMode? SelectionMode { get; set; }

        /// <summary>
        /// Position of the video stream to be selected from the input file (zero-based). Must not be set in combination with selectionMode &#39;AUTO&#39;, defaults to 0 for any other selectionMode. Only used with selectionMode POSITION_ABSOLUTE and VIDEO_RELATIVE.
        /// </summary>
        [JsonProperty(PropertyName = "position")]
        public int? Position { get; set; }
    }
}
