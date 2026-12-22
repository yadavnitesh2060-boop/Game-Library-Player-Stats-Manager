

# Game Library & Player Stats Manager

## 1. Project Overview

Game Library & Player Stats Manager is a C# console-based application developed to manage player information and game statistics.

The application allows users to add, display, search, update and delete player records. It also provides statistics management, leaderboard generation and report generation.

## 2. Features

### Player Management
- Add new players.
- Display all players.
- Search players by ID or username.
- Update player information.
- Delete player records.
- Prevent duplicate player IDs.

### Game Statistics Management
- Add game statistics.
- Update statistics.
- Search statistics.
- Delete statistics.
- Calculate win percentage.
- Sort players by highest and lowest score.
- Display player leaderboard.

### Data Management
- Save player information in JSON format.
- Save game statistics in JSON format.
- Load saved JSON data.
- Maintain application logs.

### Reporting
- Generate player statistics reports.
- Display leaderboard information.

## 3. Technologies Used

- C#
- .NET
- Visual Studio
- Object-Oriented Programming
- JSON
- MSTest
- Git and GitHub

## 4. Project Structure

```text
Game_Library___Player_Stats_Manager/
│
├── Models/
├── Interfaces/
├── Services/
├── Data/
├── Logs/
├── Reports/
├── Program.cs
└── README.md

GameLibraryManager.Tests/
├── PlayerServiceTests.cs
├── StatisticsServiceTests.cs
└── ApplicationIntegrationTests.cs
```

## 5. How to Run the Project

1. Open the solution in Visual Studio.
2. Set the main project as the startup project.
3. Build the solution.
4. Run the application using Ctrl + F5.
5. Follow the console instructions.

## 6. Testing

The project includes MSTest test classes for player services, statistics services and application integration.

To execute tests:

1. Open Test Explorer in Visual Studio.
2. Click Run All.
3. Review the test results.

## 7. Data Storage

The application uses JSON files to store player and game statistics information.

- players.json
- statistics.json

Application logs are maintained in the Logs folder.

## 8. Conclusion

The Game Library & Player Stats Manager demonstrates C# programming concepts, object-oriented programming, interfaces, data management, JSON serialization, logging and unit testing.

The project provides a structured way to manage player information and game statistics through a console-based application.