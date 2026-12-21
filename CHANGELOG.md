# Changelog

## 0.1.2

- Remove static `NullAnalyticsSink.Instance`; `AnalyticsService` creates its own null sink (no static singletons).

## 0.1.0

- Initial release: `IAnalyticsSink`, `AnalyticsService` batching via `ITickable`, PostHog `/batch/` sink, null sink when unconfigured.