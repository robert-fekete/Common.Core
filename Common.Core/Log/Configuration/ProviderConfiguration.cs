using Common.Core.Log.Providers.FileRotate;

namespace Common.Core.Log.Configuration
{
    class ProviderConfiguration
    {
        public LogProviderType? Type { get; set; }
        public LogLevel? Level { get; set; }
        public string? Path { get; set; }
        public RotatePeriod? Rotate { get; set; }
        public int? MaxLogFiles { get; set; }
    }
}
