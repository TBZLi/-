# HydroSonic 前端样式对齐 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第10步：前端样式对齐。具体包括：

1. 分析 web端/ 文件夹中的 HTML 原型，提取设计规则
2. 创建全局样式文件覆盖 Element Plus 默认样式
3. 修改 LoginView.vue 的样式使其与原型一致
4. 验证并生成日志

## 执行步骤

### 步骤 1：分析原型设计规则
- 扫描 web端/ 文件夹中所有 .html 文件
- 提取设计规则：背景色、主色调、文字颜色、圆角、阴影、字体等
- 写入 `logs/10-style-analysis.md`

### 步骤 2：创建全局主题样式
- 创建 `src/styles/theme.css`
- 覆盖 Element Plus CSS 变量
- 设置全局样式（背景色、字体、圆角、阴影等）

### 步骤 3：修改 main.ts
- 在 Element Plus CSS 之后引入 `./styles/theme.css`

### 步骤 4：修改 LoginView.vue 样式
- 背景色改为原型背景色
- 卡片样式改为原型风格
- 标题颜色改为 primary 色
- 输入框和按钮圆角调整

### 步骤 5：验证运行
- npm run dev
- 确认登录页风格与原型一致

### 步骤 6：生成日志
- logs/10-style-alignment.md

## 文件清单

| 文件路径 | 类型 | 说明 |
|---------|------|------|
| `src/styles/theme.css` | 新建 | 全局主题样式覆盖 |
| `src/main.ts` | 修改 | 引入主题样式 |
| `src/views/LoginView.vue` | 修改 | 调整样式与原型一致 |
| `logs/10-style-analysis.md` | 新建 | 设计规则分析 |
| `logs/10-style-alignment.md` | 新建 | 操作日志 |

## 注意事项

- 禁止修改后端文件
- 仅创建 styles/theme.css 新文件
- 不修改路由配置
- 不添加新功能

## 预期设计规则（基于常见原型）

| 设计元素 | 预期值 |
|---------|-------|
| 主背景色 | #f7f9fb |
| 卡片背景色 | #ffffff |
| 主色调 Primary | #006399 |
| 文字颜色 | #191c1e |
| 次要文字 | #3f4851 |
| 卡片圆角 | 16px |
| 按钮圆角 | 16px |
| 输入框圆角 | 16px |
| 卡片阴影 | 0 4px 20px rgba(0,0,0,0.08) |
| 字体 | Manrope（正文）、Plus Jakarta Sans（标题） |
| 输入框高度 | 48px |
| 按钮高度 | 48px |