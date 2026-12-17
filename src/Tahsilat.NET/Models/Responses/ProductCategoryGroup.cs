using Newtonsoft.Json;
using System.Collections.Generic;

namespace Tahsilat.NET.Models.Responses
{
    public class ProductCategoryGroup
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("categories")]
        public List<ProductCategory> Categories { get; set; }
    }
}
