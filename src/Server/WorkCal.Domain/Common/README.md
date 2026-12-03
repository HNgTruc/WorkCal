# Common

[← WorkCal.Domain](../README.md)

## Mục đích
Kiểu nền tảng mọi entity dùng chung: khóa chính GUID v7, lớp cơ sở cho bảng thường và bảng đồng bộ, đánh dấu tenant và xóa mềm.

## Nội dung chính
| File | Vai trò |
| --- | --- |
| [EntityId.cs](EntityId.cs) | `New(TimeProvider)` sinh GUID v7; `EnsureValid` chặn Id rỗng hoặc không phải v7 |
| [BaseEntity.cs](BaseEntity.cs) | Lớp cơ sở mọi bảng: `Id`, `CreatedAt`, danh sách domain event (`Raise`, `ClearDomainEvents`) |
| [SyncEntity.cs](SyncEntity.cs) | Lớp cơ sở bảng đồng bộ (**S**): thêm `Version` (`ulong` ↔ `rowversion`), `UpdatedAt`, `IsDeleted`, `DeletedAt` |
| [ITenantEntity.cs](ITenantEntity.cs) | Entity thuộc một tenant (`TenantId`) |
| [ISoftDelete.cs](ISoftDelete.cs) | Entity xóa mềm (`IsDeleted`, `DeletedAt`); `SyncEntity` đã implement |

## Cách chạy / test
```powershell
dotnet test tests/WorkCal.Domain.Tests
```
Test: [tests/WorkCal.Domain.Tests/Common](../../../../tests/WorkCal.Domain.Tests/Common/README.md).

## Quy ước và lưu ý
- Entity mới kế thừa `BaseEntity`, hoặc `SyncEntity` nếu bảng có đánh dấu **S** trong [data-dictionary.md](../../../../docs/database/data-dictionary.md#quy-uoc); entity nghiệp vụ implement thêm `ITenantEntity`.
- Id truyền vào constructor: sinh bằng `EntityId.New(timeProvider)` hoặc lấy Id client gửi lên (client offline tự sinh). Id rỗng hoặc không phải v7 bị từ chối.
- Hai Id sinh trong cùng một mili giây không bảo đảm thứ tự; nơi cần thứ tự tuyệt đối (outbox phía client) không dựa vào Id.
- Setter đều `private`. `CreatedAt`, `UpdatedAt`, `DeletedAt`, `IsDeleted` do interceptor ở Infrastructure gán khi lưu bằng `TimeProvider`; `TenantId` do `TenantInterceptor` gán. Thời gian luôn là `DateTime` UTC.
- So sánh entity giữ theo tham chiếu (mặc định của EF Core), không override `Equals` theo `Id`.

## Cập nhật lần cuối
2026-12-03 – thêm EntityId, BaseEntity, SyncEntity, ITenantEntity, ISoftDelete (P0-08).
