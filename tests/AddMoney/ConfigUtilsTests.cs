using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
    public void Normalize_ReturnsSameConfigurationWhenNoRawJsonTokenExists()
    {
        var config = new ModConfig
        {
            ButtonToAddMoney = StardewModdingAPI.SButton.H,
            GoldToAdd = 25
        };

        var result = ConfigUtils.Normalize(config);

        Assert.Same(config, result);
        Assert.Equal(StardewModdingAPI.SButton.H, result.ButtonToAddMoney);
        Assert.Equal(25, result.GoldToAdd);
    }
}

public sealed class AddMoneyConfigNumericTests
{
    [Theory]
    [InlineData("{\"GoldToAdd\":123}", 123)]
    [InlineData("{\"GoldToAdd\":123.99}", 123)]
    [InlineData("{\"GoldToAdd\":123.50}", 123)]
    [InlineData("{\"GoldToAdd\":-123.99}", 0)]
    [InlineData("{\"GoldToAdd\":-0.99}", 0)]
    [InlineData("{\"GoldToAdd\":-123}", 0)]
    [InlineData("{\"GoldToAdd\":0}", 0)]
    [InlineData("{\"GoldToAdd\":2147483647}", int.MaxValue)]
    public void Normalize_ConvertsNegativeValuesToZeroAndTruncatesPositiveDecimals(string json, int expected)
    {
        var config = JsonConvert.DeserializeObject<ModConfig>(json)!;

        ConfigUtils.Normalize(config);

        Assert.Equal(expected, config.GoldToAdd);
    }

    [Theory]
    [InlineData("{\"ButtonToAddMoney\":\"H\",\"GoldToAdd\":2147483648}")]
    [InlineData("{\"ButtonToAddMoney\":\"H\",\"GoldToAdd\":2147483648.99}")]
    [InlineData("{\"ButtonToAddMoney\":\"H\",\"GoldToAdd\":1e100}")]
    public void Normalize_ClampsValuesAboveIntMaxValueAndPreservesOtherSettings(string json)
    {
        var config = JsonConvert.DeserializeObject<ModConfig>(json)!;
        string? warning = null;

        var writes = 0;
        ConfigUtils.Normalize(config, message => warning = message, _ => writes++);

        Assert.Equal(1, writes);
        Assert.Equal(StardewModdingAPI.SButton.H, config.ButtonToAddMoney);
        Assert.Equal(int.MaxValue, config.GoldToAdd);
        Assert.Contains("exceeds", warning, StringComparison.OrdinalIgnoreCase);
    }


    [Theory]
    [InlineData("{\"ButtonToAddMoney\":\"H\",\"GoldToAdd\":-25}")]
    [InlineData("{\"ButtonToAddMoney\":\"H\",\"GoldToAdd\":-25.75}")]
    [InlineData("{\"ButtonToAddMoney\":\"H\",\"GoldToAdd\":-0.99}")]
    public void Normalize_ConvertsNegativeValuesToZeroAndPersistsCorrection(string json)
    {
        var config = JsonConvert.DeserializeObject<ModConfig>(json)!;
        string? warning = null;
        ModConfig? persisted = null;

        ConfigUtils.Normalize(config, message => warning = message, value => persisted = value);

        Assert.Equal(StardewModdingAPI.SButton.H, config.ButtonToAddMoney);
        Assert.Equal(0, config.GoldToAdd);
        Assert.Same(config, persisted);
        Assert.Contains("negative", warning, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Normalize_PersistsDecimalValuesAsIntegers()
    {
        var config = JsonConvert.DeserializeObject<ModConfig>(
            "{\"ButtonToAddMoney\":\"H\",\"GoldToAdd\":123.99}"
        )!;
        ModConfig? persisted = null;

        ConfigUtils.Normalize(config, onNormalization: value => persisted = value);

        Assert.Same(config, persisted);
        Assert.Equal(StardewModdingAPI.SButton.H, persisted!.ButtonToAddMoney);
        Assert.Equal(123, persisted.GoldToAdd);
    }

    [Fact]
    public void Normalize_DoesNotPersistAlreadyValidIntegerValues()
    {
        var config = JsonConvert.DeserializeObject<ModConfig>("{\"GoldToAdd\":123}")!;
        var writes = 0;

        ConfigUtils.Normalize(config, onNormalization: _ => writes++);

        Assert.Equal(0, writes);
    }

    [Fact]
    public void Normalize_DoesNotReapplyOriginalJsonValueAfterConfigurationChanges()
    {
        var config = JsonConvert.DeserializeObject<ModConfig>("{\"GoldToAdd\":123.99}")!;

        ConfigUtils.Normalize(config);
        config.GoldToAdd = 456;
        ConfigUtils.Normalize(config);

        Assert.Equal(456, config.GoldToAdd);
    }

    [Fact]
    public void Normalize_SerializesTruncatedValueAsInteger()
    {
        var config = JsonConvert.DeserializeObject<ModConfig>("{\"GoldToAdd\":123.99}")!;

        ConfigUtils.Normalize(config);

        var serialized = JObject.Parse(JsonConvert.SerializeObject(config));
        Assert.Equal(JTokenType.Integer, serialized["GoldToAdd"]!.Type);
        Assert.Equal(123, (int)serialized["GoldToAdd"]!);
    }
}
