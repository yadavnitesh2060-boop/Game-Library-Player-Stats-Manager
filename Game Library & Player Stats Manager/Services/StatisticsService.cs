


using Game_Library___Player_Stats_Manager.Interfaces;
using Game_Library___Player_Stats_Manager.Models;
using Game_Library___Player_Stats_Manager.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;



namespace Game_Library___Player_Stats_Manager.Services
{
    public class StatisticsService : IStatisticsService
    {
        // Store Game Statistics
        private List<GameStatistics> statistics =
            new List<GameStatistics>();

        // Create Logger
        private LoggerService logger = new LoggerService();

        // Input Validation Method
        private bool ValidateStatistics(GameStatistics stats)
        {
            if (string.IsNullOrWhiteSpace(stats.playerId))
            {
                Console.WriteLine("Error: Player ID cannot be empty!");
                return false;
            }

            if (stats.gamesPlayed < 0 ||
                stats.gamesWon < 0 ||
                stats.gamesLost < 0 ||
                stats.totalScore < 0)
            {
                Console.WriteLine("Error: Negative values are not allowed!");
                return false;
            }

            if (stats.gamesWon + stats.gamesLost > stats.gamesPlayed)
            {
                Console.WriteLine(
                    "Error: Games Won + Games Lost cannot exceed Games Played!");
                return false;
            }

            return true;
        }

        // Add Statistics Method
        public void AddStatistics(GameStatistics stats)
        {
            if (!ValidateStatistics(stats))
            {
                return;
            }

            GameStatistics? existing = statistics.Find(s =>
                s.playerId.Equals(
                    stats.playerId,
                    StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                Console.WriteLine("Statistics already exist for this Player!");
                return;
            }

            statistics.Add(stats);

            Console.WriteLine("Statistics Added Successfully!");
            // Save Log
            logger.WriteLog("Statistics Added Successfully: " + stats.playerId);
        }

        // Update Statistics Method
        public void UpdateStatistics(
            string playerId,
            int gamesPlayed,
            int gamesWon,
            int gamesLost,
            int totalScore)
        {
            GameStatistics? stats = statistics.Find(s =>
                s.playerId.Equals(
                    playerId,
                    StringComparison.OrdinalIgnoreCase));

            if (stats == null)
            {
                Console.WriteLine("Statistics Not Found!");
                return;
            }

            GameStatistics updatedStats = new GameStatistics(
                playerId,
                gamesPlayed,
                gamesWon,
                gamesLost,
                totalScore
            );

            if (!ValidateStatistics(updatedStats))
            {
                return;
            }

            stats.gamesPlayed = gamesPlayed;
            stats.gamesWon = gamesWon;
            stats.gamesLost = gamesLost;
            stats.totalScore = totalScore;

            Console.WriteLine("Statistics Updated Successfully!");
            // Save Log
            logger.WriteLog("Statistics Updated Successfully: " + playerId);
        }

        // Display Statistics Method
        public void DisplayStatistics()
        {
            Console.WriteLine("\n===== All Game Statistics =====");

            if (statistics.Count == 0)
            {
                Console.WriteLine("No Statistics Available!");
                return;
            }

            foreach (GameStatistics stats in statistics)
            {
                Console.WriteLine("Player ID: " + stats.playerId);
                Console.WriteLine("Games Played: " + stats.gamesPlayed);
                Console.WriteLine("Games Won: " + stats.gamesWon);
                Console.WriteLine("Games Lost: " + stats.gamesLost);
                Console.WriteLine("Total Score: " + stats.totalScore);
                Console.WriteLine();
            }
        }
        private List<GameStatistics> Statistics = new List<GameStatistics>();
        // 1. Search Statistics Method
        public void SearchStatistics(string playerId)
        {
            GameStatistics? stats = statistics.Find(s =>
                s.playerId.Equals(
                    playerId,
                    StringComparison.OrdinalIgnoreCase));

            if (stats != null)
            {
                Console.WriteLine("\n===== Statistics Found =====");
                Console.WriteLine("Player ID: " + stats.playerId);
                Console.WriteLine("Games Played: " + stats.gamesPlayed);
                Console.WriteLine("Games Won: " + stats.gamesWon);
                Console.WriteLine("Games Lost: " + stats.gamesLost);
                Console.WriteLine("Total Score: " + stats.totalScore);
            }
            else
            {
                Console.WriteLine("Statistics Not Found!");
            }
        }
        // 2. Delete Statistics Method
        public void DeleteStatistics(string playerId)
        {
            GameStatistics? stats = statistics.Find(s =>
                s.playerId.Equals(
                    playerId,
                    StringComparison.OrdinalIgnoreCase));

            if (stats != null)
            {
                statistics.Remove(stats);
                Console.WriteLine("Statistics Deleted Successfully!");
                // Save Log
                logger.WriteLog("Statistics Deleted Successfully: " + playerId);
            }
            else
            {
                Console.WriteLine("Statistics Not Found!");
            }
        }
        // 3. Calculate Win Percentage
        public void CalculateWinPercentage(string playerId)
        {
            GameStatistics? stats = statistics.Find(s =>
                s.playerId.Equals(
                    playerId,
                    StringComparison.OrdinalIgnoreCase));

            if (stats == null)
            {
                Console.WriteLine("Statistics Not Found!");
                return;
            }

            if (stats.gamesPlayed == 0)
            {
                Console.WriteLine("Win Percentage: 0.00%");
                return;
            }

            double winPercentage =
                (double)stats.gamesWon / stats.gamesPlayed * 100;

            Console.WriteLine(
                "Win Percentage: " + winPercentage.ToString("F2") + "%");
        }

        // Sort Highest Score to Lowest
        public void SortByHighestScore()
        {
            statistics.Sort((a, b) =>
                b.totalScore.CompareTo(a.totalScore));

            Console.WriteLine("\n===== HIGHEST TO LOWEST =====");
            DisplayStatistics();
        }

        // Sort Lowest Score to Highest
        public void SortByLowestScore()
        {
            statistics.Sort((a, b) =>
                a.totalScore.CompareTo(b.totalScore));

            Console.WriteLine("\n===== LOWEST TO HIGHEST =====");
            DisplayStatistics();
        }

        // Leaderboard
        public void DisplayLeaderboard()
        {
            Console.WriteLine("\n========== PLAYER LEADERBOARD ==========");

            if (statistics.Count == 0)
            {
                Console.WriteLine("No Statistics Available!");
                return;
            }

            var leaderboard = statistics
                .OrderByDescending(s => s.totalScore)
                .ToList();

            int rank = 1;

            foreach (GameStatistics stats in leaderboard)
            {
                Console.WriteLine(
                    "Rank: " + rank +
                    " | Player ID: " + stats.playerId +
                    " | Total Score: " + stats.totalScore);

                rank++;
            }
        }
        //  Generate Report
        public void GenerateReport()
        {
            if (statistics.Count == 0)
            {
                Console.WriteLine("No Statistics Available!");
                return;
            }

            StringBuilder report = new StringBuilder();

            int totalGames = 0;
            int totalWins = 0;
            int totalLosses = 0;
            int totalScore = 0;

            report.AppendLine("========== GAME LIBRARY REPORT ==========");
            report.AppendLine("Report Date: " + DateTime.Now);
            report.AppendLine();

            foreach (GameStatistics stats in statistics)
            {
                report.AppendLine("Player ID: " + stats.playerId);
                report.AppendLine("Games Played: " + stats.gamesPlayed);
                report.AppendLine("Games Won: " + stats.gamesWon);
                report.AppendLine("Games Lost: " + stats.gamesLost);
                report.AppendLine("Total Score: " + stats.totalScore);
                report.AppendLine("------------------------------------------");

                totalGames += stats.gamesPlayed;
                totalWins += stats.gamesWon;
                totalLosses += stats.gamesLost;
                totalScore += stats.totalScore;
            }

            report.AppendLine();
            report.AppendLine("========== OVERALL SUMMARY ==========");
            report.AppendLine("Total Players: " + statistics.Count);
            report.AppendLine("Total Games: " + totalGames);
            report.AppendLine("Total Wins: " + totalWins);
            report.AppendLine("Total Losses: " + totalLosses);
            report.AppendLine("Total Score: " + totalScore);

            File.WriteAllText("PlayerReport.txt", report.ToString());

            Console.WriteLine("\nReport Generated Successfully!");
            Console.WriteLine("File Name: PlayerReport.txt");
        }
        // Save Statistics to JSON
        public void SaveStatisticsToJson()
        {
            Directory.CreateDirectory("Data");

            string json = JsonSerializer.Serialize(
                statistics,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText("Data/statistics.json", json);

            Console.WriteLine("Statistics Saved Successfully!");
        }


        //  Load Statistics from JSON
        public void LoadStatisticsFromJson()
        {
            string filePath = "Data/statistics.json";

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Statistics JSON file not found!");
                return;
            }

            try
            {
                string json = File.ReadAllText(filePath);

                List<GameStatistics>? loadedStatistics =
                    JsonSerializer.Deserialize<List<GameStatistics>>(json);

                if (loadedStatistics == null)
                {
                    Console.WriteLine("No Statistics Data Found!");
                    return;
                }

                statistics.Clear();
                statistics.AddRange(loadedStatistics);

                Console.WriteLine("Statistics Loaded Successfully!");
            }
            catch (JsonException)
            {
                Console.WriteLine("Invalid Statistics JSON File!");
            }
        }
    }
}