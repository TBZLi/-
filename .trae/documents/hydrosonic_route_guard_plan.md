# HydroSonic 路由守卫 - 执行计划

## 需求分析

本任务需要完成"声域友"点歌系统的第16步：路由守卫。具体包括：

1. 在 router/index.ts 中添加路由守卫
2. 生成日志

## 执行步骤

### 步骤 1：修改 router/index.ts
在 `export default router` 之前添加：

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

### 步骤 2：生成日志
创建 `logs/16-route-guard.md`

## 注意事项

- 禁止修改后端文件
- 禁止修改除 router/index.ts 以外的任何前端文件
- 禁止添加新依赖或新页面
- 禁止修改路由表结构