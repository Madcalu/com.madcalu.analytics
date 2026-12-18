using System.Collections.Generic;

namespace Madcalu.Analytics
{
    /// <summary>Strategy pattern: anything that can accept analytics events (PostHog HTTP, null, tests).</summary>
    public interface IAnalyticsSink
    {
        bool Enabled { get; }
        void Track(string eventName, IReadOnlyDictionary<string, object> properties);
        void Flush();
    }
}