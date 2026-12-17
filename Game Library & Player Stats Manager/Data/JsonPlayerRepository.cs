



using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Game_Library___Player_Stats_Manager.Interfaces;
using Game_Library___Player_Stats_Manager.Models;

namespace Game_Library___Player_Stats_Manager.Data
{
    public class JsonPlayerRepository : IPlayerRepository
    {
        private List<Player> players = new List<Player>();

        private readonly string filePath = "Data/players.json";

        public List<Player> GetAllPlayers()
        {
            return players;
        }

        public void Add(Player player)
        {
            players.Add(player);
        }

        public Player? GetById(string playerId)
        {
            return players.Find(p =>
                p.playerId.Equals(
                    playerId,
                    StringComparison.OrdinalIgnoreCase));
        }

        public void Update(Player player)
        {
            Player? existingPlayer = GetById(player.playerId);

            if (existingPlayer != null)
            {
                existingPlayer.username = player.username;
            }
        }

        public void Delete(string playerId)
        {
            Player? player = GetById(playerId);

            if (player != null)
            {
                players.Remove(player);
            }
        }

        public void Save()
        {
            Directory.CreateDirectory("Data");

            string json = JsonSerializer.Serialize(
                players,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(filePath, json);
        }

        public void Load()
        {
            if (!File.Exists(filePath))
            {
                return;
            }

            string json = File.ReadAllText(filePath);

            List<Player>? loadedPlayers =
                JsonSerializer.Deserialize<List<Player>>(json);

            if (loadedPlayers != null)
            {
                players.Clear();
                players.AddRange(loadedPlayers);
            }
        }
    }
}
