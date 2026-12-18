# com.madcalu.analytics

Game-agnostic analytics with a PostHog HTTP batch sink. Empty API key = fully disabled (null sink, no queue).

The game wires `IAnalyticsSink` through its own `FeatureModule` and listens to existing gameplay events.