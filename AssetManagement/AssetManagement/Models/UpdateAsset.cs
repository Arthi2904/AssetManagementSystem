namespace AssetManagement.Models
{
    public class UpdateAsset
    {
        public string? AssetName { get; set; }
        public int CategoryId { get; set; }
        public string? AssetStatus { get; set; }
        public DateOnly? PurchaseDate { get; set; }
        public decimal? Price { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
