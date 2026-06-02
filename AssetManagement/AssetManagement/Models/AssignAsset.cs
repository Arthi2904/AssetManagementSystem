using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AssetManagement.Models
{
    public class AssignAsset
    {
        public string? UserId { get; set; }
        public int AssetId { get; set; }
        public DateTime ReturnedDate { get; set; }
        public string? CreatedBy { get; set; }
    }
}
