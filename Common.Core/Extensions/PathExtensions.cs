using System;
using System.IO;

namespace Common.Core.Extensions
{
    public static class PathExtensions
    {
        public static string ResolveRelativePath(string relativePath)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory!, relativePath);
        }
    }
}
