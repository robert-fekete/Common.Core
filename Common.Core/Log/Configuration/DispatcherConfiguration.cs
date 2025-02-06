using Common.Core.Log.Providers.FileRotate;

namespace Common.Core.Log.Configuration
{
    internal class DispatcherConfiguration
    {
        public LogProviderType? Type { get; set; }
        public LogLevel? Level { get; set; }
        public string? Path { get; set; }
        public RotatePeriod? Rotate { get; set; }
        public int? MaxLogFiles { get; set; }
        public bool IgnoresCommonLogger { get; set; } = false;
    }
}
