-- Chuẩn bị CSDL dev cho MCP server workcal-sql. Service sql-init trong docker-compose.yml
-- chạy file này mỗi lần `docker compose up`; chạy lại nhiều lần không lỗi.
--   1. Tạo CSDL WorkCal nếu chưa có (EF Core migration ở P0-09 dùng tiếp CSDL này).
--   2. Tạo hoặc đổi mật khẩu login workcal_readonly, chỉ có quyền db_datareader.
--   3. Tạo view mcp.TableList: DAB cần ít nhất một entity mới khởi động được.
-- Biến $(READONLY_PASSWORD) lấy từ biến môi trường cùng tên của container.
-- Schema mcp chỉ phục vụ công cụ dev; bảng nghiệp vụ luôn tạo bằng migration.

:on error exit
SET NOCOUNT ON;

IF DB_ID(N'WorkCal') IS NULL
    CREATE DATABASE WorkCal;
GO

IF SUSER_ID(N'workcal_readonly') IS NULL
    CREATE LOGIN workcal_readonly WITH PASSWORD = N'$(READONLY_PASSWORD)', CHECK_POLICY = ON;
ELSE
    ALTER LOGIN workcal_readonly WITH PASSWORD = N'$(READONLY_PASSWORD)';
GO

USE WorkCal;
GO

IF USER_ID(N'workcal_readonly') IS NULL
    CREATE USER workcal_readonly FOR LOGIN workcal_readonly;
GO

ALTER ROLE db_datareader ADD MEMBER workcal_readonly;
GO

IF SCHEMA_ID(N'mcp') IS NULL
    EXEC (N'CREATE SCHEMA mcp AUTHORIZATION dbo;');
GO

CREATE OR ALTER VIEW mcp.TableList
AS
SELECT s.name   AS SchemaName,
       t.name   AS TableName,
       t.create_date AS CreatedUtc,
       t.modify_date AS ModifiedUtc
FROM sys.tables AS t
JOIN sys.schemas AS s ON s.schema_id = t.schema_id
WHERE t.is_ms_shipped = 0;
GO

PRINT N'init-readonly.sql: xong.';
