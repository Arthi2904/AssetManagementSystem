using Microsoft.AspNetCore.Http.HttpResults;

namespace AssetManagement.Models
{
    public class AddAsset
    {
        public string? AssetName { get; set; }
        public int CategoryId { get; set; }
        public DateOnly? PurchaseDate { get; set; }
        public decimal? Price { get; set; }
        public string? AssetStatus { get; set; }
        public string? CreatedBy { get; set; }
       
    }
}
