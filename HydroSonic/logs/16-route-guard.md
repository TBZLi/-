# 路由守卫开发日志 - 16-route-guard.md

## 任务描述

完成"声域友"点歌系统的第16步：路由守卫。

## 执行操作

### 修改 router/index.ts

在 `export default router` 之前添加路由守卫逻辑：

```typescript
router.beforeEach((to, from, next) => {
  const hasToken = !!localStorage.getItem('token')

  if (!hasToken && to.path !== '/login') {
    next('/login')
  } else if (hasToken && to.path === '/login') {
    next('/explore')
  } else {
    next()
  }
})
```

## 路由守卫逻辑

| 场景 | 行为 |
|-----|------|
| 无 token，访问非登录页 | 重定向到 /login |
| 有 token，访问登录页 | 重定向到 /explore |
| 其他情况 | 放行 |

## 修改的文件

| 文件路径 | 修改类型 |
|---------|---------|
| `src/router/index.ts` | 添加路由守卫 |

## 完成状态

✅ 路由守卫已添加完成