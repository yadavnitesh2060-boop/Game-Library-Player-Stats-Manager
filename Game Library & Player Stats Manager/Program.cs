



using Game_Library___Player_Stats_Manager.Models;
using Game_Library___Player_Stats_Manager.Services;

PlayerService service = new PlayerService();

// Add players
service.AddPlayer(new Player("P001", "Nitesh"));
service.AddPlayer(new Player("P002", "Bikram"));
service.AddPlayer(new Player("P003", "Ram"));
service.AddPlayer(new Player("P004", "Rahul"));
service.AddPlayer(new Player("P005", "Biki"));

// Display all players
service.DisplayPlayers();

// Search Player
Console.WriteLine("\nEnter Player ID or Username:");

string searchValue = Console.ReadLine() ?? string.Empty;

service.SearchPlayer(searchValue);


// Update Player
Console.WriteLine("\nEnter Player ID to Update:");
string updateId = Console.ReadLine() ?? "";

Console.WriteLine("Enter New Username:");
string newUsername = Console.ReadLine() ?? "";

service.UpdatePlayer(updateId, newUsername);

// Display Updated Players
service.DisplayPlayers();


// Delete Player
Console.WriteLine("\nEnter Player ID to Delete:");
string deleteId = Console.ReadLine() ?? "";

service.DeletePlayer(deleteId);

// Display Remaining Players
service.DisplayPlayers();


// Create Game Statistics
GameStatistics stats = new GameStatistics(
    "P001",
    10,
    7,
    3,
    1500
);

// Display Game Statistics
Console.WriteLine("\n===== Game Statistics =====");
Console.WriteLine("Player ID: " + stats.playerId);
Console.WriteLine("Games Played: " + stats.gamesPlayed);
Console.WriteLine("Games Won: " + stats.gamesWon);
Console.WriteLine("Games Lost: " + stats.gamesLost);
Console.WriteLine("Total Score: " + stats.totalScore);

