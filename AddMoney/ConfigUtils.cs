using System.Globalization;
using System.Numerics;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace StephHoel.AddMoney;

public static class ConfigUtils
{
    /// <summary>
    /// Normalizes the raw configured number to the supported non-negative Int32 range.
    /// Negative values become zero; values above Int32.MaxValue are clamped to Int32.MaxValue.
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

        // Check the sign before truncating decimals: even -0.99 must become zero.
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
                var integer = BigInteger.Parse(
                    token.ToString(Formatting.None),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture
                );
                cfg.GoldToAdd = integer > int.MaxValue ? int.MaxValue : (int)integer;
                if (integer > int.MaxValue)
                {
                    onInvalidGoldToAdd?.Invoke(
                        $"The configured GoldToAdd value exceeds {int.MaxValue}. It was clamped to {int.MaxValue}."
                    );
                    onNormalization?.Invoke(cfg);
                }

                return cfg;

            case JTokenType.Float:
                if (decimal.TryParse(token.ToString(Formatting.None), NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
                {
                    var truncated = decimal.Truncate(number);
                    cfg.GoldToAdd = truncated > int.MaxValue ? int.MaxValue : (int)truncated;
                    if (truncated > int.MaxValue)
                    {
                        onInvalidGoldToAdd?.Invoke(
                            $"The configured GoldToAdd value exceeds {int.MaxValue}. It was clamped to {int.MaxValue}."
                        );
                    }

                    onNormalization?.Invoke(cfg);
                    return cfg;
                }

                // A positive JSON number outside Decimal's representable range is
                // necessarily above Int32.MaxValue and is safely clamped.
                cfg.GoldToAdd = int.MaxValue;
                onInvalidGoldToAdd?.Invoke(
                    $"The configured GoldToAdd value exceeds {int.MaxValue}. It was clamped to {int.MaxValue}."
                );
                onNormalization?.Invoke(cfg);
                return cfg;

            default:
                throw new JsonSerializationException(
                    "The GoldToAdd configuration value must be a JSON number."
                );
        }

    }
}
