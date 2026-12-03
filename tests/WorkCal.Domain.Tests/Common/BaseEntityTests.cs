using AwesomeAssertions;
using WorkCal.Domain.Common;
using WorkCal.Domain.DomainEvents;
using Xunit;

namespace WorkCal.Domain.Tests.Common;

public class BaseEntityTests
{
    private static readonly DateTimeOffset _start = new(2026, 12, 3, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Constructor_ValidId_SetsId()
    {
        var id = Guid.CreateVersion7(_start);

        var entity = new SampleEntity(id);

        entity.Id.Should().Be(id);
    }

    [Fact]
    public void Constructor_EmptyId_Throws()
    {
        var act = () => new SampleEntity(Guid.Empty);

        act.Should().Throw<ArgumentException>().WithParameterName("id");
    }

    [Fact]
    public void Constructor_NonVersion7Id_Throws()
    {
        var act = () => new SampleEntity(Guid.NewGuid());

        act.Should().Throw<ArgumentException>().WithParameterName("id");
    }

    [Fact]
    public void Raise_DomainEvent_AddsToDomainEvents()
    {
        var entity = new SampleEntity(Guid.CreateVersion7(_start));
        var domainEvent = new SampleHappened(_start.UtcDateTime);

        entity.DoSomething(domainEvent);

        entity.DomainEvents.Should().ContainSingle().Which.Should().Be(domainEvent);
    }

    [Fact]
    public void ClearDomainEvents_AfterRaise_EmptiesDomainEvents()
    {
        var entity = new SampleEntity(Guid.CreateVersion7(_start));
        entity.DoSomething(new SampleHappened(_start.UtcDateTime));

        entity.ClearDomainEvents();

        entity.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void SyncEntity_NewInstance_IsNotDeleted()
    {
        var entity = new SampleSyncEntity(Guid.CreateVersion7(_start));

        entity.IsDeleted.Should().BeFalse();
        entity.DeletedAt.Should().BeNull();
    }

    private sealed class SampleEntity(Guid id) : BaseEntity(id)
    {
        public void DoSomething(IDomainEvent domainEvent)
        {
            Raise(domainEvent);
        }
    }

    private sealed class SampleSyncEntity(Guid id) : SyncEntity(id);

    private sealed record SampleHappened(DateTime OccurredAt) : DomainEvent(OccurredAt);
}
