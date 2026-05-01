# 数据库初始化问题同步修复日志 - 23-db-sync-fix.md

## 任务描述

将数据库初始化时发现的问题同步到代码中，确保 init.sql 和前端配置与实际运行环境一致。

## 执行时间
2026-04-30

## 问题背景

在手动初始化数据库时发现以下问题：
1. init.sql 中 Users 表缺少 Status 字段
2. init.sql 中缺少 SystemSettings 表定义和默认数据
3. 前端 request.ts 中 API 地址配置错误（5000 vs 5115）

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `HydroSonic/init.sql` | 编辑 | 添加 Users.Status 字段、SystemSettings 表 |
| `HydroSonic/frontend/hydrosonic-web/src/api/request.ts` | 编辑 | 更新 API 地址 |
| `HydroSonic/logs/23-db-sync-fix.md` | 新建 | 日志文件 |

## 修改详情

### 1. HydroSonic/init.sql

#### 1.1 Users 表添加 Status 字段

**修改前**：
```sql
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) DEFAULT 'User',
    Balance DECIMAL(10,2) DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT GETDATE()
);
```

**修改后**：
```sql
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) DEFAULT 'User',
    Balance DECIMAL(10,2) DEFAULT 0,
    Status NVARCHAR(20) DEFAULT 'Active',
    CreatedAt DATETIME2 DEFAULT GETDATE()
);
```

#### 1.2 Users INSERT 语句添加 Status 字段

**修改前**：
```sql
INSERT INTO Users (Username, PasswordHash, Role)
VALUES ('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Admin');
```

**修改后**：
```sql
INSERT INTO Users (Username, PasswordHash, Role, Status)
VALUES ('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Admin', 'Active');
```

#### 1.3 新增 SystemSettings 表和默认数据

在文件末尾添加：
```sql
CREATE TABLE SystemSettings (
    Id INT PRIMARY KEY IDENTITY,
    [Key] NVARCHAR(100) NOT NULL UNIQUE,
    [Value] NVARCHAR(MAX) NOT NULL
);
GO

INSERT INTO SystemSettings ([Key], [Value]) VALUES
('平台名称', '声域友'),
('平台简介', '线上点歌系统'),
('客服电话', '400-123-4567'),
('客服邮箱', 'support@hydrosonic.com'),
('每人最大点歌数', '10'),
('是否允许重复点歌', 'false'),
('队列最大长度', '100'),
('默认房间ID', '1'),
('操作日志保留期限', '90'),
('敏感操作二次验证', 'false');
```

### 2. HydroSonic/frontend/hydrosonic-web/src/api/request.ts

**修改前**：
```typescript
const request = axios.create({
  baseURL: 'http://localhost:5000/api'
})
```

**修改后**：
```typescript
const request = axios.create({
  baseURL: 'http://localhost:5115/api'
})
```

## 完成状态

✅ 所有修改已完成

### 修改清单

| 修改项 | 状态 |
|--------|------|
| init.sql Users 表添加 Status 字段 | ✅ |
| init.sql Users INSERT 添加 Status | ✅ |
| init.sql 添加 SystemSettings 表 | ✅ |
| init.sql 添加 10 条默认设置 | ✅ |
| request.ts API 地址修正 | ✅ |
| 生成日志文件 | ✅ |
