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
    /// ResetLiveManifestTimeShift
    /// </summary>
    public class ResetLiveManifestTimeShift : BitmovinResponse
    {
        /// <summary>
        /// Specifies how many seconds of content remain in the manifest after older segments are removed. At least one segment is always retained. If none of &#x60;residualPeriodInSeconds&#x60;, &#x60;offsetInSeconds&#x60; and &#x60;cutoffDateTime&#x60; is set, all segments except the most recent are removed. For DASH manifests that use SegmentTemplate, the retained duration also includes the value configured for &#x60;liveEdgeOffset&#x60;.  *Note:* &#x60;offsetInSeconds&#x60;, &#x60;residualPeriodInSeconds&#x60; and &#x60;cutoffDateTime&#x60; are mutually exclusive. A request that sets more than one of them is rejected with a bad request error (HTTP 400). 
        /// </summary>
        [JsonProperty(PropertyName = "residualPeriodInSeconds")]
        public double? ResidualPeriodInSeconds { get; set; }

        /// <summary>
        /// Specifies an offset, in seconds, from the start of the live event. All segments before this position are removed from the affected manifests. For example, assume a segment length of 2 seconds and a configured &#x60;timeshift&#x60; of 120 seconds (2 minutes). If the most recent segment is &#x60;segment_80.ts&#x60;, the manifest contains 60 segments, from &#x60;segment_21.ts&#x60; through &#x60;segment_80.ts&#x60;. Setting &#x60;offsetInSeconds&#x60; to &#x60;120&#x60; sets the target segment number to 60 (&#x60;targetSegmentNumber &#x3D; offsetInSeconds / segmentLength&#x60;). All segments before &#x60;segment_60.ts&#x60; are removed. Each affected manifest then contains &#x60;segment_60.ts&#x60; through &#x60;segment_80.ts&#x60;.  *Note:* &#x60;offsetInSeconds&#x60;, &#x60;residualPeriodInSeconds&#x60; and &#x60;cutoffDateTime&#x60; are mutually exclusive. A request that sets more than one of them is rejected with a bad request error (HTTP 400). 
        /// </summary>
        [JsonProperty(PropertyName = "offsetInSeconds")]
        public double? OffsetInSeconds { get; set; }

        /// <summary>
        /// Specifies the cut position as a UTC timestamp, expressed in ISO 8601 format: YYYY-MM-DDThh:mm:ssZ. The timestamp refers to the &#x60;EXT-X-PROGRAM-DATE-TIME&#x60; values as written to the HLS playlists. All segments that start at or before this timestamp are removed from the affected manifests, so the first remaining segment is the first one that starts after it. To keep a segment that starts exactly at the timestamp, choose a value slightly before it. The cut is applied to all affected manifests, including DASH manifests and HLS manifests that do not contain &#x60;EXT-X-PROGRAM-DATE-TIME&#x60; tags. A timestamp in the future resets the manifests at the current live position. A timestamp before the start of the current time-shift window removes nothing. The request is rejected with a conflict error (HTTP 409) while the start time of the live stream is not yet known, e.g. shortly after the live encoding was started.  *Note:* &#x60;offsetInSeconds&#x60;, &#x60;residualPeriodInSeconds&#x60; and &#x60;cutoffDateTime&#x60; are mutually exclusive. A request that sets more than one of them is rejected with a bad request error (HTTP 400). 
        /// </summary>
        [JsonProperty(PropertyName = "cutoffDateTime")]
        public DateTime? CutoffDateTime { get; set; }

        /// <summary>
        /// If set to true, the &#x60;EXT-X-MEDIA-SEQUENCE&#x60; of all media playlists (video, audio, subtitles and I-frame) of the affected HLS manifests restarts at 0 after the removal. The first remaining segment gets media sequence number 0 and counting continues from there. Segment file names and URIs do not change. Each reset with this flag restarts the media sequence at 0. A later reset without this flag keeps counting from the restarted value. This only applies to HLS manifests. DASH manifests are reset as usual and ignore this flag.  *Note:* A decreasing media sequence number violates the HLS specification (RFC 8216), so players that already play the manifest may stall. Use this flag only before playback of the manifest starts. 
        /// </summary>
        [JsonProperty(PropertyName = "resetMediaSequence")]
        public bool? ResetMediaSequence { get; set; }

        /// <summary>
        /// The IDs of the manifests to update. If omitted, all supported manifests associated with the encoding are updated. HLS live manifests are supported. DASH live manifests require encoder version 2.235.0 or later.
        /// </summary>
        [JsonProperty(PropertyName = "manifestIds")]
        public List<string> ManifestIds { get; set; } = new List<string>();

        /// <summary>
        /// If set to true, the Progressive muxing start position will be shifted to the start of the first remaining segment after the removal.  NOTE: This only works for Progressive MP4 muxings.
        /// </summary>
        [JsonProperty(PropertyName = "shiftProgressiveMuxingStartPosition")]
        public bool? ShiftProgressiveMuxingStartPosition { get; set; }
    }
}
