namespace WorkCal.Domain.Common;

/// <summary>
/// Sinh và kiểm tra khóa chính GUID v7 (RFC 9562): 48 bit đầu là mốc thời gian Unix tính bằng mili giây,
/// nên Id sinh sau có giá trị lớn hơn Id sinh trước ở mili giây khác.
/// </summary>
public static class EntityId
{
    private const int RequiredVersion = 7;

    /// <summary>Sinh Id mới theo đồng hồ của <paramref name="timeProvider"/>.</summary>
    /// <remarks>
    /// Hai Id sinh trong cùng một mili giây không bảo đảm thứ tự vì phần sau mốc thời gian là ngẫu nhiên.
    /// Nơi cần thứ tự tuyệt đối (ví dụ outbox phía client) không được dựa vào Id.
    /// </remarks>
    public static Guid New(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        return Guid.CreateVersion7(timeProvider.GetUtcNow());
    }

    /// <summary>Ném <see cref="ArgumentException"/> nếu Id rỗng hoặc không phải GUID v7.</summary>
    public static void EnsureValid(Guid id, string? paramName = null)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Id không được rỗng.", paramName ?? nameof(id));
        }

        if (id.Version != RequiredVersion)
        {
            throw new ArgumentException($"Id phải là GUID v7, nhận được v{id.Version}.", paramName ?? nameof(id));
        }
    }
}
