using Game_Library___Player_Stats_Manager.Models;
using System;
using System.Collections.Generic;
using System.Text;




using Game_Library___Player_Stats_Manager.Models;

namespace Game_Library___Player_Stats_Manager.Services
{
    public class PlayerService
    {
        // Store Players
        private List<Player> players = new List<Player>();

        // Add Player Method
        public void AddPlayer(Player player)
        {
            players.Add(player);

            Console.WriteLine("Player Added Successfully!");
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
    }
}

