using System;

namespace Common.Core.Log.Providers.FileRotate
{
    internal interface IRotateStrategy
    {
        string GetLogPath(string logPath, DateTime now);
    }
}
