




namespace Game_Library___Player_Stats_Manager.Models
{
    public class GameStatistics
    {
        // Properties
        public string playerId { get; set; }
        public int gamesPlayed { get; set; }
        public int gamesWon { get; set; }
        public int gamesLost { get; set; }
        public int totalScore { get; set; }
        // Constructor
        public GameStatistics(
            string playerId,
            int gamesPlayed,
            int gamesWon,
            int gamesLost,
            int totalScore)
        {
            this.playerId = playerId;
            this.gamesPlayed = gamesPlayed;
            this.gamesWon = gamesWon;
            this.gamesLost = gamesLost;
            this.totalScore = totalScore;
        }
    }
}
