using Microsoft.AspNetCore.Http;
namespace DTO
{
    public class TeacherPostDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public int SeniorityYears { get; set; }
        public string City { get; set; } = string.Empty;
        public decimal MinHourlyRate { get; set; }
        public bool IsLookingForWork { get; set; } = true;
        public bool WantsSmartAgent { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}