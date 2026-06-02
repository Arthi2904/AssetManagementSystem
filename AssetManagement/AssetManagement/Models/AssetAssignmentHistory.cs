namespace AssetManagement.Models
{
    public class AssetAssignmentHistory
    {
        public int AssignmentId {  get; set; }
        public int AssetId { get; set; }
        public string? AssetName { get; set; }
        public string? UserId { get; set; }
        public string? AssetStatus { get; set; }
        public string? UserName { get; set; }
        public string? AssignedDate { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public string? CreatedBy { get; set; }
    }
}
