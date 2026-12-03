# mcp

[← tools](../README.md)

## Mục đích
Cấu hình MCP server `workcal-sql` để Claude Code xem dữ liệu CSDL dev ở chế độ **chỉ đọc**. Server là SQL MCP Server của Microsoft (Data API builder) chạy trong service `sql-mcp` của [`docker-compose.yml`](../../docker-compose.yml). Danh sách đầy đủ 5 MCP server: [docs/mcp/dev-servers.md](../../docs/mcp/dev-servers.md).

## Nội dung chính
| File | Vai trò |
| --- | --- |
| [dab-config.json](dab-config.json) | Cấu hình Data API builder: chỉ bật MCP (tắt REST, GraphQL), tắt các tool ghi, khai báo entity được xem |
| [init-readonly.sql](init-readonly.sql) | Service `sql-init` chạy mỗi lần `docker compose up`: tạo CSDL `WorkCal`, login `workcal_readonly` (`db_datareader`), view `mcp.TableList` |

## Cách chạy / test
```powershell
docker compose up -d                       # sql-init chạy xong thì sql-mcp mới khởi động
docker compose ps -a                       # sql-init: Exited (0); sql-mcp: Up
docker compose logs sql-init sql-mcp       # xem lỗi nếu có
```
Trong Claude Code: `/mcp` thấy `workcal-sql` đã kết nối; gọi `describe_entities` thấy entity `TableList`.

## Quy ước và lưu ý
- **Chỉ đọc, hai lớp:** login `workcal_readonly` chỉ có `db_datareader`; trong `dab-config.json` các tool `create-record`, `update-record`, `delete-record`, `execute-entity` đều tắt và quyền `anonymous` chỉ có `read`.
- **Liệt kê từng bảng**, không dùng `autoentities`. Khi bảng mới cần xem khi debug, thêm một entity vào `entities` với `"actions": ["read"]`. Không thêm bảng token (`RefreshTokens`...) và loại cột nhạy cảm như `PasswordHash` bằng `fields.exclude`.
- DAB 2.x không khởi động khi không có entity nào, nên luôn giữ entity `TableList`.
- Schema `mcp` chỉ phục vụ công cụ dev. Bảng nghiệp vụ luôn tạo bằng EF Core migration ([ef-migrations.md](../../.claude/rules/ef-migrations.md)).
- Mật khẩu `workcal_readonly` lấy từ `MSSQL_READONLY_PASSWORD` trong `.env`; đổi mật khẩu rồi `docker compose up -d` là `sql-init` cập nhật lại login.
- Từ Giai đoạn 3 bảng có `TenantId` được bảo vệ bằng RLS: kết nối không đặt `SESSION_CONTEXT` thấy 0 dòng, kể cả `workcal_readonly`. Cách xem dữ liệu khi debug lúc đó sẽ quyết định khi làm RLS.
- Phiên bản image DAB được ghim (`2.1.7`); Dependabot (`docker-compose`) nhắc nâng.

## Cập nhật lần cuối
2026-12-03 – tạo thư mục, thêm `dab-config.json`, `init-readonly.sql` (P0-07).
