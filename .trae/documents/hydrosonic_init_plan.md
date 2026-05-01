# HydroSonic 项目初始化与数据库设计 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的项目初始化工作，具体包括：

1. 创建项目目录结构
2. 初始化后端 ASP.NET Core 8.0 Web API 项目
3. 初始化前端 Vue 3 + TypeScript + Vite 项目
4. 创建数据库初始化脚本
5. 处理默认图片资源
6. 记录初始化日志

## 执行步骤

### 步骤 1：创建项目目录结构
- 创建 `HydroSonic/` 根目录
- 在根目录下创建 `backend/`、`frontend/`、`logs/` 三个子目录

### 步骤 2：创建后端 ASP.NET Core 8.0 Web API 项目
- 在 `backend/` 目录下创建解决方案文件 `HydroSonic.Api.sln`
- 创建 ASP.NET Core 8.0 Web API 项目 `HydroSonic.Api`
- 将项目添加到解决方案中

### 步骤 3：创建前端 Vue 3 + TypeScript + Vite 项目
- 在 `frontend/` 目录下使用 `npm create vite@latest hydrosonic-web -- --template vue-ts` 创建项目
- 进入项目目录执行 `npm install`
- 安装额外依赖：`element-plus`、`axios`、`vue-router@4`

### 步骤 4：创建数据库初始化脚本
- 在项目根目录创建 `init.sql`
- 包含数据库创建语句和所有表结构
- 插入默认管理员数据

### 步骤 5：处理默认图片
- 检查项目根目录是否存在 `Default.png`
- 如果不存在，创建 1x1 透明 PNG 文件
- 复制到 `frontend/public/` 目录

### 步骤 6：创建初始化日志
- 在 `logs/` 目录创建 `01-project-init.md`
- 记录任务描述、执行操作、报错处理和目录结构

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `HydroSonic/backend/HydroSonic.Api.sln` | 解决方案 | 后端解决方案文件 |
| `HydroSonic/backend/HydroSonic.Api/HydroSonic.Api.csproj` | 项目文件 | 后端 API 项目配置 |
| `HydroSonic/backend/HydroSonic.Api/Program.cs` | 代码 | 后端入口文件 |
| `HydroSonic/backend/HydroSonic.Api/appsettings.json` | 配置 | 应用配置文件 |
| `HydroSonic/frontend/hydrosonic-web/` | 目录 | Vue 前端项目 |
| `HydroSonic/init.sql` | SQL脚本 | 数据库初始化脚本 |
| `HydroSonic/Default.png` | 图片 | 默认封面图片 |
| `HydroSonic/logs/01-project-init.md` | 文档 | 初始化日志 |

## 注意事项

- 禁止在 `Program.cs` 中添加任何服务注册、中间件、路由映射
- 禁止修改前端项目中 `App.vue`、`main.ts`、`router/` 等文件
- 禁止添加任何 Controller、Service、Model 或其他后端代码
- 禁止安装任何未列出的依赖
- 禁止生成任何 HTML 页面或 Vue 组件