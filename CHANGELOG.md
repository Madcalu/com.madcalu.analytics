# Changelog

## 0.1.3

- Fix: timed flush forwards queued events even when fewer than `MaxBatchSize` are pending (up to one batch per interval).

## 0.1.2

- Remove static `NullAnalyticsSink.Instance`; `AnalyticsService` creates its own null sink (no static singletons).

## 0.1.0

- Initial release: `IAnalyticsSink`, `AnalyticsService` batching via `ITickable`, PostHog `/batch/` sink, null sink when unconfigured.