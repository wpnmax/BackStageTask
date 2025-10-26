namespace BackStageAbfStore.Api.Context.Models;

public class Product
{
    public Guid Id { get; set; }
    
    public string? ImageUrl { get; set; }
    public required string Section { get; set; }
    public required string SubSection { get; set; }
    
    public required string Name { get; set; }
    public required decimal UnitPrice { get; set; }
    public required decimal Weight { get; set; }
    public required int Pcs { get; set; }
    
    public Guid BrandId { get; set; }
    public required Brand Brand { get; set; }
}