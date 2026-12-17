



using System.Collections.Generic;
using Game_Library___Player_Stats_Manager.Models;

namespace Game_Library___Player_Stats_Manager.Interfaces
{
    public interface IPlayerService
    {
        void AddPlayer(Player player);

        void DisplayPlayers();

        void SearchPlayer(string searchValue);

        void UpdatePlayer(string playerId, string newUsername);

        void DeletePlayer(string playerId);

        bool PlayerExists(string playerId);

        void SavePlayersToJson();

        void LoadPlayersFromJson();

        string GetUsernameById(string playerId);

        IReadOnlyList<Player> GetPlayers();
    }
}
