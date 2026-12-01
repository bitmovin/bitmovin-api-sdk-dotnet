using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using RestEase;
using Bitmovin.Api.Sdk.Common;

namespace Bitmovin.Api.Sdk.Encoding.Encodings.InputStreams.Hdr10Plus
{
    /// <summary>
    /// API for Hdr10PlusApi
    /// </summary>
    public class Hdr10PlusApi
    {
        private readonly IHdr10PlusApiClient _apiClient;

        /// <summary>
        /// Initializes a new instance of the Hdr10PlusApi class
        /// </summary>
        /// <param name="apiClientFactory">The API client factory</param>
        public Hdr10PlusApi(IBitmovinApiClientFactory apiClientFactory)
        {
            _apiClient = apiClientFactory.CreateClient<IHdr10PlusApiClient>();
        }

        /// <summary>
        /// Fluent builder for creating an instance of Hdr10PlusApi
        /// </summary>
        public static BitmovinApiBuilder<Hdr10PlusApi> Builder => new BitmovinApiBuilder<Hdr10PlusApi>();

        /// <summary>
        /// Create HDR10+ Input Stream
        /// </summary>
        /// <param name="encodingId">Id of the encoding. (required)</param>
        /// <param name="hdr10PlusInputStream">The HDR10+ input stream to be created</param>
        public async Task<Models.Hdr10PlusInputStream> CreateAsync(string encodingId, Models.Hdr10PlusInputStream hdr10PlusInputStream)
        {
            return await _apiClient.CreateAsync(encodingId, hdr10PlusInputStream);
        }

        /// <summary>
        /// Delete HDR10+ Input Stream
        /// </summary>
        /// <param name="encodingId">Id of the encoding. (required)</param>
        /// <param name="hdr10PlusInputStreamId">Id of the HDR10+ input stream. (required)</param>
        public async Task<Models.BitmovinResponse> DeleteAsync(string encodingId, string hdr10PlusInputStreamId)
        {
            return await _apiClient.DeleteAsync(encodingId, hdr10PlusInputStreamId);
        }

        /// <summary>
        /// Get HDR10+ Input Stream details
        /// </summary>
        /// <param name="encodingId">Id of the encoding. (required)</param>
        /// <param name="hdr10PlusInputStreamId">Id of the HDR10+ input stream. (required)</param>
        public async Task<Models.Hdr10PlusInputStream> GetAsync(string encodingId, string hdr10PlusInputStreamId)
        {
            return await _apiClient.GetAsync(encodingId, hdr10PlusInputStreamId);
        }

        /// <summary>
        /// List HDR10+ Input Streams
        /// </summary>
        /// <param name="encodingId">Id of the encoding. (required)</param>
        /// <param name="queryParams">The query parameters for sorting, filtering and paging options (optional)</param>
        public async Task<Models.PaginationResponse<Models.Hdr10PlusInputStream>> ListAsync(string encodingId, params Func<ListQueryParams, ListQueryParams>[] queryParams)
        {
            ListQueryParams q = new ListQueryParams();

            foreach (var builderFunc in queryParams)
            {
                builderFunc(q);
            }

            return await _apiClient.ListAsync(encodingId, q);
        }

        internal interface IHdr10PlusApiClient
        {
            [Post("/encoding/encodings/{encoding_id}/input-streams/hdr10-plus")]
            [AllowAnyStatusCode]
            Task<Models.Hdr10PlusInputStream> CreateAsync([Path("encoding_id")] string encodingId, [Body] Models.Hdr10PlusInputStream hdr10PlusInputStream);

            [Delete("/encoding/encodings/{encoding_id}/input-streams/hdr10-plus/{hdr10_plus_input_stream_id}")]
            [AllowAnyStatusCode]
            Task<Models.BitmovinResponse> DeleteAsync([Path("encoding_id")] string encodingId, [Path("hdr10_plus_input_stream_id")] string hdr10PlusInputStreamId);

            [Get("/encoding/encodings/{encoding_id}/input-streams/hdr10-plus/{hdr10_plus_input_stream_id}")]
            [AllowAnyStatusCode]
            Task<Models.Hdr10PlusInputStream> GetAsync([Path("encoding_id")] string encodingId, [Path("hdr10_plus_input_stream_id")] string hdr10PlusInputStreamId);

            [Get("/encoding/encodings/{encoding_id}/input-streams/hdr10-plus")]
            [AllowAnyStatusCode]
            Task<Models.PaginationResponse<Models.Hdr10PlusInputStream>> ListAsync([Path("encoding_id")] string encodingId, [QueryMap(SerializationMethod = QuerySerializationMethod.Serialized)] IDictionary<String, Object> queryParams);
        }

        /// <summary>
        /// Query parameters for List
        /// </summary>
        public class ListQueryParams : Dictionary<string,Object>
        {
            /// <summary>
            /// Index of the first item to return, starting at 0. Default is 0
            /// </summary>
            public ListQueryParams Offset(int? offset) => SetQueryParam("offset", offset);

            /// <summary>
            /// Maximum number of items to return. Default is 25, maximum is 100
            /// </summary>
            public ListQueryParams Limit(int? limit) => SetQueryParam("limit", limit);

            private ListQueryParams SetQueryParam<T>(string key, T value)
            {
                if (value != null)
                {
                    this[key] = value;
                }

                return this;
            }
        }
    }
}
