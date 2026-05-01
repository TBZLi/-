# 项目初始化日志 - 01-project-init.md

## 任务描述

完成"声域友"点歌系统的第1步：项目初始化与数据库设计。具体包括：

1. 创建项目根目录 `HydroSonic/`，包含 `backend/`、`frontend/`、`logs/` 三个文件夹
2. 在 `backend/` 内创建 ASP.NET Core 8.0 空 Web 项目 `HydroSonic.Api`
3. 在 `frontend/` 内创建 Vue 3 + TypeScript + Vite 项目 `hydrosonic-web`
4. 创建数据库初始化脚本 `init.sql`
5. 创建并复制 Default.png 文件
6. 记录初始化日志

## 执行操作

### 1. 创建目录结构

```
mkdir "e:/KTV/song_system/HydroSonic/backend", "e:/KTV/song_system/HydroSonic/frontend", "e:/KTV/song_system/HydroSonic/logs"
```

### 2. 创建后端 ASP.NET Core 8.0 Web API 项目

```
cd "e:/KTV/song_system/HydroSonic/backend"
dotnet new sln -n HydroSonic.Api
dotnet new webapi -n HydroSonic.Api --no-https
dotnet sln add HydroSonic.Api/HydroSonic.Api.csproj
```

### 3. 创建前端 Vue 3 + TypeScript + Vite 项目

```
cd "e:/KTV/song_system/HydroSonic/frontend"
npm create vite@6.5.0 . -- --template vue-ts
mkdir hydrosonic-web
Get-ChildItem -Path "e:/KTV/song_system/HydroSonic/frontend" -Exclude "hydrosonic-web" | Move-Item -Destination "e:/KTV/song_system/HydroSonic/frontend/hydrosonic-web" -Force
cd "e:/KTV/song_system/HydroSonic/frontend/hydrosonic-web"
npm install
npm install element-plus axios vue-router@4
```

### 4. 创建数据库初始化脚本

- 创建 `e:/KTV/song_system/HydroSonic/init.sql`
- 包含数据库创建语句和6张表结构
- 插入默认管理员数据

### 5. 创建并复制 Default.png

```
$pngBytes = [byte[]]@(0x89,0x50,0x4E,0x47,0x0D,0x0A,0x1A,0x0A,0x00,0x00,0x00,0x0D,0x49,0x48,0x44,0x52,0x00,0x00,0x00,0x01,0x00,0x00,0x00,0x01,0x08,0x06,0x00,0x00,0x00,0x1F,0x15,0xC4,0x89,0x00,0x00,0x00,0x0A,0x49,0x44,0x41,0x54,0x78,0x9C,0x62,0x00,0x01,0x00,0x00,0x05,0x00,0x01,0x0D,0x0A,0x2D,0xB4,0x00,0x00,0x00,0x00,0x49,0x45,0x4E,0x44,0xAE,0x42,0x60,0x82)
[System.IO.File]::WriteAllBytes("e:/KTV/song_system/HydroSonic/Default.png", $pngBytes)
Copy-Item "e:/KTV/song_system/HydroSonic/Default.png" "e:/KTV/song_system/HydroSonic/frontend/hydrosonic-web/public/"
```

## 报错处理

### 问题1：mkdir 命令参数格式错误

- **错误信息**：找不到接受实际参数的位置形式参数
- **解决方案**：使用 PowerShell 语法，用逗号分隔多个路径
  ```
  mkdir "path1", "path2", "path3"
  ```

### 问题2：&& 不是有效语句分隔符

- **错误信息**：标记"&&"不是此版本中的有效语句分隔符
- **解决方案**：使用分号";"代替"&&"
  ```
  cd "path"; command
  ```

### 问题3：目录移动失败

- **错误信息**：无法移动项，因为目录正在使用中
- **解决方案**：先创建目标目录，然后移动文件
  ```
  mkdir hydrosonic-web
  Get-ChildItem -Path "." -Exclude "hydrosonic-web" | Move-Item -Destination "hydrosonic-web" -Force
  ```

## 项目目录结构

```
HydroSonic/
├── backend/
│   ├── HydroSonic.Api.sln
│   └── HydroSonic.Api/
│       ├── Properties/
│       │   └── launchSettings.json
│       ├── obj/
│       ├── HydroSonic.Api.csproj
│       ├── HydroSonic.Api.http
│       ├── Program.cs
│       ├── appsettings.Development.json
│       └── appsettings.json
├── frontend/
│   └── hydrosonic-web/
│       ├── .vscode/
│       │   └── extensions.json
│       ├── node_modules/
│       ├── public/
│       │   ├── vite.svg
│       │   └── Default.png
│       ├── src/
│       │   ├── assets/
│       │   │   └── vue.svg
│       │   ├── components/
│       │   │   └── HelloWorld.vue
│       │   ├── App.vue
│       │   ├── main.ts
│       │   ├── style.css
│       │   └── vite-env.d.ts
│       ├── .gitignore
│       ├── README.md
│       ├── index.html
│       ├── package.json
│       ├── tsconfig.app.json
│       ├── tsconfig.json
│       ├── tsconfig.node.json
│       └── vite.config.ts
├── logs/
│   └── 01-project-init.md
├── init.sql
└── Default.png
```

## 完成状态

所有任务已完成，项目结构已按照要求创建。
