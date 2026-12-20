



using Game_Library___Player_Stats_Manager.Data;
using Game_Library___Player_Stats_Manager.Models;
using Game_Library___Player_Stats_Manager.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Numerics;

namespace GameLibraryManager.Tests
{
    [TestClass]
    public class PlayerServiceTests
    {
        [TestMethod]
        public void AddPlayer_ShouldAddPlayerSuccessfully()
        {
            // Arrange
            var repository = new JsonPlayerRepository();
            var service = new PlayerService(repository);
            var player = new Player("P100", "TestUser");

            // Act
            service.AddPlayer(player);

            // Assert
            Assert.IsTrue(service.PlayerExists("P100"));
        }

        [TestMethod]
        public void GetUsernameById_ShouldReturnCorrectUsername()
        {
            // Arrange
            var repository = new JsonPlayerRepository();
            var service = new PlayerService(repository);
            service.AddPlayer(new Player("P101", "Ram"));

            // Act
            string username = service.GetUsernameById("P101");

            // Assert
            Assert.AreEqual("Ram", username);
        }

        [TestMethod]
        public void DeletePlayer_ShouldRemovePlayer()
        {
            // Arrange
            var repository = new JsonPlayerRepository();
            var service = new PlayerService(repository);
            service.AddPlayer(new Player("P102", "Hari"));

            // Act
            service.DeletePlayer("P102");

            // Assert
            Assert.IsFalse(service.PlayerExists("P102"));
        }
    }
}
