using Newtonsoft.Json;
using StephHoel.AddMoney;
using Xunit;

namespace ModsStardewValley.Tests.AddMoney;

public sealed class AddMoneyConfigInvalidTokenTests
{
    [Theory]
    [InlineData(@"{""GoldToAdd"":""123""}")]
    [InlineData(@"{""GoldToAdd"":true}")]
    public void Normalize_RejectsNonNumericGoldValues(string json)
    {
        ModConfig config = JsonConvert.DeserializeObject<ModConfig>(json)!;

        Assert.Throws<JsonSerializationException>(() => ConfigUtils.Normalize(config));
    }
}
