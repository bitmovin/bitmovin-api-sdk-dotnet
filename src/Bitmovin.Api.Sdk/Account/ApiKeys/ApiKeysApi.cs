using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using RestEase;
using Bitmovin.Api.Sdk.Common;

namespace Bitmovin.Api.Sdk.Account.ApiKeys
{
    /// <summary>
    /// API for ApiKeysApi
    /// </summary>
    public class ApiKeysApi
    {
        private readonly IApiKeysApiClient _apiClient;

        /// <summary>
        /// Initializes a new instance of the ApiKeysApi class
        /// </summary>
        /// <param name="apiClientFactory">The API client factory</param>
        public ApiKeysApi(IBitmovinApiClientFactory apiClientFactory)
        {
            _apiClient = apiClientFactory.CreateClient<IApiKeysApiClient>();
        }

        /// <summary>
        /// Fluent builder for creating an instance of ApiKeysApi
        /// </summary>
        public static BitmovinApiBuilder<ApiKeysApi> Builder => new BitmovinApiBuilder<ApiKeysApi>();

        /// <summary>
        /// Create Api Key
        /// </summary>
        /// <param name="accountApiKeyCreateRequest">Optional API key properties. Omitting the body or sending an empty object creates an API key without a name.</param>
        public async Task<Models.AccountApiKey> CreateAsync(Models.AccountApiKeyCreateRequest accountApiKeyCreateRequest = null)
        {
            return await _apiClient.CreateAsync(accountApiKeyCreateRequest);
        }

        /// <summary>
        /// Delete Api Key
        /// </summary>
        /// <param name="apiKeyId">Id of the api key (required)</param>
        public async Task<Models.BitmovinResponse> DeleteAsync(string apiKeyId)
        {
            return await _apiClient.DeleteAsync(apiKeyId);
        }

        /// <summary>
        /// Get Api Key
        /// </summary>
        /// <param name="apiKeyId">Id of the api key (required)</param>
        public async Task<Models.AccountApiKey> GetAsync(string apiKeyId)
        {
            return await _apiClient.GetAsync(apiKeyId);
        }

        /// <summary>
        /// List Api Keys
        /// </summary>
        public async Task<Models.PaginationResponse<Models.AccountApiKey>> ListAsync()
        {
            return await _apiClient.ListAsync();
        }

        internal interface IApiKeysApiClient
        {
            [Post("/account/api-keys")]
            [AllowAnyStatusCode]
            Task<Models.AccountApiKey> CreateAsync([Body] Models.AccountApiKeyCreateRequest accountApiKeyCreateRequest);

            [Delete("/account/api-keys/{api_key_id}")]
            [AllowAnyStatusCode]
            Task<Models.BitmovinResponse> DeleteAsync([Path("api_key_id")] string apiKeyId);

            [Get("/account/api-keys/{api_key_id}")]
            [AllowAnyStatusCode]
            Task<Models.AccountApiKey> GetAsync([Path("api_key_id")] string apiKeyId);

            [Get("/account/api-keys")]
            [AllowAnyStatusCode]
            Task<Models.PaginationResponse<Models.AccountApiKey>> ListAsync();
        }
    }
}
