namespace WorkCal.Domain.Common;

/// <summary>
/// Entity thuộc về một tenant. Mọi entity nghiệp vụ phải implement, trừ các bảng "(nền tảng)" trong data-dictionary.
/// </summary>
/// <remarks>
/// Chỉ có getter: <c>TenantInterceptor</c> ở Infrastructure gán <see cref="TenantId"/> từ <c>ITenantContext</c>
/// khi thêm mới; handler không tự gán và không nhận TenantId từ request.
/// </remarks>
public interface ITenantEntity
{
    Guid TenantId { get; }
}
