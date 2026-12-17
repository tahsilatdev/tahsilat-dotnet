using System.Net;
using Tahsilat.NET.Models.Requests;
using Xunit;

namespace Tahsilat.NET.Tests
{
    public class ProductCategoryTests
    {
        private const string ProductJson =
            "{\"status\":true,\"data\":{\"id\":55195540441484,\"category_id\":203,\"category_name\":\"Ayakkabı ve Çanta\"}}";

        private const string CategoriesJson =
            "{\"status\":true,\"data\":[{\"id\":1,\"name\":\"Dijital Ürünler\",\"categories\":[" +
            "{\"id\":101,\"name\":\"Genel Dijital Hizmetler\",\"description\":\"Genel.\",\"is_default\":true}]}," +
            "{\"id\":2,\"name\":\"Fiziksel Ürünler\",\"categories\":[" +
            "{\"id\":203,\"name\":\"Ayakkabı ve Çanta\",\"description\":\"Bot, çanta.\",\"is_default\":false}]}]}";

        [Fact]
        public async Task Create_SendsCategoryAndReadsItBack()
        {
            var (client, http) = TestClient.WithToken();
            http.Enqueue(HttpStatusCode.OK, ProductJson);

            var product = await client.Products.CreateAsync(
                new ProductCreateRequest { ProductName = "Deri Çanta", Price = 100000, CategoryId = 203 });

            Assert.Equal("203", http.Requests.Last().Form["category_id"]);
            Assert.Equal(203, product.CategoryId);
            Assert.Equal("Ayakkabı ve Çanta", product.CategoryName);
        }

        [Fact]
        public async Task CreateAndUpdate_WithoutCategory_DoNotSendTheField()
        {
            var (client, http) = TestClient.WithToken();
            http.Enqueue(HttpStatusCode.OK, ProductJson);
            http.Enqueue(HttpStatusCode.OK, ProductJson);

            await client.Products.CreateAsync(new ProductCreateRequest { ProductName = "Deri Çanta", Price = 100000 });
            Assert.DoesNotContain("category_id", http.Requests.Last().Form.Keys);

            await client.Products.UpdateAsync(55195540441484, new ProductUpdateRequest { Price = 90000 });
            Assert.DoesNotContain("category_id", http.Requests.Last().Form.Keys);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ListCategories_ReadsGroupsAndCategories(bool useAsync)
        {
            var (client, http) = TestClient.WithToken();
            http.Enqueue(HttpStatusCode.OK, CategoriesJson);

            var groups = useAsync
                ? await client.Products.ListCategoriesAsync()
                : client.Products.ListCategories();

            Assert.EndsWith("/products/categories", http.Requests.Last().Path);
            Assert.Equal(2, groups.Count);
            Assert.True(groups[0].Categories[0].IsDefault);
            Assert.Equal("Fiziksel Ürünler", groups[1].Name);
            Assert.Equal(203, groups[1].Categories[0].Id);
            Assert.Equal("Bot, çanta.", groups[1].Categories[0].Description);
            Assert.False(groups[1].Categories[0].IsDefault);
        }
    }
}
