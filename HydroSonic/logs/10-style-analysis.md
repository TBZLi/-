# 前端样式设计规则分析 - 10-style-analysis.md

## 分析来源

分析了以下原型文件：
- `web端/web/code.html` - 登录页面原型
- `web端/azure_echo/DESIGN.md` - 设计系统规范

## 设计规则提取

### 1. 颜色系统

| 颜色名称 | 变量名 | 十六进制值 | 用途 |
|---------|-------|-----------|------|
| 主背景色 | surface | #f7f9fb | 页面背景 |
| 卡片背景 | surface-container-lowest | #ffffff | 卡片、容器 |
| 主色调 | primary | #006399 | 按钮、标题、强调色 |
| 次要色调 | secondary | #005db7 | 渐变按钮 |
| 文字颜色 | on-surface | #191c1e | 主要文字 |
| 次要文字 | on-surface-variant | #3f4851 | 辅助文字、占位符 |
| 输入框背景 | surface-container-high | #e6e8ea | 输入框填充 |
| 边框颜色 | outline | #6f7882 | 边框、图标 |
| 主容器 | primary-container | #4fb3ff | 高亮容器 |

### 2. 圆角系统

| 名称 | 值 | 用途 |
|-----|-----|------|
| DEFAULT | 1rem (16px) | 通用圆角 |
| lg | 2rem (32px) | 卡片、输入框 |
| xl | 3rem (48px) | 大卡片 |
| full | 9999px | 药丸形按钮 |

### 3. 字体系统

| 类型 | 字体 | 用途 |
|-----|------|------|
| 标题/大字 | Plus Jakarta Sans | 页面标题、品牌名称 |
| 正文/标签 | Manrope | 正文文本、按钮文字 |

### 4. 阴影系统

| 元素 | 阴影值 |
|-----|-------|
| 卡片 | 0 32px 64px rgba(25,28,30,0.06) |

### 5. 组件尺寸

| 组件 | 尺寸 |
|-----|------|
| 输入框高度 | py-4 (~48px) |
| 按钮高度 | py-4 (~48px) |
| 卡片内边距 | p-10 ~ p-12 |

### 6. 设计原则

- **无线条规则**: 禁止使用1px实线边框，通过色调过渡区分层级
- **玻璃态效果**: 使用 backdrop-blur 和半透明背景
- **响应式缩放**: 按钮按下时 scale(0.98)
- **渐变按钮**: 主按钮使用从 primary 到 secondary 的渐变

### 7. 登录页面具体样式

- 背景: surface (#f7f9fb) + 装饰性模糊渐变圆
- 卡片: surface-container-lowest (#ffffff)
- 卡片阴影: 0 32px 64px rgba(25,28,30,0.06)
- 卡片圆角: 2xl (32px)
- 标题颜色: primary (#006399)
- 输入框背景: surface-container-high (#e6e8ea)
- 输入框圆角: lg (16px)
- 按钮圆角: full (药丸形)
- 按钮背景: linear-gradient(from primary to secondary)