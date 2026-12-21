



using Game_Library___Player_Stats_Manager.Models;
using Game_Library___Player_Stats_Manager.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace GameLibraryManager.Tests
{
    [TestClass]
    [DoNotParallelize]
    public class StatisticsServiceTests
    
    {
        [TestMethod]
        public void AddStatistics_ShouldAddSuccessfully()
        {
            var service = new StatisticsService();
            var stats = new GameStatistics("P201", 10, 7, 3, 1500);

            var output = new StringWriter();
            var originalOutput = Console.Out;

            try
            {
                Console.SetOut(output);

                service.AddStatistics(stats);
                service.DisplayStatistics();

                Assert.IsTrue(output.ToString().Contains("P201"));
            }
            finally
            {
                Console.SetOut(originalOutput);
            }
        }

        [TestMethod]
        public void UpdateStatistics_ShouldUpdateSuccessfully()
        {
            var service = new StatisticsService();

            service.AddStatistics(
                new GameStatistics("P202", 10, 7, 3, 1500));

            var output = new StringWriter();
            var originalOutput = Console.Out;

            try
            {
                Console.SetOut(output);

                service.UpdateStatistics("P202", 15, 10, 5, 2500);
                service.DisplayStatistics();

                Assert.IsTrue(output.ToString().Contains("2500"));
            }
            finally
            {
                Console.SetOut(originalOutput);
            }
        }

        [TestMethod]
        public void DeleteStatistics_ShouldDeleteSuccessfully()
        {
            var service = new StatisticsService();

            service.AddStatistics(
                new GameStatistics("P203", 10, 7, 3, 1500));

            var output = new StringWriter();
            var originalOutput = Console.Out;

            try
            {
                Console.SetOut(output);

                service.DeleteStatistics("P203");
                service.DisplayStatistics();

                Assert.IsFalse(output.ToString().Contains("P203"));
            }
            finally
            {
                Console.SetOut(originalOutput);
            }
        }
    }
}
