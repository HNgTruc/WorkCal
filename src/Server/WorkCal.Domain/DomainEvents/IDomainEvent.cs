namespace WorkCal.Domain.DomainEvents;

/// <summary>Sự kiện nghiệp vụ đã xảy ra trong Domain, được phát sau khi lưu thành công.</summary>
public interface IDomainEvent
{
    /// <summary>Thời điểm xảy ra, UTC.</summary>
    DateTime OccurredAt { get; }
}
