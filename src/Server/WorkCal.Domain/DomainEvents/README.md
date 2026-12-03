# DomainEvents

[← WorkCal.Domain](../README.md)

## Mục đích
Lớp cơ sở cho domain event: sự kiện nghiệp vụ entity ghi nhận khi thay đổi, được phát sau khi lưu thành công.

## Nội dung chính
| File | Vai trò |
| --- | --- |
| [IDomainEvent.cs](IDomainEvent.cs) | Interface chung, có `OccurredAt` (UTC) |
| [DomainEvent.cs](DomainEvent.cs) | `abstract record` cơ sở; event cụ thể là record kế thừa |

## Quy ước và lưu ý
- Entity ghi nhận event bằng `Raise(...)` trong [`BaseEntity`](../Common/BaseEntity.cs); sau khi phát xong gọi `ClearDomainEvents()`.
- Cơ chế phát event sau `SaveChanges` làm ở task sau, tự viết, không dùng MediatR ([ADR 0007](../../../../docs/architecture/adr/0007-use-case-tu-viet.md)).
- Event là record bất biến, đặt tên thì quá khứ (`EventCreated`, `LeaveApproved`), nằm trong thư mục feature của entity phát ra nó.

## Cập nhật lần cuối
2026-12-03 – thêm IDomainEvent, DomainEvent (P0-08).
