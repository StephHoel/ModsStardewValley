namespace StephHoel.ConfigureMachineSpeed.Config;

public sealed class GmcmRegistrationState
{
    public bool IsRegistered { get; private set; }

    public bool TryRegister(Func<bool> register)
    {
        if (IsRegistered)
            return true;

        IsRegistered = register();
        return IsRegistered;
    }

    public bool Refresh(Func<bool> register)
    {
        if (!IsRegistered)
            return false;

        IsRegistered = register();
        return IsRegistered;
    }
}
