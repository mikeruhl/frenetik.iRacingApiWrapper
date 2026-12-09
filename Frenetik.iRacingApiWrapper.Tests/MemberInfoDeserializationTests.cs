using System.Text.Json;
using Frenetik.iRacingApiWrapper.Models;

namespace Frenetik.iRacingApiWrapper.Tests;

public class MemberInfoDeserializationTests
{
    [Theory]
    [InlineData("12.5", 12.5)]
    [InlineData("3000000000", 3000000000d)]
    [InlineData("250", 250d)]
    public void AccountInfo_ReadsIrCredits_AsANumberThatNeedNotBeAnInt(string json, double expected)
    {
        var account = JsonSerializer.Deserialize<AccountInfo>($$"""{"ir_credits": {{json}}}""");

        Assert.NotNull(account);
        Assert.Equal(expected, account.IrCredits);
    }
}
