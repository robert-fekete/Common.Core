using System;
using System.IO;
using System.Reflection;

namespace Common.Core.Extensions
{
    public static class PathExtensions
    {
        public static string ResolveRelativePathToAssemblyLocation(string relativePath)
        {
            return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly()!.Location)!, relativePath));
        }

        public static string ResolveRelativePathToWorkingDirectory(string relativePath)
        {
            return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory!, relativePath));
        }

        [Obsolete]
        public static string ResolveRelativePath(string relativePath)
        {
            return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory!, relativePath));
        }
    }
}
