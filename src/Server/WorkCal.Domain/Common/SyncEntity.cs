namespace WorkCal.Domain.Common;

/// <summary>
/// Lớp cơ sở cho bảng client đồng bộ (đánh dấu <b>S</b> trong data-dictionary): thêm phiên bản dòng,
/// thời điểm sửa và xóa mềm để thiết bị khác biết mà cập nhật theo.
/// </summary>
/// <remarks>
/// <see cref="Version"/> ánh xạ cột <c>rowversion</c> do SQL Server tự tăng; <see cref="UpdatedAt"/>,
/// <see cref="IsDeleted"/>, <see cref="DeletedAt"/> do interceptor ở Infrastructure gán khi lưu.
/// </remarks>
public abstract class SyncEntity : BaseEntity, ISoftDelete
{
    protected SyncEntity(Guid id)
        : base(id)
    {
    }

    /// <summary>Dành cho EF Core khi đọc từ CSDL.</summary>
    protected SyncEntity()
    {
    }

    /// <summary>Giá trị <c>rowversion</c>, dùng làm cursor đồng bộ và kiểm tra xung đột.</summary>
    public ulong Version { get; private set; }

    /// <summary>Thời điểm sửa gần nhất, UTC.</summary>
    public DateTime UpdatedAt { get; private set; }

    public bool IsDeleted { get; private set; }

    /// <summary>Thời điểm xóa mềm, UTC; null khi chưa xóa.</summary>
    public DateTime? DeletedAt { get; private set; }
}
