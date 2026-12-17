

using Game_Library___Player_Stats_Manager.Data;
using Game_Library___Player_Stats_Manager.Interfaces;
using Game_Library___Player_Stats_Manager.Services;

using Game_Library___Player_Stats_Manager.Models;

// Create Player Repository
IPlayerRepository repository = new JsonPlayerRepository();

// Create Services
PlayerService service = new PlayerService(repository);
StatisticsService statisticsService = new StatisticsService();

// Create Logger Service
LoggerService logger = new LoggerService();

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




// Add Player Statistics
statisticsService.AddStatistics(
    new GameStatistics("P001", 10, 7, 3, 1500)
);

statisticsService.AddStatistics(
    new GameStatistics("P002", 8, 5, 3, 1200)
);

// Display Statistics
statisticsService.DisplayStatistics();

// Update Player Statistics
statisticsService.UpdateStatistics(
    "P001",
    15,
    10,
    5,
    2500
);

// Display Updated Statistics
statisticsService.DisplayStatistics();


// Test Invalid Statistics
statisticsService.AddStatistics(
    new GameStatistics("P003", 5, 4, 3, 1000)
);



// Add Statistics
Console.WriteLine("\n===== ADD STATISTICS =====");

statisticsService.AddStatistics(
    new GameStatistics("P001", 10, 7, 3, 1500));

statisticsService.AddStatistics(
    new GameStatistics("P002", 8, 5, 3, 1200));
statisticsService.AddStatistics(
    new GameStatistics("P003", 12, 8, 4, 1800));

// 1. Search Statistics
Console.WriteLine("\n===== 1. SEARCH STATISTICS =====");

statisticsService.SearchStatistics("P001");


// 2. Delete Statistics
Console.WriteLine("\n===== 2. DELETE STATISTICS =====");

statisticsService.DeleteStatistics("P002");


// 3. Win Percentage Calculation
Console.WriteLine("\n===== 3. WIN PERCENTAGE =====");

statisticsService.CalculateWinPercentage("P001");


// 4. Player ID Exists Check
Console.WriteLine("\n===== 4. PLAYER ID EXISTS CHECK =====");

if (service.PlayerExists("P001"))
{
    Console.WriteLine("P001 Player Exists!");
}
else
{
    Console.WriteLine("P001 Player Does Not Exist!");
}


// 5. Complete Testing - Input Validation
Console.WriteLine("\n===== 5. COMPLETE TESTING =====");

// Invalid Player ID
statisticsService.AddStatistics(
    new GameStatistics("P999", 5, 3, 2, 1000));

// Negative Score
statisticsService.AddStatistics(
    new GameStatistics("P001", 5, 3, 2, -100));

// Games Won + Lost greater than Games Played
statisticsService.AddStatistics(
    new GameStatistics("P001", 5, 4, 3, 1000));


// Update Statistics
Console.WriteLine("\n===== UPDATE STATISTICS =====");

statisticsService.UpdateStatistics(
    "P001", 15, 10, 5, 2500);


// Display Final Statistics
Console.WriteLine("\n===== FINAL STATISTICS =====");

statisticsService.DisplayStatistics();

Console.WriteLine("\n=====  COMPLETED =====");




// Sort Highest to Lowest
Console.WriteLine("\n===== SORT HIGHEST TO LOWEST =====");
statisticsService.SortByHighestScore();

// Sort Lowest to Highest
Console.WriteLine("\n===== SORT LOWEST TO HIGHEST =====");
statisticsService.SortByLowestScore();

Console.WriteLine("\n===== DAY 10 COMPLETED =====");



// LEADERBOARD

Console.WriteLine("\n=====  PLAYER LEADERBOARD =====");

statisticsService.DisplayLeaderboard();

Console.WriteLine("\n=====  COMPLETED =====");


//  REPORT GENERATION

Console.WriteLine("\n=====  REPORT GENERATION =====");

statisticsService.GenerateReport();

Console.WriteLine("\n=====  COMPLETED =====");

//  JSON SERIALIZATION

Console.WriteLine("\n=====  JSON SERIALIZATION =====");

// Save Players to JSON
service.SavePlayersToJson();

// Save Statistics to JSON
statisticsService.SaveStatisticsToJson();

Console.WriteLine("\n=====  COMPLETED =====");

//  JSON DESERIALIZATION

Console.WriteLine("\n=====  JSON DESERIALIZATION =====");

// Load Players
service.LoadPlayersFromJson();

// Display Loaded Players
Console.WriteLine("\n===== LOADED PLAYERS =====");
service.DisplayPlayers();

// Load Statistics
statisticsService.LoadStatisticsFromJson();

// Display Loaded Statistics
Console.WriteLine("\n===== LOADED STATISTICS =====");
statisticsService.DisplayStatistics();

Console.WriteLine("\n=====  COMPLETED =====");

//  EXCEPTION HANDLING

Console.WriteLine("\n===== DAY 15: EXCEPTION HANDLING =====");

try
{
    Console.WriteLine("Program Running Successfully!");

    logger.WriteLog("Program Started Successfully");

    // Test Player Save
    service.SavePlayersToJson();

    // Test Statistics Save
    statisticsService.SaveStatisticsToJson();

    logger.WriteLog("JSON Data Saved Successfully");

    Console.WriteLine("All Operations Completed!");
}
catch (Exception ex)
{
    Console.WriteLine("An Error Occurred: " + ex.Message);

    logger.LogError(ex.Message);
}

Console.WriteLine("\n===== DAY 15 COMPLETED =====");


//  LOGGING TEST

Console.WriteLine("\n===== LOGGING TEST =====");

logger.WriteLog("Player Added Successfully");
logger.WriteLog("Player Updated Successfully");
logger.WriteLog("Statistics Added Successfully");
logger.WriteLog("JSON Serialization Completed");

Console.WriteLine("Logging Test Completed!");


