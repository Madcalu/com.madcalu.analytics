using UnityEngine;

namespace Madcalu.Analytics
{
    /// <summary>ScriptableObject config: empty API key means analytics stays fully off (no network, no queue growth).</summary>
    [CreateAssetMenu(fileName = "AnalyticsSettings", menuName = "Madcalu/Analytics/Settings")]
    public sealed class AnalyticsSettings : ScriptableObject
    {
        [SerializeField, Tooltip("PostHog project API key. Leave empty to disable analytics entirely.")]
        private string apiKey = "";

        [SerializeField, Tooltip("PostHog host, e.g. https://us.i.posthog.com")]
        private string host = "https://us.i.posthog.com";

        [SerializeField, Min(1)] private int maxBatchSize = 20;
        [SerializeField, Min(0.05f)] private float flushIntervalSeconds = 2f;

        public string ApiKey => apiKey ?? "";
        public string Host => string.IsNullOrWhiteSpace(host) ? "https://us.i.posthog.com" : host.TrimEnd('/');
        public int MaxBatchSize => maxBatchSize;
        public float FlushIntervalSeconds => flushIntervalSeconds;
        public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey);
    }
}