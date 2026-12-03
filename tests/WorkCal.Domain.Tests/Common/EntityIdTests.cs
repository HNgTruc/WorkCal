using AwesomeAssertions;
using Microsoft.Extensions.Time.Testing;
using WorkCal.Domain.Common;
using Xunit;

namespace WorkCal.Domain.Tests.Common;

public class EntityIdTests
{
    private static readonly DateTimeOffset _start = new(2026, 12, 3, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void New_LaterTimestamp_ReturnsGreaterId()
    {
        var time = new FakeTimeProvider(_start);
        var first = EntityId.New(time);
        time.Advance(TimeSpan.FromMilliseconds(1));

        var second = EntityId.New(time);

        second.CompareTo(first).Should().BePositive();
        string.CompareOrdinal(second.ToString(), first.ToString()).Should().BePositive();
    }

    [Fact]
    public void New_ManyIdsOverTime_AreSortedByCreationTime()
    {
        var time = new FakeTimeProvider(_start);
        var ids = new List<Guid>();

        for (var i = 0; i < 100; i++)
        {
            ids.Add(EntityId.New(time));
            time.Advance(TimeSpan.FromMilliseconds(1));
        }

        ids.Should().BeInAscendingOrder();
    }

    [Fact]
    public void New_Always_ReturnsVersion7()
    {
        var id = EntityId.New(new FakeTimeProvider(_start));

        id.Version.Should().Be(7);
    }

    [Fact]
    public void New_NullTimeProvider_Throws()
    {
        var act = () => EntityId.New(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void EnsureValid_EmptyId_Throws()
    {
        var act = () => EntityId.EnsureValid(Guid.Empty);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void EnsureValid_Version4Id_Throws()
    {
        var act = () => EntityId.EnsureValid(Guid.NewGuid());

        act.Should().Throw<ArgumentException>().WithMessage("*v4*");
    }

    [Fact]
    public void EnsureValid_Version7Id_DoesNotThrow()
    {
        var act = () => EntityId.EnsureValid(Guid.CreateVersion7(_start));

        act.Should().NotThrow();
    }
}
