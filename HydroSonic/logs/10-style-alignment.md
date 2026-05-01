# 前端样式对齐开发日志 - 10-style-alignment.md

## 任务描述

完成"声域友"点歌系统的第10步：前端样式对齐。具体包括：
1. 分析 web端/ 文件夹中的 HTML 原型，提取设计规则
2. 创建全局样式文件覆盖 Element Plus 默认样式
3. 修改 LoginView.vue 的样式使其与原型一致

## 设计规则分析

### 颜色系统
- 主背景色: #f7f9fb (surface)
- 卡片背景: #ffffff (surface-container-lowest)
- 主色调: #006399 (primary)
- 次要色调: #005db7 (secondary)
- 文字颜色: #191c1e (on-surface)
- 次要文字: #3f4851 (on-surface-variant)
- 输入框背景: #e6e8ea (surface-container-high)
- 边框颜色: #6f7882 (outline)

### 圆角系统
- DEFAULT: 1rem (16px)
- lg: 2rem (32px)
- xl: 3rem (48px)
- full: 9999px (药丸形)

### 字体系统
- 标题: Plus Jakarta Sans
- 正文: Manrope

### 阴影系统
- 卡片阴影: 0 32px 64px rgba(25,28,30,0.06)

## 执行操作

### 1. 创建全局主题样式
```
新建文件: src/styles/theme.css
```

**修改内容**：
- 设置 CSS 变量 --el-color-primary 为 #006399
- 设置全局 body 背景色为 #f7f9fb
- 设置全局字体为 Manrope，标题用 Plus Jakarta Sans
- 覆盖输入框、按钮、卡片的圆角和样式

### 2. 修改 main.ts
```
修改文件: src/main.ts
```

**修改内容**：
- 在 Element Plus CSS 之后引入 ./styles/theme.css

### 3. 修改 LoginView.vue 样式
```
修改文件: src/views/LoginView.vue
```

**修改内容**：
- 背景色改为 #f7f9fb（原型背景色）
- 添加装饰性模糊渐变圆
- 卡片圆角改为 2rem
- 卡片阴影改为 0 32px 64px rgba(25,28,30,0.06)
- 标题颜色改为 #006399（primary色）
- 输入框和按钮圆角改为原型值

## 修改的文件列表

| 文件路径 | 修改类型 | 说明 |
|---------|---------|------|
| `src/styles/theme.css` | 新建 | 全局主题样式覆盖 |
| `src/main.ts` | 修改 | 引入主题样式 |
| `src/views/LoginView.vue` | 修改 | 调整样式与原型一致 |
| `logs/10-style-analysis.md` | 新建 | 设计规则分析 |

## 完成状态

所有任务已完成，前端样式已与原型对齐。

### 样式变更对比

| 元素 | 修改前 | 修改后 |
|-----|-------|-------|
| 页面背景 | 紫色渐变 | #f7f9fb + 装饰圆 |
| 卡片圆角 | 16px | 32px (2rem) |
| 卡片阴影 | 0 10px 40px | 0 32px 64px |
| 标题颜色 | #333 | #006399 |
| 按钮形状 | 方形圆角 | 药丸形 (full) |
| 按钮背景 | 纯色 | 渐变色 |

### 访问地址
- 开发服务器：http://localhost:5173