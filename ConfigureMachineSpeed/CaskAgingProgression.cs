namespace StephHoel.ConfigureMachineSpeed;

public static class CaskAgingProgression
{
    public static bool HasReachedMaximumQuality(int quality) => quality >= 4;

    public static bool ShouldContinueAging(int quality) => !HasReachedMaximumQuality(quality);

    public static bool ShouldBeReadyForHarvest(int quality) => HasReachedMaximumQuality(quality);
}
