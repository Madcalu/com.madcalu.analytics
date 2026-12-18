using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using UnityEngine.Networking;

namespace Madcalu.Analytics.PostHog
{
    /// <summary>Adapter: batches PostHog <c>/batch/</c> capture calls; <see cref="Flush"/> is invoked from <see cref="AnalyticsService"/> ticks on the main thread.</summary>
    public sealed class PostHogHttpSink : IAnalyticsSink
    {
        private readonly AnalyticsSettings settings;
        private readonly string distinctId;
        private readonly List<Dictionary<string, object>> batch = new();

        public PostHogHttpSink(AnalyticsSettings settings, string distinctId)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
            this.distinctId = string.IsNullOrEmpty(distinctId) ? Guid.NewGuid().ToString("N") : distinctId;
        }

        public bool Enabled => settings.IsConfigured;

        public void Track(string eventName, IReadOnlyDictionary<string, object> properties)
        {
            if (!Enabled) return;
            var props = new Dictionary<string, object>();
            if (properties != null)
                foreach (var kv in properties)
                    if (kv.Key != null) props[kv.Key] = kv.Value;
            props["distinct_id"] = distinctId;
            batch.Add(new Dictionary<string, object>
            {
                ["event"] = eventName,
                ["properties"] = props,
                ["timestamp"] = DateTime.UtcNow.ToString("o"),
            });
        }

        public void Flush()
        {
            if (!Enabled || batch.Count == 0) return;
            var events = new List<Dictionary<string, object>>(batch);
            batch.Clear();
            var body = new Dictionary<string, object>
            {
                ["api_key"] = settings.ApiKey,
                ["batch"] = events,
            };
            var json = JsonConvert.SerializeObject(body);
            var url = settings.Host + "/batch/";
            using var req = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);
            var bytes = Encoding.UTF8.GetBytes(json);
            req.uploadHandler = new UploadHandlerRaw(bytes);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            req.SendWebRequest();
        }
    }
}