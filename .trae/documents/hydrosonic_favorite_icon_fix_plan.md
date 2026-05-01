# ExploreView.vue 收藏按钮修复 - 执行计划

## 任务

修复 ExploreView.vue 中的收藏按钮图标，从 el-button 的 icon 属性改为文字 emoji。

## 修改内容

### 修改前
```vue
<el-button
  type="danger"
  size="small"
  class="action-btn favorite-btn"
  :icon="isFavorite(song.id) ? 'Star' : 'StarFilled'"
  @click="handleToggleFavorite(song.id)"
/>
```

### 修改后
```vue
<el-button
  type="danger"
  size="small"
  class="action-btn favorite-btn"
  @click="handleToggleFavorite(song.id)"
>
  {{ isFavorite(song.id) ? '❤️' : '🤍' }}
</el-button>
```

## 文件

- `src/views/ExploreView.vue` - 第 60-66 行