using StephHoel.ConfigureMachineSpeed.Config;
using Xunit;

namespace ModsStardewValley.Tests.ConfigureMachineSpeed;

public class MachineListTests
{
    [Theory]
    [InlineData("(BC)BaitMaker")]
    [InlineData("(bc)baitmaker")]
    public void IsMachineExcluded_WhenBaitMaker_ReturnsFalse(string machineId)
    {
        Assert.False(machineId.IsMachineExcluded());
    }

    [Theory]
    [InlineData("(BC)264")]
    [InlineData("(BC)9")]
    [InlineData("(BC)105")]
    [InlineData("(BC)101")]
    [InlineData("(BC)154")]
    public void IsMachineExcluded_WhenSpecialMachine_ReturnsTrue(string machineId)
    {
        Assert.True(machineId.IsMachineExcluded());
    }
}
