# tools

[← README gốc](../README.md)

## Mục đích
Cấu hình cho các công cụ phát triển chạy ngoài solution .NET (container, MCP server dùng lúc code). Không chứa code của sản phẩm.

## Nội dung chính
| Thư mục | Vai trò |
| --- | --- |
| [mcp/](mcp/README.md) | Cấu hình SQL MCP Server (`workcal-sql`) và script tạo tài khoản chỉ đọc |

## Quy ước và lưu ý
- Chỉ dùng cho môi trường dev; không trỏ công cụ nào ở đây vào CSDL production.
- Không ghi bí mật vào file; lấy từ biến môi trường hoặc `.env`.

## Cập nhật lần cuối
2026-12-03 – tạo thư mục, thêm `mcp/` (P0-07).
