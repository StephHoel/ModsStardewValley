namespace StephHoel.AddMoney;

public static class ConfigLoader
{
    /// <summary>
    /// Loads a configuration and replaces it with defaults if SMAPI can't read it.
    /// </summary>
    public static T Load<T>(
        Func<T> readConfig,
        Func<T> createDefault,
        Action<T> writeConfig,
        Action<Exception> onReadError
    ) where T : class
    {
        try
        {
            return readConfig();
        }
        catch (Exception ex)
        {
            onReadError(ex);

            var config = createDefault();
            writeConfig(config);
            return config;
        }
    }
}
