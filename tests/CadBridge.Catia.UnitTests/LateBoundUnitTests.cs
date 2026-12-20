using CadBridge.Catia.Interop;
using Xunit.Abstractions;

namespace CadBridge.Catia.UnitTests;

/// <summary>
/// Tests the helper that calls a member of a COM object by its name.
/// The helper is the one place of the library that is not strongly
/// typed, so it is worth a test of its own.
/// </summary>
public class LateBoundUnitTests
{
    private readonly ITestOutputHelper _output;

    public LateBoundUnitTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void Invoke_CallsTheMemberByItsName()
    {
        var target = new FakeMember();

        object? result = LateBound.Invoke(target, "Item", 2);

        Assert.Equal("item 2", result);
        Assert.Equal(2, target.LastIndex);
    }

    [Fact]
    public void Invoke_RejectsAMissingTarget()
    {
        Assert.Throws<ArgumentNullException>(
            () => LateBound.Invoke(null!, "Item", 1));
    }

    [Fact]
    public void Invoke_RejectsAMissingMemberName()
    {
        Assert.Throws<ArgumentException>(
            () => LateBound.Invoke(new FakeMember(), "  "));
    }

    [Fact]
    public void Invoke_ReportsAnUnknownMember()
    {
        Assert.ThrowsAny<Exception>(
            () => LateBound.Invoke(new FakeMember(), "Missing", 1));
    }

    private sealed class FakeMember
    {
        internal int LastIndex { get; private set; }

        public string Item(int index)
        {
            LastIndex = index;

            return $"item {index}";
        }
    }
}
