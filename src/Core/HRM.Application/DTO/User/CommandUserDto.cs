
namespace HRM.Application
{
    public class CommandUserDto
    {
        public int Id { get; set; }
        public required int CompanyId { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public bool IsActive { get; set; }
        public bool IsAdmin { get; set; }
        public required DateTime JoinDate { get; set; }
        public required int EntryUserID { get; set; }
        public required DateTime EntryDate { get; set; }
        public int? UpdateUserId { get; set; }
        public DateTime? UpdateDate { get; set; }
        public CommandUserDetailsDto? UserDetails { get; set; } = default!;
    }
}

