using System;

namespace AssetManagement.Models
{
    public class SearchAsset
    {
        public int AssetId { get; set; }
        public string? AssetName { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal Price { get; set; }
        public string? AssetStatus { get; set; }
        public string? AssignedDate {  get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
    }
}
