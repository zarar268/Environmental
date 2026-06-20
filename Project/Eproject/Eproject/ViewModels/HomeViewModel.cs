using Eproject.Models;

namespace Eproject.ViewModels
{
    public class HomeViewModel
    {
        public List<Survey> LatestSurveys { get; set; } = new List<Survey>();
        public List<Competition> ActiveCompetitions { get; set; } = new List<Competition>();
        public List<Participation> RecentWinners { get; set; } = new List<Participation>();
        public List<User> RecentRespondents { get; set; } = new List<User>();
        public int TotalSurveys { get; set; }
        public int TotalParticipations { get; set; }
    }
}
