using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using StardewModdingAPI;

namespace StephHoel.AddMoney;

public class ModConfig
{
    private JToken? goldToAddToken;

    /// <summary>
    /// Button to Add Money
    /// </summary>
    public SButton ButtonToAddMoney { get; set; } = SButton.G;

    /// <summary>
    /// Gold to Add on Wallet. Only whole gold amounts are supported.
    /// </summary>
    [JsonIgnore]
    public int GoldToAdd { get; set; } = 100_000;

    // Keep the original JSON number until normalization so decimal values can be
    // truncated explicitly instead of relying on Json.NET's numeric conversion.
    [JsonProperty(nameof(GoldToAdd))]
    private JToken? GoldToAddJson
    {
        get => new JValue(GoldToAdd);
        set => goldToAddToken = value;
    }

    internal JToken? GoldToAddToken => goldToAddToken;

    internal void ClearGoldToAddToken() => goldToAddToken = null;
}
