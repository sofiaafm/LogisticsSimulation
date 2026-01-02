using NUnit.Framework;
using LogisticsSimulation.Models;

namespace LogisticsSimulation.Tests
{
    public class CityTests
    {
        [Test]
        public void City_ShouldStoreNameCorrectly()
        {
            // Arrange
            City city = new City("Athens");

            // Act
            string name = city.Name;

            // Assert
            Assert.AreEqual("Athens", name);
        }
    }
}
