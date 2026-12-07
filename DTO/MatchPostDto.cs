using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class MatchPostDto
    {
        public int SubstitutionRequestId { get; set; }
        public int TeacherId { get; set; }

        [Range(0, 100)]
        public int Score { get; set; }
    }
}