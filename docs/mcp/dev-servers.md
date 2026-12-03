<a id="top"></a>

# MCP server lúc phát triển

[← mcp](README.md) · [Mục lục tài liệu](../README.md)

Năm MCP server khai báo trong [`.mcp.json`](../../.mcp.json) ở gốc repo, dùng chung cho mọi người làm dự án. Token lấy từ biến môi trường, không ghi vào file.

## Mục lục

- [Danh sách server](#danh-sach)
- [File .mcp.json](#file)
- [Cài đặt](#cai-dat)
- [Kiểm tra](#kiem-tra)
- [Quy tắc dùng](#quy-tac)

<a id="danh-sach"></a>
## Danh sách server

| Server | Dùng để | Phiên bản | Yêu cầu |
| --- | --- | --- | --- |
| `microsoft-learn` | Tra tài liệu chính thức .NET, EF Core, Blazor, MAUI, Azure | Dịch vụ của Microsoft | Không cần xác thực |
| `nuget` | Tra phiên bản, tìm package có lỗ hổng | `NuGet.Mcp.Server` 1.4.23 | .NET 10 SDK (lệnh `dnx`) |
| `github` | Đọc issue, PR, kết quả CI (**chỉ đọc**) | Dịch vụ của GitHub, URL `/readonly` | Biến `GITHUB_PAT` |
| `playwright` | Mở web quản trị, kiểm tra giao diện | `@playwright/mcp` 0.0.86 | Node.js LTS |
| `workcal-sql` | Xem dữ liệu CSDL dev (**chỉ đọc**) | Data API builder 2.1.7 | Docker, service `sql-mcp` |

Phiên bản được ghim để mọi máy chạy giống nhau. Nâng phiên bản: sửa `.mcp.json` hoặc [`docker-compose.yml`](../../docker-compose.yml) rồi cập nhật bảng này; image Data API builder được Dependabot nhắc mỗi tuần.

<a id="file"></a>
## File .mcp.json

```json
{
  "mcpServers": {
    "microsoft-learn": { "type": "http", "url": "https://learn.microsoft.com/api/mcp" },
    "nuget": { "type": "stdio", "command": "cmd", "args": ["/c", "dnx", "NuGet.Mcp.Server@1.4.23", "--yes"] },
    "github": {
      "type": "http",
      "url": "https://api.githubcopilot.com/mcp/readonly",
      "headers": { "Authorization": "Bearer ${GITHUB_PAT}" }
    },
    "playwright": {
      "type": "stdio",
      "command": "cmd",
      "args": ["/c", "npx", "-y", "@playwright/mcp@0.0.86", "--output-dir", "%TEMP%\\workcal-playwright-mcp"]
    },
    "workcal-sql": { "type": "http", "url": "http://127.0.0.1:5100/mcp" }
  }
}
```

- `nuget` và `playwright` chạy qua `cmd /c` vì trên Windows `dnx` và `npx` là file `.cmd`, Claude Code không gọi thẳng được. Trên macOS/Linux bỏ `cmd /c` (đặt `command` là `dnx` hoặc `npx`) trong cấu hình cục bộ, không sửa file chung.
- `playwright` ghi ảnh chụp, snapshot và log vào `%TEMP%\workcal-playwright-mcp` (`cmd` tự thay `%TEMP%`), không ghi vào repo. Nếu để mặc định, nó tạo `.playwright-mcp/` ở gốc repo và `check-readme` báo lỗi.
- `github` dùng URL `/readonly` nên chỉ có tool đọc; Claude không tạo issue, PR hay comment được. Tạo PR vẫn do chủ dự án chạy `gh` ([quy tắc 4](../../.claude/rules/working-agreement.md)).
- `workcal-sql` dùng `127.0.0.1` thay cho `localhost` vì cổng chỉ mở cho IPv4 (xem [getting-started.md](../guides/getting-started.md)).

<a id="cai-dat"></a>
## Cài đặt

1. Cài .NET 10 SDK, Node.js LTS, Docker Desktop.
2. Tạo GitHub fine-grained token chỉ cho repo WorkCal, quyền **read-only**: Contents, Issues, Pull requests, Actions, Metadata. Đặt biến môi trường người dùng `GITHUB_PAT` rồi mở lại terminal:
   ```powershell
   [Environment]::SetEnvironmentVariable("GITHUB_PAT", "<token>", "User")
   ```
3. Thêm `MSSQL_READONLY_PASSWORD` vào `.env` (xem [`.env.example`](../../.env.example)), rồi `docker compose up -d`:
   - `sql-init` chạy [`tools/mcp/init-readonly.sql`](../../tools/mcp/init-readonly.sql): tạo CSDL `WorkCal`, login `workcal_readonly` chỉ có `db_datareader`, view `mcp.TableList`; chạy xong thì thoát.
   - `sql-mcp` chạy Data API builder với [`tools/mcp/dab-config.json`](../../tools/mcp/dab-config.json), mở `http://127.0.0.1:5100/mcp`.
4. Mở Claude Code ở gốc repo. Lần đầu Claude Code hỏi có dùng các server trong `.mcp.json` không: chọn đồng ý.

Chi tiết cấu hình `workcal-sql` (thêm bảng, loại cột nhạy cảm): [tools/mcp/README.md](../../tools/mcp/README.md).

<a id="kiem-tra"></a>
## Kiểm tra

1. Trong Claude Code chạy `/mcp`: cả 5 server báo đã kết nối.
2. Gọi thử mỗi server một lần, ví dụ:
   - `microsoft-learn`: tìm tài liệu `DbContext`.
   - `nuget`: hỏi phiên bản mới nhất của `Microsoft.EntityFrameworkCore`.
   - `github`: liệt kê issue đang mở của repo.
   - `playwright`: mở `https://learn.microsoft.com` và chụp màn hình.
   - `workcal-sql`: `describe_entities` thấy `TableList`, chỉ có tool đọc.

Lỗi thường gặp: [troubleshooting.md](../guides/troubleshooting.md).

<a id="quy-tac"></a>
## Quy tắc dùng

Chi tiết trong [`.claude/rules/mcp-usage.md`](../../.claude/rules/mcp-usage.md). Tóm tắt:

- Hỏi API .NET, EF Core, MAUI → `microsoft-learn` trước khi đoán.
- Thêm hoặc nâng package → `nuget` để kiểm tra lỗ hổng và tương thích.
- `github` và `workcal-sql` **chỉ đọc**; `workcal-sql` chỉ nối CSDL dev, đổi schema luôn qua migration.
- Không dán token vào chat hay file; không cho MCP truy cập CSDL production.

[↑ Về đầu trang](#top)
