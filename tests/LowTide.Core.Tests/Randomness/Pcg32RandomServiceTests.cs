using LowTide.Core.Randomness;
using Xunit;

namespace LowTide.Core.Tests.Randomness;

public sealed class Pcg32RandomServiceTests
{
    [Fact]
    public void SameSeedAndStreamProduceIdenticalSequences()
    {
        var first = new Pcg32RandomService(123456789UL, 42UL);
        var second = new Pcg32RandomService(123456789UL, 42UL);

        for (var index = 0; index < 1000; index++)
        {
            Assert.Equal(first.NextUInt32(), second.NextUInt32());
        }
    }

    [Fact]
    public void BoundedIntegersStayWithinInclusiveExclusiveRange()
    {
        var random = new Pcg32RandomService(99UL);

        for (var index = 0; index < 5000; index++)
        {
            Assert.InRange(random.NextInt32(-17, 23), -17, 22);
        }
    }

    [Fact]
    public void RejectsEmptyOrInvalidRanges()
    {
        var random = new Pcg32RandomService(5UL);

        Assert.Throws<ArgumentOutOfRangeException>(() => random.NextInt32(4, 4));
        Assert.Throws<ArgumentOutOfRangeException>(() => random.NextInt32(5, 4));
        Assert.Throws<ArgumentException>(() => random.Choose(Array.Empty<string>()));
    }

    [Fact]
    public void DoublesStayBetweenZeroInclusiveAndOneExclusive()
    {
        var random = new Pcg32RandomService(77UL);

        for (var index = 0; index < 1000; index++)
        {
            var value = random.NextDouble();
            Assert.True(value >= 0.0);
            Assert.True(value < 1.0);
        }
    }

    [Fact]
    public void ChooseReturnsAnItemFromTheSuppliedCollection()
    {
        var random = new Pcg32RandomService(123UL);
        var items = new[] { "morning", "afternoon", "evening", "late_night" };

        for (var index = 0; index < 100; index++)
        {
            Assert.Contains(random.Choose(items), items);
        }
    }
}
