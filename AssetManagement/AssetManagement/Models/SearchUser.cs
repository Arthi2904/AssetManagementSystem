namespace AssetManagement.Models
{
    public class SearchUser
    {
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserGender { get; set; }
        public string? UserRole { get; set; }
        public string? UserStatus { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
    }
}
