using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace StephHoel.AddMoney.Events;

public class OnButtonPressed(Func<ModConfig> getConfig, IMonitor monitor)
{
    /// <summary>Raised after the player presses a button on the keyboard, controller, or mouse.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event data.</param>
    public void Main(object? sender, ButtonPressedEventArgs e)
    {
        var config = getConfig();
        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady: Context.IsWorldReady,
            isConfiguredButton: e.Button == config.ButtonToAddMoney,
            isTextInputActive: Game1.keyboardDispatcher.Subscriber is not null,
            isMenuOpen: Game1.activeClickableMenu is not null,
            requestedAmount: config.GoldToAdd,
            getCurrentBalance: () => Game1.player?.Money
        );

        if (!result.ShouldHandle)
            return;

        var operation = result.Operation!.Value;

        switch (operation.Status)
        {
            case MoneyAdditionStatus.PlayerUnavailable:
                monitor.Log("The player is unavailable. The balance was not changed.", LogLevel.Warn);
                Game1.addHUDMessage(new HUDMessage(I18n.PlayerUnavailable(), HUDMessage.error_type));
                return;

            case MoneyAdditionStatus.InvalidAmount:
                monitor.Log($"Invalid GoldToAdd value ({config.GoldToAdd}). The player's balance was not changed.", LogLevel.Warn);
                Game1.addHUDMessage(new HUDMessage(I18n.InvalidAmount(), HUDMessage.error_type));
                return;

            case MoneyAdditionStatus.BalanceLimitReached:
                monitor.Log($"{Game1.player!.Name}'s balance is already at the supported limit.", LogLevel.Warn);
                Game1.addHUDMessage(new HUDMessage(I18n.BalanceLimitReached(), HUDMessage.error_type));
                return;

            case MoneyAdditionStatus.Added:
                Game1.player!.Money = operation.NewBalance!.Value;

                if (operation.AmountAdded < config.GoldToAdd)
                {
                    Game1.addHUDMessage(new HUDMessage(
                        $"{operation.AmountAdded}{I18n.Message()} {I18n.PartialAddition()}",
                        2
                    ));
                    monitor.Log($"The requested addition ({config.GoldToAdd}G) exceeded the remaining wallet capacity. Added {operation.AmountAdded}G instead.", LogLevel.Info);
                }
                else
                {
                    Game1.addHUDMessage(new HUDMessage($"{operation.AmountAdded}{I18n.Message()}", 2));
                    monitor.Log($"{Game1.player.Name} added {operation.AmountAdded}G.", LogLevel.Debug);
                }
                return;

            default:
                throw new ArgumentOutOfRangeException(nameof(operation.Status), operation.Status, "Unknown money addition result.");
        }
    }
}
