using WorkCal.Domain.DomainEvents;

namespace WorkCal.Domain.Common;

/// <summary>
/// Lớp cơ sở cho mọi entity: khóa chính GUID v7, thời điểm tạo và danh sách domain event chờ phát.
/// </summary>
/// <remarks>
/// Setter để private: <see cref="CreatedAt"/> do interceptor ở Infrastructure gán khi lưu (qua ChangeTracker
/// của EF Core), code nghiệp vụ không tự sửa. So sánh entity giữ theo tham chiếu như mặc định của EF Core.
/// </remarks>
public abstract class BaseEntity
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>Tạo entity với Id sinh bằng <see cref="EntityId.New"/> hoặc Id client gửi lên.</summary>
    protected BaseEntity(Guid id)
    {
        EntityId.EnsureValid(id, nameof(id));
        Id = id;
    }

    /// <summary>Dành cho EF Core khi đọc từ CSDL.</summary>
    protected BaseEntity()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Thời điểm tạo, UTC.</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Domain event phát sinh từ lần thay đổi chưa lưu.</summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>Xóa danh sách event sau khi đã phát.</summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    /// <summary>Ghi nhận một domain event để phát sau khi lưu thành công.</summary>
    protected void Raise(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _domainEvents.Add(domainEvent);
    }
}
