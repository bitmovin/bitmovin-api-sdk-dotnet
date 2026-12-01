using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using RestEase;
using Bitmovin.Api.Sdk.Common;
using Bitmovin.Api.Sdk.Account.Organizations.SubOrganizations;
using Bitmovin.Api.Sdk.Account.Organizations.Tenants;
using Bitmovin.Api.Sdk.Account.Organizations.Invitations;
using Bitmovin.Api.Sdk.Account.Organizations.Groups;

namespace Bitmovin.Api.Sdk.Account.Organizations
{
    /// <summary>
    /// API for OrganizationsApi
    /// </summary>
    public class OrganizationsApi
    {
        private readonly IOrganizationsApiClient _apiClient;

        /// <summary>
        /// Initializes a new instance of the OrganizationsApi class
        /// </summary>
        /// <param name="apiClientFactory">The API client factory</param>
        public OrganizationsApi(IBitmovinApiClientFactory apiClientFactory)
        {
            _apiClient = apiClientFactory.CreateClient<IOrganizationsApiClient>();
            SubOrganizations = new SubOrganizationsApi(apiClientFactory);
            Tenants = new TenantsApi(apiClientFactory);
            Invitations = new InvitationsApi(apiClientFactory);
            Groups = new GroupsApi(apiClientFactory);
        }

        /// <summary>
        /// Fluent builder for creating an instance of OrganizationsApi
        /// </summary>
        public static BitmovinApiBuilder<OrganizationsApi> Builder => new BitmovinApiBuilder<OrganizationsApi>();

        /// <summary>
        /// Gets the SubOrganizations API
        /// </summary>
        public SubOrganizationsApi SubOrganizations { get; }
        /// <summary>
        /// Gets the Tenants API
        /// </summary>
        public TenantsApi Tenants { get; }
        /// <summary>
        /// Gets the Invitations API
        /// </summary>
        public InvitationsApi Invitations { get; }
        /// <summary>
        /// Gets the Groups API
        /// </summary>
        public GroupsApi Groups { get; }

        /// <summary>
        /// Add Organization
        /// </summary>
        /// <param name="organization">Organization Details</param>
        public async Task<Models.Organization> CreateAsync(Models.Organization organization)
        {
            return await _apiClient.CreateAsync(organization);
        }

        /// <summary>
        /// Organization Details
        /// </summary>
        /// <param name="organizationId">ID of the organization (required)</param>
        public async Task<Models.Organization> GetAsync(string organizationId)
        {
            return await _apiClient.GetAsync(organizationId);
        }

        /// <summary>
        /// List Organizations
        /// </summary>
        /// <param name="queryParams">The query parameters for sorting, filtering and paging options (optional)</param>
        public async Task<Models.PaginationResponse<Models.Organization>> ListAsync(params Func<ListQueryParams, ListQueryParams>[] queryParams)
        {
            ListQueryParams q = new ListQueryParams();

            foreach (var builderFunc in queryParams)
            {
                builderFunc(q);
            }

            return await _apiClient.ListAsync(q);
        }

        /// <summary>
        /// Update Organization
        /// </summary>
        /// <param name="organizationId">ID of the organization (required)</param>
        /// <param name="updateOrganizationRequest">Organization Details fields to be updated</param>
        public async Task<Models.Organization> UpdateAsync(string organizationId, Models.UpdateOrganizationRequest updateOrganizationRequest)
        {
            return await _apiClient.UpdateAsync(organizationId, updateOrganizationRequest);
        }

        internal interface IOrganizationsApiClient
        {
            [Post("/account/organizations")]
            [AllowAnyStatusCode]
            Task<Models.Organization> CreateAsync([Body] Models.Organization organization);

            [Get("/account/organizations/{organization_id}")]
            [AllowAnyStatusCode]
            Task<Models.Organization> GetAsync([Path("organization_id")] string organizationId);

            [Get("/account/organizations")]
            [AllowAnyStatusCode]
            Task<Models.PaginationResponse<Models.Organization>> ListAsync([QueryMap(SerializationMethod = QuerySerializationMethod.Serialized)] IDictionary<String, Object> queryParams);

            [Put("/account/organizations/{organization_id}")]
            [AllowAnyStatusCode]
            Task<Models.Organization> UpdateAsync([Path("organization_id")] string organizationId, [Body] Models.UpdateOrganizationRequest updateOrganizationRequest);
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
            /// Maximum number of items to return. Default is 100, maximum is 100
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
