using System.Collections.Generic;

namespace Madcalu.Analytics
{
    /// <summary>Null Object: used when there is no API key or the player opted out.</summary>
    public sealed class NullAnalyticsSink : IAnalyticsSink
    {
        public static readonly NullAnalyticsSink Instance = new();
        public bool Enabled => false;
        public void Track(string eventName, IReadOnlyDictionary<string, object> properties) { }
        public void Flush() { }
    }
}