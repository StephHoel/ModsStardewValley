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
    public void IsMachineExcluded_WhenBaitMaker_ReturnsFalse(string machineId)
    {
        Assert.False(machineId.IsMachineExcluded());
    }

    [Theory]
    [InlineData("(BC)264")]
    [InlineData("(BC)9")]
    [InlineData("(BC)105")]
    [InlineData("(BC)101")]
    public void IsMachineExcluded_WhenSpecialMachine_ReturnsTrue(string machineId)
    {
        Assert.True(machineId.IsMachineExcluded());
    }

    [Theory]
    [InlineData("(BC)154")]
    [InlineData("(bc)154")]
    [InlineData("(BC)DeluxeWormBin")]
    [InlineData("(bc)deluxewormbin")]
    public void IsMachineExcluded_WhenWormBin_ReturnsFalse(string machineId)
    {
        Assert.False(machineId.IsMachineExcluded());
    }

    [Theory]
    [InlineData("(BC)154")]
    [InlineData("(BC)DeluxeWormBin")]
    [InlineData("(BC)BaitMaker")]
    [InlineData("(BC)BaitMakerDeluxe")]
    [InlineData("(BC)DeluxeBaitMaker")]
    public void IsOutputCollectedMachine_WhenMachine_ReturnsTrue(string machineId)
    {
        Assert.True(machineId.IsOutputCollectedMachine());
    }

    [Theory]
    [InlineData("(BC)211")]
    [InlineData("(BC)21")]
    public void IsOutputCollectedMachine_WhenOtherMachine_ReturnsFalse(string machineId)
    {
        Assert.False(machineId.IsOutputCollectedMachine());
    }

    [Fact]
    public void IsMachineExcluded_WhenWoodChipper_ReturnsFalse()
    {
        Assert.False("(BC)211".IsMachineExcluded());
    }
}
