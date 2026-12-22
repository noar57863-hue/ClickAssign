namespace DTO
{
    public class SchoolPostDto
    {
        public string Name { get; set; } = string.Empty;
        public int SchoolTypeId { get; set; }
        public int ManagerId { get; set; }
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}