




using Game_Library___Player_Stats_Manager.Models;
using Game_Library___Player_Stats_Manager.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace GameLibraryManager.Tests
{
    [TestClass]
    [DoNotParallelize]
    public class ApplicationIntegrationTests
    
    {
        [TestMethod]
        public void StatisticsWorkflow_ShouldWorkSuccessfully()
        {
            // Arrange
            var service = new StatisticsService();
            var output = new StringWriter();
            var originalOutput = Console.Out;

            try
            {
                Console.SetOut(output);

                // Step 1: Add Statistics
                var stats = new GameStatistics(
                    "P901", 10, 7, 3, 1500);

                service.AddStatistics(stats);

                // Step 2: Update Statistics
                service.UpdateStatistics(
                    "P901", 15, 10, 5, 2500);

                // Step 3: Display Statistics
                service.DisplayStatistics();

                Assert.IsTrue(
                    output.ToString().Contains("P901"));

                Assert.IsTrue(
                    output.ToString().Contains("2500"));

                // Step 4: Delete Statistics
                service.DeleteStatistics("P901");

                // Step 5: Check Deletion
                output.GetStringBuilder().Clear();

                service.DisplayStatistics();

                Assert.IsFalse(
                    output.ToString().Contains("P901"));
            }
            finally
            {
                Console.SetOut(originalOutput);
            }
        }
    
[TestMethod]
        public void StatisticsJson_ShouldSaveAndLoadSuccessfully()
        {
            // Arrange
            var service = new StatisticsService();
            var output = new StringWriter();
            var originalOutput = Console.Out;

            try
            {
                Console.SetOut(output);

                // Add Statistics
                service.AddStatistics(
                    new GameStatistics("P902", 10, 7, 3, 1800));

                // Save to JSON
                service.SaveStatisticsToJson();

                // Create New Service
                var newService = new StatisticsService();

                // Load from JSON
                newService.LoadStatisticsFromJson();

                // Display Loaded Data
                newService.DisplayStatistics();

                // Assert
                Assert.IsTrue(
                    output.ToString().Contains("P902"));

                Assert.IsTrue(
                    output.ToString().Contains("1800"));
            }
            finally
            {
                Console.SetOut(originalOutput);
            }
        }

    }
}
