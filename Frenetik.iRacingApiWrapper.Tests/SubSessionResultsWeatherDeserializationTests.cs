using System.Text.Json;
using Frenetik.iRacingApiWrapper.Models;

namespace Frenetik.iRacingApiWrapper.Tests;

public class SubSessionResultsWeatherDeserializationTests
{
    [Theory]
    [InlineData("84.21374", 84.21374)]
    [InlineData("0", 0d)]
    [InlineData("100", 100d)]
    public void WeatherResult_ReadsPrecipTimePct_AsANumberThatNeedNotBeAnInt(string json, double expected)
    {
        var weather = JsonSerializer.Deserialize<SubSessionResults.WeatherResult>($$"""{"precip_time_pct": {{json}}}""");
        Assert.NotNull(weather);
        Assert.Equal(expected, weather.PrecipTimePct);
    }
}
