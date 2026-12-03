namespace WorkCal.Domain.Common;

/// <summary>
/// Entity xóa mềm: xóa là đặt <see cref="IsDeleted"/> và <see cref="DeletedAt"/>; job dọn dẹp xóa hẳn sau 30 ngày.
/// </summary>
public interface ISoftDelete
{
    bool IsDeleted { get; }

    /// <summary>Thời điểm xóa mềm, UTC; null khi chưa xóa.</summary>
    DateTime? DeletedAt { get; }
}
