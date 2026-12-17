


using System.Collections.Generic;
using Game_Library___Player_Stats_Manager.Models;

namespace Game_Library___Player_Stats_Manager.Interfaces
{
    public interface IPlayerRepository
    {
        List<Player> GetAllPlayers();

        void Add(Player player);

        Player? GetById(string playerId);

        void Update(Player player);

        void Delete(string playerId);

        void Save();

        void Load();
    }
}


