import { createRouter, createWebHashHistory } from 'vue-router'

const router = createRouter({
    history: createWebHashHistory(),
    routes: [
        {
            path: '/',
            redirect: '/home'
        },
        {
            path: '/home',
            name: 'home',
            component: () => import('@/pages/HomePage.vue'),
            meta: { title: '首页', icon: 'Home' }
        },
        {
            path: '/game',
            name: 'game',
            component: () => import('@/pages/GamePage.vue'),
            meta: { title: '对局信息', icon: 'Gamepad2' }
        },
        {
            path: '/stats',
            name: 'stats',
            component: () => import('@/pages/StatsPage.vue'),
            meta: { title: '战绩统计', icon: 'BarChart3' }
        },
        {
            path: '/settings',
            name: 'settings',
            component: () => import('@/pages/SettingsPage.vue'),
            meta: { title: '设置', icon: 'Settings' }
        }
    ]
})

export default router
