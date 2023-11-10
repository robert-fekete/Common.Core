using System;

namespace Common.Core.Log.Providers.FileRotate
{
    internal class NoRotateStrategy : IRotateStrategy
    {
        public string GetLogPath(string originalLogPath, DateTime now)
        {
            return originalLogPath;
        }
    }
}
