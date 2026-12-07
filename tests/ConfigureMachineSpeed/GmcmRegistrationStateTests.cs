using StephHoel.ConfigureMachineSpeed.Config;
using Xunit;

namespace ModsStardewValley.Tests.ConfigureMachineSpeed;

public class GmcmRegistrationStateTests
{
    [Fact]
    public void TryRegister_WhenRegistrationFails_KeepsStateUnregistered()
    {
        var state = new GmcmRegistrationState();

        var result = state.TryRegister(() => false);

        Assert.False(result);
        Assert.False(state.IsRegistered);
    }

    [Fact]
    public void TryRegister_WhenRegistrationSucceeds_MarksStateRegistered()
    {
        var state = new GmcmRegistrationState();

        var result = state.TryRegister(() => true);

        Assert.True(result);
        Assert.True(state.IsRegistered);
    }

    [Fact]
    public void TryRegister_WhenAlreadyRegistered_DoesNotRegisterAgain()
    {
        var state = new GmcmRegistrationState();
        state.TryRegister(() => true);
        var registrationAttempted = false;

        var result = state.TryRegister(() =>
        {
            registrationAttempted = true;
            return false;
        });

        Assert.True(result);
        Assert.False(registrationAttempted);
        Assert.True(state.IsRegistered);
    }

    [Fact]
    public void Refresh_WhenNotRegistered_DoesNotAttemptRegistration()
    {
        var state = new GmcmRegistrationState();
        var registrationAttempted = false;

        var result = state.Refresh(() =>
        {
            registrationAttempted = true;
            return true;
        });

        Assert.False(result);
        Assert.False(registrationAttempted);
        Assert.False(state.IsRegistered);
    }

    [Fact]
    public void Refresh_WhenRegistered_RebuildsRegistration()
    {
        var state = new GmcmRegistrationState();
        state.TryRegister(() => true);
        var registrationAttempted = false;

        var result = state.Refresh(() =>
        {
            registrationAttempted = true;
            return true;
        });

        Assert.True(result);
        Assert.True(registrationAttempted);
        Assert.True(state.IsRegistered);
    }

    [Fact]
    public void Refresh_WhenRegistrationFails_AllowsFallbackRetry()
    {
        var state = new GmcmRegistrationState();
        state.TryRegister(() => true);

        var refreshResult = state.Refresh(() => false);
        var fallbackResult = state.TryRegister(() => true);

        Assert.False(refreshResult);
        Assert.True(fallbackResult);
        Assert.True(state.IsRegistered);
    }
}
