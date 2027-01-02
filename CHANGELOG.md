# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).

Starting with 2026.4.0, this project is versioned `YEAR.QUARTER.PATCH` (e.g. `2026.4.0` is the
first release cut in 2026 Q4) instead of Semantic Versioning. iRacing ships its own API/data
changes on the same season-quarter cadence, and that's when schema drift tends to show up here
too — matching the wrapper's version to iRacing's quarter makes it obvious at a glance whether
this wrapper has caught up with a given quarterly release yet. `PATCH` still increments for any
release within the same year/quarter, breaking or not — check the entry's own notes for
compatibility impact rather than relying on the version number alone.

## [2027.1.0]

### Added
- `ResultsSearchSeriesChunkInfoData` now includes the searched driver's own result: `CustId`, starting and finish
  positions (overall and in class, 0 = 1st), `LapsComplete`, `LapsLed`, `Incidents`, `ChampPoints`, `DropRace`, car,
  car class and season license group. iRacing returns these only when searching by customer id, so they are nullable.
- `ResultSearchHostedChunkInfoData` now includes the same driver result, without `ChampPoints`, `DropRace` and the season
  license group, plus `EventAverageLap`, `EventBestLapTime`, `WinnerName`, `LeagueName`, `LeagueSeasonName` and
  `LicenseCategory`.
- `StatsSeasonTtResultsChunkInfoData.CountryCode`, `Country` and `Week`.
- Search parameters echoed by iRacing: `FinishRangeBegin` and `FinishRangeEnd` on both searches, and `SessionName` and
  `LeagueSeasonId` on the hosted search.

### Fixed
- Reading season driver and time trial standings rows failed because iRacing returns `avg_start_position`,
  `avg_finish_position` and `avg_field_size` as decimals. These are now `double`, on team standings too.

### Changed
- **Breaking (type):** `AverageStartPosition`, `AverageFinishPosition` and `AverageFieldSize` on
  `StatsSeasonDriverStandingsChunkInfoData` and `StatsSeasonTeamStandingsChunkInfoData`, and `AvgStartPosition`,
  `AvgFinishPosition` and `AvgFieldSize` on `StatsSeasonTtStandingsChunkInfoData`, changed from `int` to `double`.
  Callers that assign them to an `int` need a cast.

## [2026.4.4]

### Fixed
- Error responses with a non-JSON body on CSV stream methods threw `InvalidOperationException` instead of
  `ErrorResponseException`.
- README and XML docs now state that 503 responses are retried `ServerErrorRetryCount` times by default.

## [2026.4.3]

### Fixed
- `GetResults` failed for any subsession with rain, because iRacing returns `weather.precip_time_pct`
  as a decimal (for example `84.21374`). `SubSessionResults.WeatherResult.PrecipTimePct` is now a
  `double`, matching `PrecipitationTimePercentage` on the other weather model.

### Changed
- **Breaking (type):** `WeatherResult.PrecipTimePct` changed from `int` to `double`. Callers that
  assign it to an `int` need a cast.

## [2026.4.2]

### Added
- Added response model properties found missing by `ApiCoverageAnalyzer`: `Car.AllowEqualizeFuelFill`,
  `Session.SessionDesc`, `ResultsSeasonResultsListItem.CustSession`/`FriendSession`/`WatchedSession`,
  `SeriesSeasonsResult.Elig`/`HasMpr`/`UnownedTrackPackageIds`, and
  `SeriesSeasonScheduleResult.UnownedTrackPackageIds`.

## [2026.4.1]

### Fixed
- Fixed `GetMemberInfo` failing for members whose `account.ir_credits` is not a whole number that
  fits an `int`: `AccountInfo.IrCredits` is now a `double`, matching `IrDollars`. The whole member
  info response failed to deserialize, so any caller reading it failed for that member.

### Changed
- `AccountInfo.IrCredits` changed type from `int` to `double`. Callers that assigned it to an `int`
  need a cast.

## [2026.4.0]

### Fixed
- Fixed `GetLeagueRoster` silently failing in production: `/league/roster` returns a
  `{type, data, data_url}` envelope rather than the `{link}` shape `GetResources` was told to
  follow, so the method fetched an empty URL. Now resolves `data_url` like the award-instance
  endpoints do.

### Added
- Added response model properties found missing by `ApiCoverageAnalyzer`, including
  `csv_url`/`last_updated` on several `stats/season_*` endpoints, `forecast_gen_option` on
  `SeriesSeasonsResult`/`SeriesSeasonListResult`/`SeriesSeasonScheduleResult`, `alt_asset_id` on
  `Session`, winner/farm/car-class fields on `results/*` and `series/past_seasons`, and league
  tag/season/roster fields. Also added `SeriesSeasonsResult.CarClasses`/`CaptureAnonTelem`/`GroupIds`
  and the matching `Schedule.EventOptions`/`EventSessions`/`QualTimeDescriptors`/`RaceWeekCarClasses`,
  only surfaced once the `season_year`/`season_quarter` sample value fix below let the analyzer
  reach the fuller `series/seasons` response shape.
- Extended `ApiCoverageAnalyzer`'s `ResponseFetcher` to send any parameter with a configured sample
  value, not only ones the live API doc marks required — `results/search_hosted` and
  `results/search_series` 400 without a date range despite neither being flagged required.

### Fixed (tooling)
- Fixed swapped `season_year`/`season_quarter` sample values in `ApiCoverageAnalyzer`'s
  `appsettings.json`, which had silently broken `season/list` analysis and was masking a chunk of
  the `series/seasons` response shape from the comparer.

## [6.0.0]

### Breaking Changes
- `SeriesSeasonSchedule.CarRestrictions` changes from `List<object>` to
  `List<SeriesSeasonScheduleCarRestriction>`, and `SeriesSeasonSchedule.QualTimeDescriptors` changes
  from `List<object>` to `List<SeriesSeasonScheduleRaceTimeDescriptor>`. Both are source- and
  binary-incompatible with code that assigns, reads, or references the old `List<object>` member type.

### Added
- Added `IIRacingApiService.GetRawApiResponse(path, followLink, parameters)` for retrieving the raw
  JSON response of any `/data/*` endpoint, including ones with no strongly typed model yet, with
  optional link-following and query parameters. Implemented as a default interface member, so existing
  external implementations of `IIRacingApiService` are unaffected and do not need to add this method.
- Added strongly typed coverage for additional `SeriesSeasonSchedule` fields: schedule descriptors,
  car restrictions (`SeriesSeasonScheduleCarRestriction`), timing, car, and weather details that were
  previously undeserialized.

### Fixed
- Fixed `SeriesSeasonSchedule.RaceWeekCarClasses` (from `GetSeriesSeasonSchedule`) deserializing as
  `List<object>`, silently discarding `race_week_car_classes[].cars_in_class[]`. Added
  `SeriesSeasonScheduleCarClass` and `SeriesSeasonScheduleCarClassCar` to capture `car_class_id` and
  each class's `car_id`/`car_name`/`car_name_abbreviated`. (A later pass sampling 144 live seasons found
  `race_week_car_classes` empty on every observed response; `race_week_cars` is the field that actually
  carries per-week car data for a week whose cars vary within a fixed-class season.) The
  `ApiCoverageAnalyzer` couldn't catch this one live:
  `series/season_schedule` needs a `season_id` sample value it doesn't have configured, so the endpoint
  was never actually probed.

## [5.0.2]

- Added response model properties found missing by API Coverage Analyzer:
  `CarAsset` (`car_manual_link`, `slug`, fixed `detail_techspecs_copy` JSON key mapping),
  `Car` (`car_config_defs`, `car_configs`, `min_weight_penalty_kg`, `video_link`),
  `Session`/`Weather` (`equalize_fuel_fill_times`, `registered_teams`, qual/race setup fields, precip-before-session fields),
  `MemberInfo` (`loaned_car_packages`, `loaned_track_packages`),
  `SeriesResult` (`search_filters`),
  `SeriesSeasonsResult` (`content_package_ids`, `equalize_fuel_fill_times`, `forecast_gen_option`, `rain_high`/`rain_low`, `skipi_rating_exchanges`),
  `SeriesSeasonListResult` (`content_package_ids`, `equalize_fuel_fill_times`, `current_week_sched.track.config_name`),
  `TrackResult` (`video_link`)
- Fixed `ApiCoverageAnalyzer`'s `ResponseModelComparer` to correctly detect id-keyed dictionary responses (e.g. `car/assets`) instead of misreporting every id key as a missing model property

## [5.0.1]

- Update response type properties on Models/SeriesSeasonsResult.cs 

## [5.0.0]

### Breaking Changes
- **Removed deprecated authentication handlers**
  - `BearerTokenDelegatingHandler` removed - use `PasswordLimitedTokenHandler` or `TokenContextHandler` instead
  - `NoOpTokenProvider` removed - `TokenContextHandler` no longer requires a token provider
  - See v4.2.0 migration guide for replacement patterns

### Added
- **Significantly expanded API endpoint coverage** with dozens of new endpoints and improved consistency:
  - League roster endpoint (`GetLeagueRoster`)
  - Flair lookup endpoint (`GetFlair`)
  - Member awards with detailed instance data (`GetMemberAwards`, `MemberAwardInstance`)
  - Team membership endpoint (`GetTeamMembership`)
  - Session spectator subsession IDs (`GetSeasonSpectatorSubsessionIds`)
  - Series season lists and schedules (`GetSeriesSeasonList`, `GetSeriesSeasonSchedule`)
  - Session registered drivers list (`GetSessionRegDriversList`)
  - Enhanced hosted session details endpoint
- `HttpResponseStream` - stream-based HTTP response handling for improved performance with large responses
- `DateTimeOffsetExtensions` - utility extensions for date/time handling
- API Coverage Analyzer tool - developer utility for tracking endpoint implementation completeness

### Changed
- Improved parameter handling across all endpoints for better consistency with iRacing API specifications
- Enhanced model definitions with additional properties and better type accuracy
- Better alignment with official iRacing API documentation

### Fixed
- Corrected endpoint paths and parameter mappings for existing methods
- Improved response model property names to match API responses
- Fixed inconsistencies in optional parameter handling

## [4.2.2]

### Changed
- **MemberInfo schema updated continued from 4.2.1** to match iRacing API changes
  - Fixed `has_additional_content` to return bool.

## [4.2.1]

### Changed
- **MemberInfo schema updated** to match iRacing API changes
  - Removed properties no longer supplied by API: `Email`, `Username`, `LastTestTrack`, `LastTestCar`, `IsRaceOfficial`, `IsAI`, `BypassHostedPassword`
  - Added properties: `HasReadNDA`, `HasAdditionalContent`
  - `Road` license category split into `SportsCar` and `FormulaCar`
  - License categories added properties: `CategoryName`, `Seq`

## [4.2.0]

### Added
- `PasswordLimitedTokenHandler` - Dedicated handler for single-user authentication scenarios
  - Cleaner implementation focused solely on `ITokenProvider` authentication
  - Eliminates unnecessary dependencies and conditional logic
  - Recommended replacement for `BearerTokenDelegatingHandler` in Pattern 1 (single-user) scenarios
- `TokenContextHandler` - Dedicated handler for multi-user authentication scenarios
  - Focused solely on `ITokenContext` per-request token management
  - No dependency on `ITokenProvider` - eliminates need for `NoOpTokenProvider`
  - Recommended replacement for `BearerTokenDelegatingHandler` in Pattern 2 (multi-user) scenarios
- Optional `httpClientName` parameter to `IRacingApiService` constructor
  - Allows configuring custom HTTP client names instead of always using "IRacing"
  - Enables registering multiple `IRacingApiService` instances with different authentication strategies
  - Defaults to "IRacing" for backward compatibility
- Support for mixed authentication patterns using keyed services (.NET 8+)
  - Register both `PasswordLimitedTokenProvider` and `TokenContext` authentication in the same application
  - Use `[FromKeyedServices]` attribute to inject the appropriate service instance
  - Ideal for applications that need background jobs with service credentials AND user requests with per-request tokens

### Deprecated
- `BearerTokenDelegatingHandler` - Split into two focused handlers for better separation of concerns
  - Use `PasswordLimitedTokenHandler` for single-user scenarios (Pattern 1)
  - Use `TokenContextHandler` for multi-user scenarios (Pattern 2)
  - Marked as `[Obsolete]` in this version
  - Will be removed in future version
- `NoOpTokenProvider` - No longer needed with `TokenContextHandler`
  - `TokenContextHandler` doesn't require an `ITokenProvider` dependency
  - Marked as obsolete in this version
  - Will be removed in future version

### Changed
- `IRacingApiService` now uses configurable `_httpClientName` field instead of hardcoded `HttpClientName` constant
  - Internal implementation change with no breaking impact on existing code

### Migration Guide

#### Migrating from BearerTokenDelegatingHandler

**Pattern 1 (Single-User) - Before:**
```csharp
services.AddHttpClient(IRacingApiService.HttpClientName)
    .AddHttpMessageHandler<BearerTokenDelegatingHandler>();
services.AddTransient<BearerTokenDelegatingHandler>();
services.AddSingleton<ITokenProvider, PasswordLimitedTokenProvider>();
```

**Pattern 1 (Single-User) - After:**
```csharp
services.AddHttpClient(IRacingApiService.HttpClientName)
    .AddHttpMessageHandler<PasswordLimitedTokenHandler>();
services.AddTransient<PasswordLimitedTokenHandler>();
services.AddSingleton<ITokenProvider, PasswordLimitedTokenProvider>();
```

**Pattern 2 (Multi-User) - Before:**
```csharp
services.AddSingleton<ITokenContext, TokenContext>();
services.AddHttpClient(IRacingApiService.HttpClientName)
    .AddHttpMessageHandler<BearerTokenDelegatingHandler>();
services.AddTransient<BearerTokenDelegatingHandler>();
services.AddSingleton<ITokenProvider, NoOpTokenProvider>(); // No longer needed
```

**Pattern 2 (Multi-User) - After:**
```csharp
services.AddSingleton<ITokenContext, TokenContext>();
services.AddHttpClient(IRacingApiService.HttpClientName)
    .AddHttpMessageHandler<TokenContextHandler>();
services.AddTransient<TokenContextHandler>();
// No ITokenProvider needed!
```

#### Using Mixed Authentication (Pattern 3)

Applications can now register both authentication strategies simultaneously:

```csharp
// Register password-limited for background jobs
services.AddHttpClient("IRacing.PasswordLimited")
    .SetHandlerLifetime(TimeSpan.FromMinutes(5))
    .AddHttpMessageHandler<PasswordLimitedTokenHandler>();

services.AddTransient<PasswordLimitedTokenHandler>();
services.AddKeyedSingleton<ITokenProvider, PasswordLimitedTokenProvider>("PasswordLimited");
services.AddKeyedSingleton<IIRacingApiService, IRacingApiService>("PasswordLimited", (sp, key) =>
    new IRacingApiService(
        sp.GetRequiredService<IHttpClientFactory>(),
        sp.GetRequiredService<IOptions<IRacingDataSettings>>(),
        sp.GetRequiredService<ILogger<IRacingApiService>>(),
        "IRacing.PasswordLimited")); // Custom client name

// Register token-context for user requests
services.AddHttpClient("IRacing.TokenContext")
    .SetHandlerLifetime(TimeSpan.FromMinutes(5))
    .AddHttpMessageHandler<TokenContextHandler>();

services.AddTransient<TokenContextHandler>();
services.AddKeyedSingleton<ITokenContext, TokenContext>("TokenContext");
services.AddKeyedSingleton<IIRacingApiService, IRacingApiService>("TokenContext", (sp, key) =>
    new IRacingApiService(
        sp.GetRequiredService<IHttpClientFactory>(),
        sp.GetRequiredService<IOptions<IRacingDataSettings>>(),
        sp.GetRequiredService<ILogger<IRacingApiService>>(),
        "IRacing.TokenContext")); // Custom client name

// Inject using keyed services
public BackgroundService([FromKeyedServices("PasswordLimited")] IIRacingApiService api) { }
public UserController([FromKeyedServices("TokenContext")] IIRacingApiService api) { }
```

See README for complete examples of all three authentication patterns.

## [4.1.0]

### Added
- `ITokenContext` interface and `TokenContext` implementation for per-request bearer token management
  - Enables setting different bearer tokens for different API calls within the same application
  - Uses `AsyncLocal<T>` to maintain token context across async boundaries
  - Thread-safe and isolation-friendly for concurrent requests
- `NoOpTokenProvider` - a no-operation token provider for use when tokens are provided via `ITokenContext`
  - Returns empty string, allowing `BearerTokenDelegatingHandler` to use context tokens exclusively
  - Simplifies configuration when using OAuth authorization code flow with per-user tokens
- `BearerTokenDelegatingHandler` now supports optional `ITokenContext` parameter
  - Prioritizes context tokens over provider tokens when both are available
  - Falls back to `ITokenProvider` when no context token is set
  - Throws `InvalidOperationException` when neither context nor provider has a token
- `TestWrapper.Bearer` example project demonstrating OAuth authorization code flow usage
  - Shows how to use `ITokenContext.SetToken()` for per-request authentication
  - Includes setup instructions for obtaining bearer tokens from iRacing OAuth

### Changed
- `BearerTokenDelegatingHandler` constructor now accepts optional `ITokenContext` parameter
  - Backward compatible - existing code without token context continues to work

### Migration Guide

#### Using Token Context for Per-Request Bearer Tokens

**New pattern for OAuth authorization code flow:**
```csharp
// Register token context for per-request tokens
services.AddSingleton<ITokenContext, TokenContext>();

// Register HTTP client with authentication handler
services.AddHttpClient(IRacingApiService.HttpClientName)
    .SetHandlerLifetime(TimeSpan.FromMinutes(5))
    .AddHttpMessageHandler<BearerTokenDelegatingHandler>();

// Register services
services.AddTransient<BearerTokenDelegatingHandler>();
services.AddSingleton<ITokenProvider, NoOpTokenProvider>(); // Use NoOp when tokens come from context
services.AddSingleton<IRacingApiService>();

// Usage - set token per request
var tokenContext = provider.GetRequiredService<ITokenContext>();
var iRacingApiService = provider.GetRequiredService<IRacingApiService>();

using (tokenContext.SetToken(userBearerToken))
{
    var memberInfo = await iRacingApiService.GetMemberInfo();
    // API calls within this scope use userBearerToken
}
```

See `TestWrapper.Bearer` project for a complete example.

## [4.0.0]

### Breaking Changes
- **RestSharp Removed**: Migrated from RestSharp to native HttpClient with HttpClientFactory
  - Better resource management and connection pooling
  - Simplified dependency injection
- **IRacingApiService Constructor Changes**: Complete signature redesign
  - Old (v3.x): `IRacingApiService(ITokenProvider tokenProvider)` with RestSharp
  - New (v4.x): `IRacingApiService(IHttpClientFactory httpClientFactory, IOptions<IRacingDataSettings>? settings, ILogger<IRacingApiService> logger)`
  - Authentication now handled via `BearerTokenDelegatingHandler` instead of being tied to RestSharp
  - Must register `IRacingApiService` through dependency injection (see Migration Guide below)

### Added
- `MaxParallelAssetRequests` setting in `IRacingDataSettings` (default: 10)
  - Limits concurrent asset downloads to prevent connection pool exhaustion and rate limiting
  - Configurable for different network conditions and rate limit requirements

### Changed
- HTTP client implementation migrated from RestSharp to native `HttpClient` with `IHttpClientFactory`
- Better error handling with improved error messages from API responses
- Rate limit detection now uses `Retry-After` header instead of response body parsing
  - Eliminates unnecessary response buffering for better memory efficiency
  - Removes sync-over-async code for cleaner implementation
  - Based on iRacing's documented behavior: 400 BadRequest + Retry-After header for rate limiting

### Fixed
- Unbounded parallelism in `GetAssets` method that could cause connection pool exhaustion when downloading many assets
- Proper disposal of HTTP responses in retry policies to prevent resource leaks
- Memory usage by eliminating response buffering in retry predicates

### Migration Guide

#### Constructor Usage Changes

**Before (v3.x):**
```csharp
services.AddSingleton<ITokenProvider, PasswordLimitedTokenProvider>();
services.AddSingleton<IRacingApiService>(sp =>
{
    var tokenProvider = sp.GetRequiredService<ITokenProvider>();
    return new IRacingApiService(tokenProvider); // RestSharp-based
});
```

**After (v4.x):**
```csharp
// Configure OAuth settings (if not already done)
services.Configure<PasswordLimitedTokenProviderSettings>(
    Configuration.GetSection("OAuth"));

// Register HTTP client with authentication handler
services.AddHttpClient(IRacingApiService.HttpClientName)
    .SetHandlerLifetime(TimeSpan.FromMinutes(5))
    .AddHttpMessageHandler<BearerTokenDelegatingHandler>();

// Register services
services.AddTransient<BearerTokenDelegatingHandler>();
services.AddSingleton<ITokenProvider, PasswordLimitedTokenProvider>();
services.AddSingleton<IRacingApiService>();
```

#### Key Changes
1. **No more RestSharp dependency** - Now uses native `HttpClient` for better performance
2. **IHttpClientFactory required** - Better resource management and connection pooling
3. **Authentication via delegating handler** - `BearerTokenDelegatingHandler` handles token injection
4. **Dependency injection required** - Constructor complexity makes DI the only practical approach

See README for complete setup instructions including user secrets configuration.

## [3.0.1] - 2025-12-18

### Fixed
- Fixed `GetChunkInfoData` incorrectly including Authorization header when fetching chunk data from AWS S3
  - Authorization headers are now only included for requests to the iRacing base URL
  - External URLs (e.g., `https://scorpio-assets.s3.amazonaws.com`) no longer receive authentication headers

## [3.0.0] - 2025-12-17

### Breaking Changes
- **OAuth 2.0 Migration**: Replaced legacy cookie-based authentication with OAuth 2.0 Password Limited grant type
  - `IRacingAuthenticator` (cookie-based) has been **removed** - use `BearerTokenDelegatingHandler` with `ITokenProvider` instead
  - `IRacingApiService` constructor now requires `IHttpClientFactory` and `ILogger` - authentication is handled via delegating handler
  - Configuration changes: `IRacingDataSettings.Username` and `IRacingDataSettings.Password` properties **removed**
- **Interface changes**: `ITokenProvider.GetTokenAsync()` now includes optional `CancellationToken` parameter
- **Migration required**: See README for updated OAuth configuration examples using `PasswordLimitedTokenProviderSettings`

### Added
- `ITokenProvider` interface for flexible OAuth token management
- `PasswordLimitedTokenProvider` - OAuth 2.0 Password Limited grant implementation with:
  - Automatic token caching and refresh
  - Proper resource disposal via `IDisposable`
  - Input validation for required configuration
  - Comprehensive error handling with detailed error messages
  - Cancellation token support for async operations
  - Uses `IHttpClientFactory` for proper HTTP client management
- `BearerTokenDelegatingHandler` for HttpClient OAuth integration
  - Intelligently adds authentication only to iRacing base URL requests
  - External URLs (S3, CDN) do not receive authentication headers
- `PasswordLimitedTokenProviderSettings` configuration class
- iRacing-specific secret masking algorithm (Base64-encoded SHA-256)
- Comprehensive unit test coverage (31 tests) for OAuth token provider
- CI/CD workflow with automated test execution
- Security warnings in README about credential storage
- HttpClient resource management improvements (proper disposal, response buffering)

### Changed
- Rate limiting detection now handles iRacing's specific implementation (400 + "unauthorized_client" + Retry-After header)
- Polly retry policies updated to respect `Retry-After` header for rate limiting
- Error messages now preserve full OAuth error response content for better debugging
- Token expiry calculations handle edge cases (tokens with < 60 second lifetime)
- JSON deserialization now case-insensitive for OAuth responses

### Fixed
- Resource leaks: `SemaphoreSlim` and `HttpClient` now properly disposed
- Error content preservation: All OAuth failures now include detailed error information
- Rate limit handling: Correctly interprets iRacing's 400 BadRequest as rate limiting (not authorization failure)
- Token expiry edge cases: Tokens with very short lifetimes no longer cause negative expiry times

### Technical Details
- OAuth tokens cached with 60-second safety buffer before expiration
- Automatic token refresh when access token expires but refresh token is still valid
- Falls back to password grant if refresh token is expired or unavailable
- Thread-safe token acquisition using `SemaphoreSlim`

### Migration Guide
**Before (v2.x):**
```csharp
services.AddSingleton<IRacingApiService>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<IRacingDataSettings>>().Value;
    return new IRacingApiService(settings.Username, settings.Password, settings);
});
```

**After (v3.x):**
```csharp
// Configure OAuth settings
services.Configure<PasswordLimitedTokenProviderSettings>(
    Configuration.GetSection("OAuth"));

// Register HTTP client with authentication handler
services.AddHttpClient(IRacingApiService.HttpClientName)
    .SetHandlerLifetime(TimeSpan.FromMinutes(5))
    .AddHttpMessageHandler<BearerTokenDelegatingHandler>();

// Register services
services.AddTransient<BearerTokenDelegatingHandler>();
services.AddSingleton<ITokenProvider, PasswordLimitedTokenProvider>();
services.AddSingleton<IRacingApiService>();
```

See README for complete setup instructions including user secrets configuration.

## [2.0.0] - 2025-12-11

### Breaking Changes
- **Constructor signature change**: `IRacingAuthenticator` now requires a `RetryPolicySettings` parameter. If you directly instantiate this class, update your code to pass retry settings.
- **Dropped .NET 6 support**: Minimum supported framework is now .NET 8.0. .NET 6 reached end-of-life in November 2024.
- **Exception handling**: Authentication failures now throw `ErrorResponseException` instead of `HttpRequestException`. Use `ex.ResultCode` to check specific status codes (401, 403, 429, 503, etc.).

### Added
- Configurable retry policies via `RetryPolicySettings` class
- Support for HTTP 503 (Service Unavailable) error handling with configurable retry behavior
- Centralized `RetryPolicyBuilder` for consistent retry behavior across all API calls
- Retry policy configuration in `IRacingDataSettings.RetryPolicy`
- .NET 10 support
- XML documentation for `ErrorResponseException`

### Changed
- Refactored retry logic to use Polly policies consistently across authentication and API requests
- Improved rate limit (429) handling with smart delay based on `X-RateLimit-Reset` header
- HTTP 503 errors now default to fail immediately (0 retries) since they typically indicate long maintenance windows
- Server error (5xx) retries now use exponential backoff

### Technical Details
- Rate limit retries: Up to 3 attempts with smart delay based on reset header (default 15s fallback)
- Server error retries: Up to 3 attempts with exponential backoff (200ms base delay)
- Service unavailable retries: Configurable (default 0 retries, 60s delay if enabled)

## [1.0.2] - 2025-06-28

### Changed
- Updated to .NET 8.0
- Deprecated club-related endpoints (iRacing 2025 Season 3 API changes)

## [0.9.1] - 2025-05-28

### Added
- Project initialization
- Basic API wrapper structure

[5.0.0]: https://github.com/mikeruhl/frenetik.iRacingApiWrapper/compare/v4.2.2...v5.0.0
[4.2.1]: https://github.com/mikeruhl/frenetik.iRacingApiWrapper/compare/v4.2.0...v4.2.1
[4.2.0]: https://github.com/mikeruhl/frenetik.iRacingApiWrapper/compare/v4.1.0...v4.2.0
[4.1.0]: https://github.com/mikeruhl/frenetik.iRacingApiWrapper/compare/v4.0.0...v4.1.0
[4.0.0]: https://github.com/mikeruhl/frenetik.iRacingApiWrapper/compare/v3.0.1...v4.0.0
[3.0.1]: https://github.com/mikeruhl/frenetik.iRacingApiWrapper/compare/v3.0.0...v3.0.1
[3.0.0]: https://github.com/mikeruhl/frenetik.iRacingApiWrapper/compare/v2.0.0...v3.0.0
[2.0.0]: https://github.com/mikeruhl/frenetik.iRacingApiWrapper/compare/v1.0.2...v2.0.0
[1.0.2]: https://github.com/mikeruhl/frenetik.iRacingApiWrapper/compare/v0.9.2...v1.0.2
[0.9.2]: https://github.com/mikeruhl/frenetik.iRacingApiWrapper/compare/v0.9.1...v0.9.2
[0.9.1]: https://github.com/mikeruhl/frenetik.iRacingApiWrapper/releases/tag/v0.9.1
