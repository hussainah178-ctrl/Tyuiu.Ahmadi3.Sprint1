using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.Ahmadi3.Sprint1.Task5.V2.Lib;

namespace Tyuiu.Ahmadi3.Sprint1.Task5.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFahrenheitToCelsius()
        {
            DataService ds = new DataService();
            double temp = 77; // 77°F = 25°C
            int result = ds.FahrenheitToСelsius(temp);
            Assert.AreEqual(25, result);
        }

        [TestMethod]
        public void ValidFahrenheitToCelsiusNegative()
        {
            DataService ds = new DataService();
            double temp = -40; // -40°F = -40°C
            int result = ds.FahrenheitToСelsius(temp);
            Assert.AreEqual(-40, result);
        }

        [TestMethod]
        public void ValidFahrenheitToCelsiusZeroF()
        {
            DataService ds = new DataService();
            double temp = 32; // 32°F = 0°C
            int result = ds.FahrenheitToСelsius(temp);
            Assert.AreEqual(0, result);
        }
    }
}