# Common

[← WorkCal.Domain.Tests](../README.md)

## Mục đích
Unit test cho kiểu nền tảng trong [`WorkCal.Domain/Common`](../../../src/Server/WorkCal.Domain/Common/README.md): sinh và kiểm tra Id GUID v7, `BaseEntity`, `SyncEntity`, danh sách domain event.

## Nội dung chính
| File | Vai trò |
| --- | --- |
| [EntityIdTests.cs](EntityIdTests.cs) | Id sinh sau lớn hơn Id sinh trước (mục **Xong khi** của P0-08), luôn là v7, chặn Id rỗng hoặc không phải v7 |
| [BaseEntityTests.cs](BaseEntityTests.cs) | Constructor kiểm tra Id, `Raise`/`ClearDomainEvents`, trạng thái mặc định của `SyncEntity` |

## Cách chạy / test
```powershell
dotnet test tests/WorkCal.Domain.Tests
```

## Quy ước và lưu ý
- Thời gian giả lập bằng `FakeTimeProvider`, không dùng đồng hồ thật hay `Thread.Sleep`.
- Entity và event mẫu để kiểm tra lớp cơ sở khai báo `private` ngay trong file test, không đặt trong Domain.

## Cập nhật lần cuối
2026-12-03 – thêm test cho EntityId, BaseEntity, SyncEntity (P0-08).
