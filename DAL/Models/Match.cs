
namespace DAL.Models
{
    public class Match
    {
        public int Id { get; set; }
        public int SubstitutionRequestId { get; set; }
        public int TeacherId { get; set; }  
        public int Score { get; set; }
        public bool EmailSent { get; set; }
        public DateTime? EmailSentDate { get; set; }
        public MatchResponse? TeacherResponse { get; set; }

        public SubstitutionRequest? SubstitutionRequest { get; set; }
        public Teacher? Teacher { get; set; }
    }
}