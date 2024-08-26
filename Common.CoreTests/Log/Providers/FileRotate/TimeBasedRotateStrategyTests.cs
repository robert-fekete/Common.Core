using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Common.Core.Log.Providers.FileRotate.Tests
{
    [TestClass]
    public class TimeBasedRotateStrategyTests
    {
        [TestMethod]
        public void TestGetLogPath_ForHourly()
        {
            // Arrange
            var sut = new TimeBasedRotateStrategy(RotatePeriod.Hourly, 2);
            var now = new DateTime(2023, 11, 11, 12, 30, 00);

            // Act
            var logPath = sut.GetLogPath(@"K:\Test\log.txt", now);

            // Assert
            Assert.AreEqual(@"K:\Test\log-2023-11-11-12.txt", logPath);
        }

        [TestMethod]
        public void TestGetLogPath_ForHourly_NextRotation()
        {
            // Arrange
            var sut = new TimeBasedRotateStrategy(RotatePeriod.Hourly, 2);
            var now = new DateTime(2023, 11, 11, 12, 30, 00);
            sut.GetLogPath(@"K:\Test\log.txt", now);

            // Act
            var nextNow = new DateTime(2023, 11, 11, 13, 00, 00);
            var logPath = sut.GetLogPath(@"K:\Test\log.txt", nextNow);

            // Assert
            Assert.AreEqual(@"K:\Test\log-2023-11-11-13.txt", logPath);
        }

        [TestMethod]
        public void TestGetLogPath_ForHourly_NextRotation2()
        {
            // Arrange
            var sut = new TimeBasedRotateStrategy(RotatePeriod.Hourly, 2);
            var now = new DateTime(2023, 11, 11, 12, 30, 00);
            sut.GetLogPath(@"K:\Test\log.txt", now);

            // Act
            var nextNow = new DateTime(2023, 11, 12, 12, 00, 00);
            var logPath = sut.GetLogPath(@"K:\Test\log.txt", nextNow);

            // Assert
            Assert.AreEqual(@"K:\Test\log-2023-11-12-12.txt", logPath);
        }

        [TestMethod]
        public void TestGetLogPath_ForDaily()
        {
            // Arrange
            var sut = new TimeBasedRotateStrategy(RotatePeriod.Daily, 2);
            var now = new DateTime(2023, 11, 11, 12, 30, 00);

            // Act
            var logPath = sut.GetLogPath(@"K:\Test\log.txt", now);

            // Assert
            Assert.AreEqual(@"K:\Test\log-2023-11-11.txt", logPath);
        }

        [TestMethod]
        public void TestGetLogPath_ForDaily_NextRotation()
        {
            // Arrange
            var sut = new TimeBasedRotateStrategy(RotatePeriod.Daily, 2);
            var now = new DateTime(2023, 11, 11, 12, 30, 00);
            sut.GetLogPath(@"K:\Test\log.txt", now);

            // Act
            var nextNow = new DateTime(2023, 11, 11, 13, 00, 00);
            var logPath = sut.GetLogPath(@"K:\Test\log.txt", nextNow);

            // Assert
            Assert.AreEqual(@"K:\Test\log-2023-11-11.txt", logPath);
        }

        [TestMethod]
        public void TestGetLogPath_ForDaily_NextRotation2()
        {
            // Arrange
            var sut = new TimeBasedRotateStrategy(RotatePeriod.Daily, 2);
            var now = new DateTime(2023, 11, 11, 12, 30, 00);
            sut.GetLogPath(@"K:\Test\log.txt", now);

            // Act
            var nextNow = new DateTime(2023, 11, 12, 13, 00, 00);
            var logPath = sut.GetLogPath(@"K:\Test\log.txt", nextNow);

            // Assert
            Assert.AreEqual(@"K:\Test\log-2023-11-12.txt", logPath);
        }
    }
}