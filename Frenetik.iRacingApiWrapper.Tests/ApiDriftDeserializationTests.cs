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
}
