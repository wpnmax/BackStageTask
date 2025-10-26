using System.Text.Json.Serialization;

namespace BackStageAbfStore.Api.Context.Models;

public class Brand
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    
    [JsonIgnore]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}