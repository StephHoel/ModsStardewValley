using StephHoel.ConfigureMachineSpeed.Config;
using Xunit;

namespace ModsStardewValley.Tests.ConfigureMachineSpeed;

public class MachineListTests
{
    [Theory]
    [InlineData("(BC)BaitMaker")]
    [InlineData("(bc)baitmaker")]
    [InlineData("(BC)BaitMakerDeluxe")]
    [InlineData("(BC)DeluxeBaitMaker")]
    public void IsMachineExcluded_WhenBaitMaker_ReturnsFalse(string machineId) => Assert.False(machineId.IsMachineExcluded());

    [Theory]
    [InlineData("(BC)264")]
    [InlineData("(BC)9")]
    [InlineData("(BC)105")]
    [InlineData("(BC)231")]
    [InlineData("(BC)Anvil")]
    [InlineData("(BC)101")]
    public void IsMachineExcluded_WhenSpecialMachine_ReturnsTrue(string machineId) => Assert.True(machineId.IsMachineExcluded());

    [Theory]
    [InlineData("(BC)154")]
    [InlineData("(bc)154")]
    [InlineData("(BC)DeluxeWormBin")]
    [InlineData("(bc)deluxewormbin")]
    public void IsMachineExcluded_WhenWormBin_ReturnsFalse(string machineId) => Assert.False(machineId.IsMachineExcluded());

    [Theory]
    [InlineData("(BC)154")]
    [InlineData("(BC)DeluxeWormBin")]
    [InlineData("(BC)BaitMaker")]
    [InlineData("(BC)BaitMakerDeluxe")]
    [InlineData("(BC)DeluxeBaitMaker")]
    public void IsOutputCollectedMachine_WhenMachine_ReturnsTrue(string machineId) => Assert.True(machineId.IsOutputCollectedMachine());

    [Theory]
    [InlineData("(BC)211")]
    [InlineData("(BC)21")]
    [InlineData(null)]
    [InlineData("unknown")]
    public void IsOutputCollectedMachine_WhenOtherMachine_ReturnsFalse(string? machineId) => Assert.False(machineId.IsOutputCollectedMachine());

    [Theory]
    [InlineData("(BC)211")]
    [InlineData("(bc)211")]
    public void IsTimerInitializedByDropIn_WhenWoodChipper_ReturnsTrue(string machineId) => Assert.True(machineId.IsTimerInitializedByDropIn());

    [Theory]
    [InlineData("(BC)BaitMaker")]
    [InlineData("(BC)154")]
    [InlineData("(BC)DeluxeWormBin")]
    [InlineData(null)]
    public void IsTimerInitializedByDropIn_WhenMachineUsesAnotherCycle_ReturnsFalse(string? machineId) => Assert.False(machineId.IsTimerInitializedByDropIn());

    [Theory]
    [InlineData("(BC)21")]
    [InlineData("(bc)21")]
    public void IsCrystalarium_WhenQualifiedIdMatches_ReturnsTrue(string machineId) => Assert.True(machineId.IsCrystalarium());

    [Theory]
    [InlineData("(BC)22")]
    [InlineData("Crystalarium")]
    [InlineData(null)]
    public void IsCrystalarium_WhenQualifiedIdDoesNotMatch_ReturnsFalse(string? machineId) => Assert.False(machineId.IsCrystalarium());

    [Theory]
    [InlineData("(BC)10")]
    [InlineData("(BC)246")]
    [InlineData("710")]
    [InlineData("(BC)Dehydrator")]
    [InlineData("(BC)MushroomLog")]
    public void IsDayUpdateMachine_RecognizesDayUpdateIds(string machineId) => Assert.True(machineId.IsDayUpdateMachine());

    [Theory]
    [InlineData("(BC)101")]
    [InlineData("(BC)254")]
    [InlineData("(BC)156")]
    public void IsIncubatorMachine_RecognizesIncubatorIds(string machineId) => Assert.True(machineId.IsIncubatorMachine());

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("unknown")]
    [InlineData("(BC)211")]
    public void IsDayUpdateMachine_ReturnsFalseForOtherIds(string? machineId) => Assert.False(machineId.IsDayUpdateMachine());

    [Fact]
    public void IsMachineExcluded_ReturnsFalseForUnknownAndNullIds()
    {
        Assert.False(((string?)null).IsMachineExcluded());
        Assert.False("unknown".IsMachineExcluded());
    }

    [Fact]
    public void IsMachineExcluded_WhenWoodChipper_ReturnsFalse() => Assert.False("(BC)211".IsMachineExcluded());
}
