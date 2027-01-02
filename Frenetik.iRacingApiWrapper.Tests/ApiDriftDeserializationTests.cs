using System.Text.Json;
using Frenetik.iRacingApiWrapper.Models;

namespace Frenetik.iRacingApiWrapper.Tests;

public class ApiDriftDeserializationTests
{
    [Fact]
    public void SeriesSeasonsResult_ReadsEligibilityAndUnownedPackages()
    {
        const string json = """
            {"elig": {"own_car": true, "own_track": false}, "has_mpr": true, "unowned_track_package_ids": [12, 34]}
            """;

        var season = JsonSerializer.Deserialize<SeriesSeasonsResult>(json);

        Assert.NotNull(season);
        Assert.True(season.Elig.OwnCar);
        Assert.False(season.Elig.OwnTrack);
        Assert.True(season.HasMpr);
        Assert.Equal([12, 34], season.UnownedTrackPackageIds);
    }

    [Fact]
    public void SeriesSeasonScheduleResult_ReadsUnownedPackages()
    {
        var result = JsonSerializer.Deserialize<SeriesSeasonScheduleResult>("""{"unowned_track_package_ids": [7]}""");

        Assert.NotNull(result);
        Assert.Equal([7], result.UnownedTrackPackageIds);
    }

    [Fact]
    public void Car_ReadsAllowEqualizeFuelFill()
    {
        var car = JsonSerializer.Deserialize<Car>("""{"allow_equalize_fuel_fill": true}""");

        Assert.NotNull(car);
        Assert.True(car.AllowEqualizeFuelFill);
    }

    [Fact]
    public void Session_ReadsSessionDesc()
    {
        var session = JsonSerializer.Deserialize<Session>("""{"session_desc": "Friday night race"}""");

        Assert.NotNull(session);
        Assert.Equal("Friday night race", session.SessionDesc);
    }

    [Fact]
    public void ResultsSeasonResultsListItem_ReadsSessionFlags()
    {
        var item = JsonSerializer.Deserialize<ResultsSeasonResultsListItem>(
            """{"cust_session": true, "friend_session": false, "watched_session": true}""");

        Assert.NotNull(item);
        Assert.True(item.CustSession);
        Assert.False(item.FriendSession);
        Assert.True(item.WatchedSession);
    }

    private const string DriverResultJson = """
        "cust_id": 42, "starting_position": 7, "starting_position_in_class": 3, "finish_position": 5,
        "finish_position_in_class": 0, "laps_complete": 20, "laps_led": 4, "incidents": 6, "car_id": 88,
        "car_name": "Car", "car_name_abbreviated": "C", "car_class_id": 4048, "car_class_name": "Class",
        "car_class_short_name": "CL"
        """;

    [Fact]
    public void ResultsSearchSeriesChunkInfoData_ReadsDriverResult()
    {
        var row = JsonSerializer.Deserialize<ResultsSearchSeriesChunkInfoData>(
            "{" + DriverResultJson + """
            , "champ_points": -1, "drop_race": true, "season_license_group": 4, "season_license_group_name": "Class B"}
            """);

        Assert.NotNull(row);
        Assert.Equal(42, row.CustId);
        Assert.Equal(7, row.StartingPosition);
        Assert.Equal(3, row.StartingPositionInClass);
        Assert.Equal(5, row.FinishPosition);
        Assert.Equal(0, row.FinishPositionInClass);
        Assert.Equal(20, row.LapsComplete);
        Assert.Equal(4, row.LapsLed);
        Assert.Equal(6, row.Incidents);
        Assert.Equal(88, row.CarId);
        Assert.Equal("Car", row.CarName);
        Assert.Equal("C", row.CarNameAbbreviated);
        Assert.Equal(4048, row.CarClassId);
        Assert.Equal("Class", row.CarClassName);
        Assert.Equal("CL", row.CarClassShortName);
        Assert.Equal(-1, row.ChampPoints);
        Assert.True(row.DropRace);
        Assert.Equal(4, row.SeasonLicenseGroup);
        Assert.Equal("Class B", row.SeasonLicenseGroupName);
    }

    [Fact]
    public void ResultsSearchSeriesChunkInfoData_LeavesDriverResultNullWhenAbsent()
    {
        var row = JsonSerializer.Deserialize<ResultsSearchSeriesChunkInfoData>("""{"subsession_id": 1}""");

        Assert.NotNull(row);
        Assert.Null(row.CustId);
        Assert.Null(row.FinishPosition);
        Assert.Null(row.FinishPositionInClass);
        Assert.Null(row.Incidents);
        Assert.Null(row.DropRace);
        Assert.Null(row.CarName);
    }

    [Fact]
    public void ResultSearchHostedChunkInfoData_ReadsDriverResultAndEventDetails()
    {
        var row = JsonSerializer.Deserialize<ResultSearchHostedChunkInfoData>(
            "{" + DriverResultJson + """
            , "event_average_lap": 900000, "event_best_lap_time": 890000, "winner_name": "Winner",
            "league_name": "League", "league_season_name": "Season 1", "license_category": "Oval"}
            """);

        Assert.NotNull(row);
        Assert.Equal(42, row.CustId);
        Assert.Equal(5, row.FinishPosition);
        Assert.Equal(0, row.FinishPositionInClass);
        Assert.Equal(6, row.Incidents);
        Assert.Equal("Car", row.CarName);
        Assert.Equal(900000, row.EventAverageLap);
        Assert.Equal(890000, row.EventBestLapTime);
        Assert.Equal("Winner", row.WinnerName);
        Assert.Equal("League", row.LeagueName);
        Assert.Equal("Season 1", row.LeagueSeasonName);
        Assert.Equal("Oval", row.LicenseCategory);
    }

    [Fact]
    public void SearchParameters_ReadEchoedFilters()
    {
        const string json = """
            {"finish_range_begin": "2026-10-01T00:00Z", "finish_range_end": "2026-10-28T00:00Z",
             "session_name": "race", "league_season_id": 9}
            """;

        var series = JsonSerializer.Deserialize<ResultsSearchSeriesDataParameters>(json);
        var hosted = JsonSerializer.Deserialize<ResultSearchHostedParams>(json);

        Assert.NotNull(series);
        Assert.Equal("2026-10-01T00:00Z", series.FinishRangeBegin);
        Assert.Equal("2026-10-28T00:00Z", series.FinishRangeEnd);
        Assert.NotNull(hosted);
        Assert.Equal("2026-10-01T00:00Z", hosted.FinishRangeBegin);
        Assert.Equal("2026-10-28T00:00Z", hosted.FinishRangeEnd);
        Assert.Equal("race", hosted.SessionName);
        Assert.Equal(9, hosted.LeagueSeasonId);
    }

    [Fact]
    public void StatsSeasonTtResultsChunkInfoData_ReadsCountryAndWeek()
    {
        var row = JsonSerializer.Deserialize<StatsSeasonTtResultsChunkInfoData>(
            """{"country_code": "US", "country": "United States", "week": 3}""");

        Assert.NotNull(row);
        Assert.Equal("US", row.CountryCode);
        Assert.Equal("United States", row.Country);
        Assert.Equal(3, row.Week);
    }

    private const string StandingsAveragesJson =
        """{"avg_start_position": 5.0, "avg_finish_position": 7.25, "avg_field_size": 21.5}""";

    [Fact]
    public void StatsSeasonDriverStandingsChunkInfoData_ReadsDecimalAverages()
    {
        var row = JsonSerializer.Deserialize<StatsSeasonDriverStandingsChunkInfoData>(StandingsAveragesJson);

        Assert.NotNull(row);
        Assert.Equal(5.0, row.AverageStartPosition);
        Assert.Equal(7.25, row.AverageFinishPosition);
        Assert.Equal(21.5, row.AverageFieldSize);
    }

    [Fact]
    public void StatsSeasonTeamStandingsChunkInfoData_ReadsDecimalAverages()
    {
        var row = JsonSerializer.Deserialize<StatsSeasonTeamStandingsChunkInfoData>(StandingsAveragesJson);

        Assert.NotNull(row);
        Assert.Equal(5.0, row.AverageStartPosition);
        Assert.Equal(7.25, row.AverageFinishPosition);
        Assert.Equal(21.5, row.AverageFieldSize);
    }

    [Fact]
    public void StatsSeasonTtStandingsChunkInfoData_ReadsDecimalAverages()
    {
        var row = JsonSerializer.Deserialize<StatsSeasonTtStandingsChunkInfoData>(StandingsAveragesJson);

        Assert.NotNull(row);
        Assert.Equal(5.0, row.AvgStartPosition);
        Assert.Equal(7.25, row.AvgFinishPosition);
        Assert.Equal(21.5, row.AvgFieldSize);
    }
}
