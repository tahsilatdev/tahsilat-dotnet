using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Tahsilat.NET.Infrastructure.Http;
using Tahsilat.NET.Models.Common;
using Tahsilat.NET.Models.Requests;
using Tahsilat.NET.Models.Responses;
using Tahsilat.NET.Services.Interfaces;

namespace Tahsilat.NET.Services.Implementations
{
    internal class ProductService : BaseService, IProductService
    {
        public ProductService(ITahsilatHttpClient http) : base(http) { }

        public async Task<ProductResponse> CreateAsync(ProductCreateRequest request, CancellationToken ct = default)
        {
            var req = CreatePost("products", request);
            var response = await _http.SendAndReadAsync<ApiResponse<ProductResponse>>(req, ct).ConfigureAwait(false);
            return response?.Data;
        }

        public async Task<ProductResponse> UpdateAsync(long productId, ProductUpdateRequest request, CancellationToken ct = default)
        {
            var req = CreatePost($"products/{productId}", request);
            var response = await _http.SendAndReadAsync<ApiResponse<ProductResponse>>(req, ct).ConfigureAwait(false);
            return response?.Data;
        }

        public async Task<ProductResponse> GetAsync(long productId, CancellationToken ct = default)
        {
            var req = CreateGet($"products/{productId}");
            var response = await _http.SendAndReadAsync<ApiResponse<ProductResponse>>(req, ct).ConfigureAwait(false);
            return response?.Data;
        }

        public async Task<ProductSearchResponse> SearchAsync(ProductSearchRequest request = null, CancellationToken ct = default)
        {
            var req = CreateGet("products/search", request);
            var response = await _http.SendAndReadAsync<ApiResponse<ProductSearchResponse>>(req, ct).ConfigureAwait(false);
            return response?.Data;
        }

        public async Task<bool> DeleteAsync(long productId, CancellationToken ct = default)
        {
            var req = CreateDelete($"products/{productId}");
            var response = await _http.SendAndReadAsync<ApiResponse<object>>(req, ct).ConfigureAwait(false);
            return response?.Status ?? false;
        }

        public async Task<ProductResponse> UpdateMetadataAsync(long productId, List<Dictionary<string, object>> metadata, CancellationToken ct = default)
        {
            var req = CreatePost($"products/update-metadata/{productId}", new ProductMetadataUpdateRequest(metadata));
            var response = await _http.SendAndReadAsync<ApiResponse<ProductResponse>>(req, ct).ConfigureAwait(false);
            return response?.Data;
        }

        public async Task<List<ProductCategoryGroup>> ListCategoriesAsync(CancellationToken ct = default)
        {
            var req = CreateGet("products/categories");
            var response = await _http.SendAndReadAsync<ApiResponse<List<ProductCategoryGroup>>>(req, ct).ConfigureAwait(false);
            return response?.Data;
        }

        // Sync wrappers

        public ProductResponse Create(ProductCreateRequest request)
        {
            var req = CreatePost("products", request);
            var response = _http.SendAndRead<ApiResponse<ProductResponse>>(req);
            return response?.Data;
        }

        public ProductResponse Update(long productId, ProductUpdateRequest request)
        {
            var req = CreatePost($"products/{productId}", request);
            var response = _http.SendAndRead<ApiResponse<ProductResponse>>(req);
            return response?.Data;
        }

        public ProductResponse Get(long productId)
        {
            var req = CreateGet($"products/{productId}");
            var response = _http.SendAndRead<ApiResponse<ProductResponse>>(req);
            return response?.Data;
        }

        public ProductSearchResponse Search(ProductSearchRequest request = null)
        {
            var req = CreateGet("products/search", request);
            var response = _http.SendAndRead<ApiResponse<ProductSearchResponse>>(req);
            return response?.Data;
        }

        public bool Delete(long productId)
        {
            var req = CreateDelete($"products/{productId}");
            var response = _http.SendAndRead<ApiResponse<object>>(req);
            return response?.Status ?? false;
        }

        public ProductResponse UpdateMetadata(long productId, List<Dictionary<string, object>> metadata)
        {
            var req = CreatePost($"products/update-metadata/{productId}", new ProductMetadataUpdateRequest(metadata));
            var response = _http.SendAndRead<ApiResponse<ProductResponse>>(req);
            return response?.Data;
        }

        public List<ProductCategoryGroup> ListCategories()
        {
            var req = CreateGet("products/categories");
            var response = _http.SendAndRead<ApiResponse<List<ProductCategoryGroup>>>(req);
            return response?.Data;
        }
    }
}
