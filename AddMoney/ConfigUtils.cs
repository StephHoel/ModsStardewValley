using System.Globalization;
using System.Numerics;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace StephHoel.AddMoney;

public static class ConfigUtils
{
    private const int DefaultGoldToAdd = 100_000;

    /// <summary>
    /// Normalizes the raw configured number to a non-negative integer without rounding.
    /// Negative values become zero; values above Int32.MaxValue reset independently.
    /// </summary>
    public static ModConfig Normalize(
        ModConfig cfg,
        Action<string>? onInvalidGoldToAdd = null,
        Action<ModConfig>? onNormalization = null
    )
    {
        var token = cfg.GoldToAddToken;
        cfg.ClearGoldToAddToken();
        if (token is null)
            return cfg;

        // Check the sign before truncating decimals: even -0.99 must become zero,
        // rather than being treated as an otherwise valid truncated zero.
        if (token.ToString(Formatting.None).StartsWith("-", StringComparison.Ordinal))
        {
            cfg.GoldToAdd = 0;
            onInvalidGoldToAdd?.Invoke(
                "The configured GoldToAdd value is negative. It was normalized to 0."
            );
            onNormalization?.Invoke(cfg);
            return cfg;
        }

        switch (token.Type)
        {
            case JTokenType.Integer:
                if (BigInteger.TryParse(token.ToString(Formatting.None), NumberStyles.Integer, CultureInfo.InvariantCulture, out var integer)
                    && integer <= int.MaxValue)
                {
                    cfg.GoldToAdd = (int)integer;
                    return cfg;
                }

                break;

            case JTokenType.Float:
                if (decimal.TryParse(token.ToString(Formatting.None), NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
                {
                    var truncated = decimal.Truncate(number);
                    if (truncated <= int.MaxValue)
                    {
                        cfg.GoldToAdd = (int)truncated;
                        onNormalization?.Invoke(cfg);
                        return cfg;
                    }
                }

                break;

            default:
                throw new JsonSerializationException(
                    "The GoldToAdd configuration value must be a JSON number."
                );
        }

        cfg.GoldToAdd = DefaultGoldToAdd;
        onInvalidGoldToAdd?.Invoke(
            $"The configured GoldToAdd value exceeds the supported range (0 to {int.MaxValue}). It was reset to the default value ({DefaultGoldToAdd})."
        );
        onNormalization?.Invoke(cfg);

        return cfg;
    }
}
