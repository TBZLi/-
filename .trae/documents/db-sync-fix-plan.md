# 数据库初始化问题同步修复计划

## 一、项目研究结论

1. **init.sql 问题**：
   - Users 表缺少 Status 字段
   - 缺少 SystemSettings 表定义和默认数据
   - Users INSERT 语句未包含 Status 字段

2. **前端 API 地址问题**：
   - request.ts 中 baseURL 为 `http://localhost:5000/api`
   - 后端实际运行在 `http://localhost:5115`

## 二、修改文件清单

### 1. 修改 init.sql
- **文件路径**：`HydroSonic/init.sql`
- **修改内容**：
  1. Users 表添加 Status 字段（第12行 Balance 后）
  2. Users INSERT 语句添加 Status 字段
  3. 文件末尾添加 SystemSettings 表创建语句
  4. 添加 10 条默认设置数据

### 2. 修改 request.ts
- **文件路径**：`HydroSonic/frontend/hydrosonic-web/src/api/request.ts`
- **修改内容**：baseURL 从 `http://localhost:5000/api` 改为 `http://localhost:5115/api`

### 3. 生成日志
- **文件路径**：`HydroSonic/logs/23-db-sync-fix.md`
- **内容**：记录本次修改的所有内容

## 三、执行步骤

### Step 1: 修改 init.sql
1. 在 Users 表 Balance 字段后添加：`Status NVARCHAR(20) DEFAULT 'Active',`
2. 修改 Users INSERT 语句为：`INSERT INTO Users (Username, PasswordHash, Role, Status)`
3. VALUES 改为：`('admin', '...hash...', 'Admin', 'Active');`
4. 在文件末尾 GO 之前添加 SystemSettings 表创建和默认数据

### Step 2: 修改 request.ts
1. 将 baseURL 从 `http://localhost:5000/api` 改为 `http://localhost:5115/api`

### Step 3: 生成日志
1. 创建 logs/23-db-sync-fix.md
2. 记录修改内容、原因和结果

## 四、修改详情

### init.sql 修改

**Users 表新结构**：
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

**Users INSERT 新语句**：
```sql
INSERT INTO Users (Username, PasswordHash, Role, Status)
VALUES ('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Admin', 'Active');
```

**新增 SystemSettings 表**：
```sql
CREATE TABLE SystemSettings (
    Id INT PRIMARY KEY IDENTITY,
    [Key] NVARCHAR(100) NOT NULL UNIQUE,
    [Value] NVARCHAR(MAX) NOT NULL
);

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

### request.ts 修改

**修改前**：
```typescript
baseURL: 'http://localhost:5000/api'
```

**修改后**：
```typescript
baseURL: 'http://localhost:5115/api'
```
