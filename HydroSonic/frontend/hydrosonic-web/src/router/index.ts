import { createRouter, createWebHistory } from 'vue-router'
import LoginView from '../views/LoginView.vue'
import UserLayout from '../views/layout/UserLayout.vue'
import ExploreView from '../views/ExploreView.vue'
import ChartsView from '../views/ChartsView.vue'
import FavoritesView from '../views/FavoritesView.vue'
import RoomView from '../views/RoomView.vue'
import AdminLayout from '../views/admin/AdminLayout.vue'
import DashboardView from '../views/admin/DashboardView.vue'
import RoomManageView from '../views/admin/RoomManageView.vue'
import SongManageView from '../views/admin/SongManageView.vue'
import OrderManageView from '../views/admin/OrderManageView.vue'
import AccountManageView from '../views/admin/AccountManageView.vue'
import SettingsView from '../views/admin/SettingsView.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/login', name: 'login', component: LoginView },
    {
      path: '/',
      component: UserLayout,
      children: [
        { path: '', redirect: '/explore' },
        {
          path: 'explore',
          name: 'explore',
          component: ExploreView,
          meta: { title: '探索歌曲' }
        },
        {
          path: 'charts',
          name: 'charts',
          component: ChartsView,
          meta: { title: '热门榜单' }
        },
        {
          path: 'favorites',
          name: 'favorites',
          component: FavoritesView,
          meta: { title: '我的收藏' }
        },
        {
          path: 'room/:id',
          name: 'room',
          component: RoomView,
          meta: { title: '当前房间' }
        }
      ]
    },
    {
      path: '/admin',
      component: AdminLayout,
      meta: { requiresAdmin: true },
      children: [
        { path: '', redirect: '/admin/dashboard' },
        {
          path: 'dashboard',
          name: 'admin-dashboard',
          component: DashboardView,
          meta: { title: '仪表盘', requiresAdmin: true }
        },
        {
          path: 'rooms',
          name: 'admin-rooms',
          component: RoomManageView,
          meta: { title: '房间管理', requiresAdmin: true }
        },
        {
          path: 'songs',
          name: 'admin-songs',
          component: SongManageView,
          meta: { title: '歌曲管理', requiresAdmin: true }
        },
        {
          path: 'orders',
          name: 'admin-orders',
          component: OrderManageView,
          meta: { title: '订单管理', requiresAdmin: true }
        },
        {
          path: 'accounts',
          name: 'admin-accounts',
          component: AccountManageView,
          meta: { title: '账户管理', requiresAdmin: true }
        },
        {
          path: 'settings',
          name: 'admin-settings',
          component: SettingsView,
          meta: { title: '系统设置', requiresAdmin: true }
        }
      ]
    }
  ]
})

router.beforeEach((to, from, next) => {
  const hasToken = !!localStorage.getItem('token')
  const userRole = localStorage.getItem('role')

  if (!hasToken && to.path !== '/login') {
    next('/login')
  } else if (hasToken && to.path === '/login') {
    next('/explore')
  } else if (to.meta.requiresAdmin && userRole !== 'Admin') {
    next('/explore')
  } else {
    next()
  }
})

export default router