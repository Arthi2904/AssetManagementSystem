namespace AssetManagement.Models
{
    public class UserData
    {
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public  string? UserGender { get; set; }
        public string? UserRole { get; set; }
        public string? UserStatus { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }

    }
}
