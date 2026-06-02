namespace AssetManagement.Models
{
    public class AssetDetails
    {
        public int AssetId { get; set; }
        public string? AssetName { get; set; }
        public int CategoryId { get; set; }
        public DateOnly? PurchaseDate { get; set; }
        public decimal? Price { get; set; }
       
    }
}
