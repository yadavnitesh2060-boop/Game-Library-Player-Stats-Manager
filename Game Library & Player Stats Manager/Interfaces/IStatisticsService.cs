


using Game_Library___Player_Stats_Manager.Models;

namespace Game_Library___Player_Stats_Manager.Interfaces
{
    public interface IStatisticsService
    {
        void AddStatistics(GameStatistics stats);

        void UpdateStatistics(
            string playerId,
            int gamesPlayed,
            int gamesWon,
            int gamesLost,
            int totalScore);

        void DisplayStatistics();

        void SearchStatistics(string playerId);

        void DeleteStatistics(string playerId);

        void CalculateWinPercentage(string playerId);

        void SortByHighestScore();

        void SortByLowestScore();

        void DisplayLeaderboard();

        void GenerateReport();

        void SaveStatisticsToJson();

        void LoadStatisticsFromJson();
    }
}
