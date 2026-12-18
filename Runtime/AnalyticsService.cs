using System.Collections.Generic;
using Madcalu.Tick;
using UnityEngine;

namespace Madcalu.Analytics
{
    /// <summary>
    /// Facade + batching: enqueues events off the gameplay thread's hot path and flushes on <see cref="ITickable"/> ticks.
    /// Fully disabled without a configured key.
    /// </summary>
    public sealed class AnalyticsService : IAnalyticsSink, ITickable
    {
        private readonly IAnalyticsSink inner;
        private readonly Queue<(string name, Dictionary<string, object> props)> pending = new();
        private float flushTimer;

        public AnalyticsService(AnalyticsSettings settings, IAnalyticsSink configuredSink)
        {
            Settings = settings;
            inner = settings != null && settings.IsConfigured && configuredSink != null ? configuredSink : NullAnalyticsSink.Instance;
        }

        public AnalyticsSettings Settings { get; }
        public bool Enabled => inner.Enabled;

        public void Track(string eventName, IReadOnlyDictionary<string, object> properties)
        {
            if (!Enabled || string.IsNullOrEmpty(eventName)) return;
            var copy = new Dictionary<string, object>();
            if (properties != null)
                foreach (var kv in properties)
                    if (kv.Key != null) copy[kv.Key] = kv.Value;
            lock (pending) pending.Enqueue((eventName, copy));
        }

        public void Flush() => Drain(forceAll: true);

        public void Tick(float deltaTime)
        {
            if (!Enabled) return;
            flushTimer += deltaTime;
            if (flushTimer < Settings.FlushIntervalSeconds) return;
            flushTimer = 0f;
            Drain(forceAll: false);
        }

        private void Drain(bool forceAll)
        {
            var batch = Settings.MaxBatchSize;
            while (true)
            {
                (string name, Dictionary<string, object> props)? item = null;
                lock (pending)
                {
                    if (pending.Count == 0) break;
                    if (!forceAll && pending.Count < batch) break;
                    item = pending.Dequeue();
                }
                inner.Track(item.Value.name, item.Value.props);
                if (!forceAll) batch--;
                if (!forceAll && batch <= 0) break;
            }
            inner.Flush();
        }

        public void RegisterTicks() => Ticks.Add(this);
        public void UnregisterTicks() => Ticks.Remove(this);
    }
}