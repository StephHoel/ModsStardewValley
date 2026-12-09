using StephHoel.AddMoney;
using Xunit;

namespace ModsStardewValley.Tests.AddMoney;

public sealed class MoneyAdditionEventProcessorEdgeCaseTests
{
    [Fact]
    public void Process_ThrowsWhenBalanceProviderIsNullAndEventIsEligible()
    {
        Assert.Throws<ArgumentNullException>(() =>
            MoneyAdditionEventProcessor.Process(
                isWorldReady: true,
                isConfiguredButton: true,
                isTextInputActive: false,
                isMenuOpen: false,
                requestedAmount: 100,
                getCurrentBalance: null!));
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public void Process_DoesNotRequireBalanceProviderWhenEventIsRejected(
        bool isWorldReady,
        bool isConfiguredButton)
    {
        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady,
            isConfiguredButton,
            isTextInputActive: false,
            isMenuOpen: false,
            requestedAmount: 100,
            getCurrentBalance: null!);

        Assert.False(result.ShouldHandle);
        Assert.Null(result.Operation);
    }

    [Fact]
    public void Process_InvokesBalanceProviderOnlyOnce()
    {
        var calls = 0;

        var result = MoneyAdditionEventProcessor.Process(
            isWorldReady: true,
            isConfiguredButton: true,
            isTextInputActive: false,
            isMenuOpen: false,
            requestedAmount: 25,
            getCurrentBalance: () =>
            {
                calls++;
                return 75;
            });

        Assert.True(result.ShouldHandle);
        Assert.Equal(1, calls);
        Assert.Equal(100, result.Operation!.Value.NewBalance);
    }
}

public sealed class ConfigLoaderEdgeCaseTests
{
    [Fact]
    public void Load_ReportsOriginalExceptionAndPersistsDefaultsWhenReaderThrows()
    {
        var expectedException = new InvalidOperationException("configuration unavailable");
        var defaults = new TestConfig { Value = 42 };
        Exception? reportedException = null;
        TestConfig? persistedConfig = null;
        var defaultFactoryCalls = 0;

        var result = ConfigLoader.Load(
            readConfig: () => throw expectedException,
            createDefault: () =>
            {
                defaultFactoryCalls++;
                return defaults;
            },
            writeConfig: config => persistedConfig = config,
            onReadError: exception => reportedException = exception);

        Assert.Same(defaults, result);
        Assert.Same(expectedException, reportedException);
        Assert.Same(defaults, persistedConfig);
        Assert.Equal(1, defaultFactoryCalls);
    }

    [Fact]
    public void Load_PropagatesDefaultFactoryFailureAfterReportingReadFailure()
    {
        var readException = new IOException("read failed");
        var factoryException = new InvalidOperationException("defaults unavailable");
        Exception? reportedException = null;
        var writes = 0;

        var thrown = Assert.Throws<InvalidOperationException>(() =>
            ConfigLoader.Load<TestConfig>(
                readConfig: () => throw readException,
                createDefault: () => throw factoryException,
                writeConfig: _ => writes++,
                onReadError: exception => reportedException = exception));

        Assert.Same(factoryException, thrown);
        Assert.Same(readException, reportedException);
        Assert.Equal(0, writes);
    }

    private sealed class TestConfig
    {
        public int Value { get; set; }
    }
}
