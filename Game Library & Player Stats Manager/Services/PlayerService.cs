using Game_Library___Player_Stats_Manager.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Game_Library___Player_Stats_Manager.Interfaces;



namespace Game_Library___Player_Stats_Manager.Services
{
    public class PlayerService : IPlayerService
    {
        // Repository
        private readonly IPlayerRepository repository;

        // Logger
        private LoggerService logger = new LoggerService();

        // Constructor Injection
        public PlayerService(IPlayerRepository repository)
        {
            this.repository = repository;
        }

        // Add Player
        public void AddPlayer(Player player)
        {
            repository.Add(player);

            Console.WriteLine("Player Added Successfully!");
            logger.WriteLog("Player Added Successfully: " + player.playerId);
        }

        // Display Players
        public void DisplayPlayers()
        {
            Console.WriteLine("\n===== All Players =====");

            List<Player> players = repository.GetAllPlayers();

            if (players.Count == 0)
            {
                Console.WriteLine("No Players Available!");
                return;
            }

            foreach (Player player in players)
            {
                Console.WriteLine("Player ID: " + player.playerId);
                Console.WriteLine("Username: " + player.username);
                Console.WriteLine();
            }
        }

        // Search Player
        public void SearchPlayer(string searchValue)
        {
            List<Player> players = repository.GetAllPlayers();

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

        // Update Player
        public void UpdatePlayer(string playerId, string newUsername)
        {
            Player? player = repository.GetById(playerId);

            if (player != null)
            {
                player.username = newUsername;
                repository.Update(player);

                Console.WriteLine("\nPlayer Updated Successfully!");
                Console.WriteLine("Player ID: " + player.playerId);
                Console.WriteLine("New Username: " + player.username);

                logger.WriteLog("Player Updated Successfully: " + playerId);
            }
            else
            {
                Console.WriteLine("\nPlayer Not Found!");
            }
        }

        // Delete Player
        public void DeletePlayer(string playerId)
        {
            Player? player = repository.GetById(playerId);

            if (player != null)
            {
                repository.Delete(playerId);

                Console.WriteLine("\nPlayer Deleted Successfully!");
                Console.WriteLine("Deleted Player ID: " + player.playerId);
                Console.WriteLine("Deleted Username: " + player.username);

                logger.WriteLog("Player Deleted Successfully: " + playerId);
            }
            else
            {
                Console.WriteLine("\nPlayer Not Found!");
            }
        }

        // Check Player Exists
        public bool PlayerExists(string playerId)
        {
            return repository.GetById(playerId) != null;
        }

        // Get Username By ID
        public string GetUsernameById(string playerId)
        {
            Player? player = repository.GetById(playerId);

            if (player != null)
            {
                return player.username;
            }

            return "Unknown";
        }

        // Get All Players
        public IReadOnlyList<Player> GetPlayers()
        {
            return repository.GetAllPlayers().AsReadOnly();
        }

        // Save Players to JSON
        public void SavePlayersToJson()
        {
            repository.Save();
            Console.WriteLine("Players Saved Successfully!");
        }

        // Load Players from JSON
        public void LoadPlayersFromJson()
        {
            try
            {
                repository.Load();
                Console.WriteLine("Players Loaded Successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Loading Players: " + ex.Message);
                logger.LogError(ex.Message);
            }
        }
    }
}


