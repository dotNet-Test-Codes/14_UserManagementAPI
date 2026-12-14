namespace _14_UserManagementAPI.DTOs.User
{
    public class UserQueryParameters
    {
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        public string? SortOrder { get; set; }
        public bool? IsActive { get; set; }
        public string? City { get; set; }
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
