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
        private readonly Dictionary<RotatePeriod, Predicate<(DateTime Prev, DateTime Current)>> timeComparer = new()
        {
            { RotatePeriod.Hourly , pair => pair.Prev.Year == pair.Current.Year && pair.Prev.Month == pair.Current.Month && pair.Prev.Day == pair.Current.Day && pair.Prev.Hour == pair.Current.Hour },
            { RotatePeriod.Daily, pair => pair.Prev.Year == pair.Current.Year && pair.Prev.Month == pair.Current.Month && pair.Prev.Day == pair.Current.Day },
        };
        private readonly RotatePeriod rotatePeriod;
        private readonly int maxFiles;
        private DateTime? currentEtap;
        private string? currentPath;

        public TimeBasedRotateStrategy(RotatePeriod rotatePeriod, int maxFiles)
        {
            this.rotatePeriod = rotatePeriod;
            this.maxFiles = maxFiles;
        }

        public string GetLogPath(string logPath, DateTime now)
        {
            // TODO FIX: We need to take a proper diff as this will always rotate daily not hourly
            if (currentPath is null || currentEtap is null || !timeComparer[rotatePeriod]((currentEtap.Value, now)))
            {
                currentPath = GenerateNewPath(logPath, now);
                currentEtap = now;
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
