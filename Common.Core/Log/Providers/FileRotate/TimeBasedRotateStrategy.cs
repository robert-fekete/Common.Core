using System;
using System.Collections.Generic;
using System.IO;

namespace Common.Core.Log.Providers.FileRotate
{
    // TODO: This won't get rid of the old log files that were invalidated when the process didn't run
    // We need an IInitializable class that cleans up the old log files whe
    internal class TimeBasedRotateStrategy : IRotateStrategy
    {
        private readonly Dictionary<RotatePeriod, string> dateFormats = new()
        {
            { RotatePeriod.Hourly , "yyyy-MM-dd-HH" },
            { RotatePeriod.Daily, "yyyy-MM-dd" },
        };
        private readonly Dictionary<RotatePeriod, Func<DateTime, int, DateTime>> timeConverter = new()
        {
            { RotatePeriod.Hourly , (d, n) => d.AddHours(-n) },
            { RotatePeriod.Daily, (d, n) => d.AddDays(-n) },
        };
        private readonly RotatePeriod rotatePeriod;
        private readonly int maxFiles;
        private DateOnly? currentDay;
        private string? currentPath;

        public TimeBasedRotateStrategy(RotatePeriod rotatePeriod, int maxFiles)
        {
            this.rotatePeriod = rotatePeriod;
            this.maxFiles = maxFiles;
        }

        public string GetLogPath(string logPath, DateTime now)
        {
            if (currentPath is null || currentDay is null || currentDay != DateOnly.FromDateTime(now))
            {
                currentPath = GenerateNewPath(logPath, now);
                currentDay = DateOnly.FromDateTime(now);
                RemoveOldFiles(logPath, now);
            }

            return currentPath;
        }

        private string GenerateNewPath(string logPath, DateTime now)
        {
            var extension = Path.GetExtension(logPath);
            var folder = Path.GetDirectoryName(logPath);
            var name = Path.GetFileNameWithoutExtension(logPath);

            var suffix = now.ToString(dateFormats[rotatePeriod]);
            var newName = $"{name}-{suffix}{extension}";
            var newPath = Path.Combine(folder!, newName);

            return newPath;
        }

        private void RemoveOldFiles(string logPath, DateTime now)
        {
            try
            {
                var oldDate = timeConverter[rotatePeriod](now, maxFiles);
                var oldPath = GenerateNewPath(logPath, oldDate);
                if (File.Exists(oldPath))
                {
                    File.Delete(oldPath);
                }
            }
            catch (Exception)
            {
                // Can't really do anything here
            }
        }
    }
}
