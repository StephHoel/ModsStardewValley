namespace StephHoel.ConfigureMachineSpeed.Config;

public static class MachineList
{
    private static readonly Dictionary<string, string> ExcludedMachines = new()
    {
        { "(BC)264", "Heavy Tapper"},
        { "(BC)9", "Lightning Rod"},
        { "(BC)231", "Solar Panel"}, // TODO reavaliar
        { "(BC)105", "Tapper"},
        { "(BC)Anvil", "Anvil"},
    };

    private static readonly Dictionary<string, string> DayUpdateMachines = new()
    {
        {"(BC)10","Bee House"},
        // {"(BC)163","Cask"},
        {"(BC)246","Coffee Maker"},
        {"710", "Crab Pot"},
        {"(BC)Dehydrator","Dehydrator"},
        {"(BC)DeluxeWormBin","Deluxe Worm Bin"},
        {"(BC)MushroomLog","Mushroom Log"},
        {"(BC)154","Worm Bin"},
    };

    private static readonly Dictionary<string, string> IncubatorMachine = new()
    {
        { "(BC)101", "Incubator" },
        { "(BC)254", "Ostrich Incubator" },
        { "(BC)156", "Slime Incubator" },
    };

    public static bool IsMachineExcluded(this string? machineId)
    {
        var isExcluded = ExcludedMachines.Any(m => m.Key.Equals(machineId, StringComparison.InvariantCultureIgnoreCase));

        // Worm Bins and bait makers start their next cycle when their output is collected.
        // They need the normal timing configuration despite their special update flow.
        return isExcluded
            || (IsDayUpdateMachine(machineId) && !IsOutputCollectedMachine(machineId))
            || IsIncubatorMachine(machineId);
    }

    public static bool IsTimerInitializedByDropIn(this string? machineId)
        => machineId is not null
            && machineId.Equals("(BC)211", StringComparison.OrdinalIgnoreCase);

    public static bool IsCrystalarium(this string? machineId)
        => machineId is not null
            && machineId.Equals("(BC)21", StringComparison.OrdinalIgnoreCase);

    public static bool IsOutputCollectedMachine(this string? machineId)
        => machineId is not null && (
            machineId.Equals("(BC)154", StringComparison.OrdinalIgnoreCase)
            || machineId.Equals("(BC)DeluxeWormBin", StringComparison.OrdinalIgnoreCase)
            || machineId.Equals("(BC)BaitMaker", StringComparison.OrdinalIgnoreCase)
            || machineId.Equals("(BC)BaitMakerDeluxe", StringComparison.OrdinalIgnoreCase)
            || machineId.Equals("(BC)DeluxeBaitMaker", StringComparison.OrdinalIgnoreCase));

    public static bool IsDayUpdateMachine(this string? machineId)
        => DayUpdateMachines.Any(m => m.Key.Equals(machineId, StringComparison.InvariantCultureIgnoreCase));

    public static bool IsIncubatorMachine(this string? machineId)
        => IncubatorMachine.Any(m => m.Key.Equals(machineId, StringComparison.InvariantCultureIgnoreCase));
}
