namespace HRM.Application
{
    public class CommandCompanyDto
    {
        public int Id { get; set; }
        public required string Email { get; set; }
        public required string Name { get; set; }
        public required string Address { get; set; }
        public int Phone { get; set; }
        public required string Web { get; set; }
        public int Fax { get; set; }
        public required string Logo { get; set; }
        public required int EntryUserID { get; set; }
        public required DateTime EntryDate { get; set; }
        public int? UpdateUserId { get; set; }
        public DateTime? UpdateDate { get; set; }
        public CommandUserDto? UserDto { get; set; }
    }
}

