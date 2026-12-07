using Newtonsoft.Json;
using StephHoel.AddMoney;
using Xunit;

namespace ModsStardewValley.Tests.AddMoney;

public class ConfigLoaderTests
{
    [Fact]
    public void Load_ReturnsLoadedConfig_WhenValidJsonIsRead()
    {
        const string json = "{\"Amount\":250}";
        var writes = 0;
        var errors = 0;

        var result = ConfigLoader.Load(
            readConfig: () => JsonConvert.DeserializeObject<TestConfig>(json)!,
            createDefault: () => new TestConfig { Amount = 100000 },
            writeConfig: _ => writes++,
            onReadError: _ => errors++
        );

        Assert.Equal(250, result.Amount);
        Assert.Equal(0, writes);
        Assert.Equal(0, errors);
    }

    [Fact]
    public void Load_RestoresAndPersistsDefaults_WhenJsonIsMalformed()
    {
        const string json = "{\"Amount\":";
        var defaults = new TestConfig { Amount = 100000 };
        TestConfig? persisted = null;
        Exception? logged = null;

        var result = ConfigLoader.Load(
            readConfig: () => JsonConvert.DeserializeObject<TestConfig>(json)!,
            createDefault: () => defaults,
            writeConfig: config => persisted = config,
            onReadError: exception => logged = exception
        );

        Assert.Same(defaults, result);
        Assert.Same(defaults, persisted);
        Assert.IsAssignableFrom<JsonException>(logged);
    }

    [Fact]
    public void Load_RestoresAndPersistsDefaults_WhenPropertyHasIncompatibleType()
    {
        const string json = "{\"Amount\":\"not-a-number\"}";
        var defaults = new TestConfig { Amount = 100000 };
        TestConfig? persisted = null;
        Exception? logged = null;

        var result = ConfigLoader.Load(
            readConfig: () => JsonConvert.DeserializeObject<TestConfig>(json)!,
            createDefault: () => defaults,
            writeConfig: config => persisted = config,
            onReadError: exception => logged = exception
        );

        Assert.Same(defaults, result);
        Assert.Same(defaults, persisted);
        Assert.IsAssignableFrom<JsonException>(logged);
    }

    public sealed class TestConfig
    {
        public int Amount { get; set; }
    }
}

public sealed class AddMoneyConfigUtilsTests
{
    [Fact]
    public void Normalize_ReturnsSameConfigurationWithoutChangingConfiguredValues()
    {
        var config = new ModConfig
        {
            ButtonToAddMoney = StardewModdingAPI.SButton.H,
            GoldToAdd = -25
        };

        var result = ConfigUtils.Normalize(config);

        Assert.Same(config, result);
        Assert.Equal(StardewModdingAPI.SButton.H, result.ButtonToAddMoney);
        Assert.Equal(-25, result.GoldToAdd);
    }
}
