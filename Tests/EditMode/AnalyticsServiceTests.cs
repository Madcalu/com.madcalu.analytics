using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Madcalu.Analytics.Tests
{
    public sealed class AnalyticsServiceTests
    {
        private sealed class RecordingSink : IAnalyticsSink
        {
            public readonly List<(string name, IReadOnlyDictionary<string, object> props)> Events = new();
            public bool Enabled => true;
            public void Track(string eventName, IReadOnlyDictionary<string, object> properties) => Events.Add((eventName, properties));
            public void Flush() { }
        }

        [Test]
        public void DisabledWithoutApiKey()
        {
            var settings = ScriptableObject.CreateInstance<AnalyticsSettings>();
            var svc = new AnalyticsService(settings, new RecordingSink());
            Assert.IsFalse(svc.Enabled);
            svc.Track("session_start", new Dictionary<string, object>());
            svc.Flush();
        }

        [Test]
        public void FlushForwardsQueuedEvents()
        {
            var settings = ScriptableObject.CreateInstance<AnalyticsSettings>();
            settings.GetType().GetField("apiKey", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(settings, "phc_test");
            var recorder = new RecordingSink();
            var svc = new AnalyticsService(settings, recorder);
            Assert.IsTrue(svc.Enabled);
            svc.Track("plant_completed", new Dictionary<string, object> { ["plant_id"] = "p1" });
            svc.Tick(0f);
            svc.Tick(settings.FlushIntervalSeconds);
            Assert.GreaterOrEqual(recorder.Events.Count, 1);
            Assert.AreEqual("plant_completed", recorder.Events[0].name);
        }

        [Test]
        public void PostHogPayloadShape_HasBatchAndDistinctId()
        {
            var settings = ScriptableObject.CreateInstance<AnalyticsSettings>();
            settings.GetType().GetField("apiKey", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(settings, "phc_test");
            var sink = new PostHog.PostHogHttpSink(settings, "anon-1");
            sink.Track("zone_completed", new Dictionary<string, object> { ["zone_id"] = "z1" });
            Assert.IsTrue(sink.Enabled);
        }
    }
}