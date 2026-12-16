using Game_Library___Player_Stats_Manager.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;




using Game_Library___Player_Stats_Manager.Models;

namespace Game_Library___Player_Stats_Manager.Services
{
    public class PlayerService
    {
        // Store Players
        private List<Player> players = new List<Player>();

        // Create Logger
        private LoggerService logger = new LoggerService();

        // Add Player Method
        public void AddPlayer(Player player)
        {
            players.Add(player);

            Console.WriteLine("Player Added Successfully!");
            logger.WriteLog("Player Added Successfully: " + player.playerId);
        }

        // Display Players Method
        public void DisplayPlayers()
        {
            Console.WriteLine("\n===== All Players =====");

            foreach (Player player in players)
            {
                Console.WriteLine("Player ID: " + player.playerId);
                Console.WriteLine("Username: " + player.username);
                Console.WriteLine();
            }
        }

        // Search Player Method
        public void SearchPlayer(string searchValue)
        {
            Player? foundPlayer = players.Find(p =>
                p.playerId.Equals(searchValue, StringComparison.OrdinalIgnoreCase) ||
                p.username.Equals(searchValue, StringComparison.OrdinalIgnoreCase));

            if (foundPlayer != null)
            {
                Console.WriteLine("\n===== Player Found =====");
                Console.WriteLine("Player ID: " + foundPlayer.playerId);
                Console.WriteLine("Username: " + foundPlayer.username);
            }
            else
            {
                Console.WriteLine("\nPlayer Not Found!");
            }
        }
        // Update Player Method
        public void UpdatePlayer(string playerId, string newUsername)
        {
            Player? player = players.Find(p => p.playerId == playerId);

            if (player != null)
            {
                player.username = newUsername;

                Console.WriteLine("\nPlayer Updated Successfully!");
                Console.WriteLine("Player ID: " + player.playerId);
                Console.WriteLine("New Username: " + player.username);

                // Save Log
                logger.WriteLog("Player Updated Successfully: " + playerId);
            }
            else
            {
                Console.WriteLine("\nPlayer Not Found!");
                
            }
        }
        // Delete Player Method
        public void DeletePlayer(string playerId)
        {
            Player? player = players.Find(p =>
                p.playerId.Equals(
                    playerId,
                    StringComparison.OrdinalIgnoreCase));

            if (player != null)
            {
                players.Remove(player);

                Console.WriteLine("\nPlayer Deleted Successfully!");
                Console.WriteLine("Deleted Player ID: " + player.playerId);
                Console.WriteLine("Deleted Username: " + player.username);

                // Save Log
                logger.WriteLog("Player Deleted Successfully: " + playerId);
            }
            else
            {
                Console.WriteLine("\nPlayer Not Found!");
            }
        }
        // Check if Player Exists
        public bool PlayerExists(string playerId)
        {
            return players.Exists(p =>
                p.playerId.Equals(
                    playerId,
                    StringComparison.OrdinalIgnoreCase));
        }
        // Get Player Username
        public string GetUsernameById(string playerId)
        {
            Player? player = players.Find(p =>
                p.playerId.Equals(
                    playerId,
                    StringComparison.OrdinalIgnoreCase));

            if (player != null)
            {
                return player.username;
            }

            return "Unknown";
        }

        public IReadOnlyList<Player> GetPlayers()
        {
            return players.AsReadOnly();
        }
        // Save Players to JSON
        public void SavePlayersToJson()
        {
            Directory.CreateDirectory("Data");

            string json = JsonSerializer.Serialize(
                players,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText("Data/players.json", json);

            Console.WriteLine("Players Saved Successfully!");
        }
    //  Load Players from JSON
public void LoadPlayersFromJson()
        {
            string filePath = "Data/players.json";

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Players JSON file not found!");
                return;
            }

            try
            {
                string json = File.ReadAllText(filePath);

                List<Player>? loadedPlayers =
                    JsonSerializer.Deserialize<List<Player>>(json);

                if (loadedPlayers == null)
                {
                    Console.WriteLine("No Player Data Found!");
                    return;
                }

                players.Clear();
                players.AddRange(loadedPlayers);

                Console.WriteLine("Players Loaded Successfully!");
            }
            catch (JsonException)
            {
                Console.WriteLine("Invalid Players JSON File!");
            }
        }
    }
}


